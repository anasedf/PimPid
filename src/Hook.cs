using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// Keyboard/mouse hook บน thread แยก: จับปุ่มลัด และจำตัวอักษรที่เพิ่งพิมพ์ (ในหน่วยความจำเท่านั้น)
static class Hook
{
    delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int id, LowLevelProc fn, IntPtr hMod, uint tid);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr w, IntPtr l);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern short GetKeyState(int vk);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr pid);
    [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint tid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int ToUnicodeEx(uint vk, uint scan, byte[] state, [Out] char[] buf, int cch, uint flags, IntPtr hkl);

    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO info);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
    [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("advapi32.dll")] static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
    [DllImport("advapi32.dll")] static extern bool GetTokenInformation(IntPtr token, int cls, out int info, int len, out int ret);

    [StructLayout(LayoutKind.Sequential)]
    struct LASTINPUTINFO { public uint size, time; }

    [StructLayout(LayoutKind.Sequential)]
    struct KBDLLHOOKSTRUCT { public uint vkCode, scanCode, flags, time; public IntPtr extra; }

    public const int LangThai = 0x041E, LangEnglish = 0x0409;
    const int MaxChars = 300;

    // ตั้งจาก UI thread
    public static volatile bool HotkeyEnabled = true;
    public static volatile bool SuspendHotkey;   // ตอนเปิดหน้าตั้งค่า
    public static volatile bool Tracking = true;
    public static volatile int HotVk, HotMods;
    public static Action OnHotkey;               // ถูกเรียกบน hook thread -> ต้อง BeginInvoke เอง

    public static Action<bool> OnStatus;         // false = จับปุ่มไม่ได้, true = กลับมาแล้ว (ถูกเรียกบน hook thread)

    static readonly object Sync = new object();
    static readonly List<char> chars = new List<char>();
    static readonly List<int> langs = new List<int>();
    static int version;
    static IntPtr lastFg;
    static int swallowUp = -1;
    static LowLevelProc kbProc, msProc; // กัน GC เก็บ delegate

    public class Snapshot { public string Text; public int[] Langs; public int Version; }

    public static void Start()
    {
        var t = new Thread(Loop) { IsBackground = true, Name = "PimPidHook" };
        t.Start();
    }

    static void Loop()
    {
        kbProc = KbHook;
        msProc = MsHook;
        module = GetModuleHandle(Process.GetCurrentProcess().MainModule.ModuleName);
        Install();
        lastSeen = lastProbe = Environment.TickCount;
        watch = new System.Windows.Forms.Timer { Interval = CheckMs };
        watch.Tick += delegate { Watch(); };
        watch.Start();
        Application.Run(); // message loop ของ hook
    }

    // ---- เฝ้าดูว่า hook ยังอยู่ไหม ----
    // Windows ถอด hook ที่ตอบช้าออกเงียบๆ โดยไม่บอกแอป จึงเทียบเวลาที่ผู้ใช้กดปุ่ม/ขยับเมาส์ล่าสุดกับเวลาที่ hook เห็นล่าสุด
    // ถ้าไม่ตรงกัน: ติดตั้งใหม่ แล้วส่งปุ่มเปล่า (0xE8) ไปทดสอบว่า hook เห็นจริง ทั้งหมดนี้ทำบน hook thread
    const int CheckMs = 3000, ProbeMs = 1000, SlackMs = 1000;
    static IntPtr module, kbHandle, msHandle;
    static System.Windows.Forms.Timer watch;
    static int lastSeen, lastProbe, fails;
    static bool probing, probeSeen, reported;

    static bool Install()
    {
        IntPtr oldKb = kbHandle, oldMs = msHandle;
        kbHandle = SetWindowsHookEx(13, kbProc, module, 0); // WH_KEYBOARD_LL
        msHandle = SetWindowsHookEx(14, msProc, module, 0); // WH_MOUSE_LL
        if (oldKb != IntPtr.Zero) UnhookWindowsHookEx(oldKb);
        if (oldMs != IntPtr.Zero) UnhookWindowsHookEx(oldMs);
        return kbHandle != IntPtr.Zero && msHandle != IntPtr.Zero;
    }

    static void Watch()
    {
        if (probing)
        {
            probing = false;
            watch.Interval = CheckMs;
            Result(probeSeen);
            return;
        }
        if (!HotkeyEnabled) return;

        bool missing = kbHandle == IntPtr.Zero || msHandle == IntPtr.Zero;
        if (!missing)
        {
            var li = new LASTINPUTINFO { size = 8 };
            if (!GetLastInputInfo(ref li)) return;
            // หลังทดสอบไม่ผ่าน ให้ลองใหม่เมื่อผู้ใช้กดอะไรอีก (ไม่นับปุ่มทดสอบของเราเอง จอจะได้ดับตามปกติ)
            int since = fails > 0 ? lastProbe : lastSeen;
            if (unchecked((int)li.time - since) <= SlackMs) return;
            if (!CanProbe()) return;
        }

        swallowUp = -1;
        Clear(); // อาจพลาดคลิกหรือปุ่มไปแล้ว ข้อความที่จำไว้จึงเชื่อไม่ได้
        if (!Install()) { Result(false); return; }
        probeSeen = false;
        bool sent = Input.MaskModifiers();
        lastSeen = lastProbe = Environment.TickCount;
        if (!sent) return; // เช่น จอล็อกอยู่ ยังสรุปไม่ได้
        probing = true;
        watch.Interval = ProbeMs;
    }

    static void Result(bool ok)
    {
        fails = ok ? 0 : fails + 1;
        bool report = ok ? reported : fails == 2; // พลาดครั้งเดียวอาจแค่เครื่องหน่วง
        if (!report) return;
        reported = !ok;
        var cb = OnStatus;
        if (cb != null) cb(ok);
    }

    // หน้าต่างที่รันแบบ Administrator ไม่ส่งปุ่มให้ hook ของแอปธรรมดาอยู่แล้ว ไม่ใช่อาการเสีย
    static bool CanProbe()
    {
        IntPtr fg = GetForegroundWindow();
        if (fg == IntPtr.Zero) return false;
        if (Elevated(GetCurrentProcess()) == 1) return true;
        uint pid;
        GetWindowThreadProcessId(fg, out pid);
        IntPtr p = OpenProcess(0x1000, false, pid); // PROCESS_QUERY_LIMITED_INFORMATION
        if (p == IntPtr.Zero) return false;
        try { return Elevated(p) == 0; }
        finally { CloseHandle(p); }
    }

    // 1 = ใช่, 0 = ไม่ใช่, -1 = ดูไม่ได้
    static int Elevated(IntPtr process)
    {
        IntPtr token;
        if (!OpenProcessToken(process, 8, out token)) return -1; // TOKEN_QUERY
        try
        {
            int v, ret;
            return GetTokenInformation(token, 20, out v, 4, out ret) ? (v != 0 ? 1 : 0) : -1; // TokenElevation
        }
        finally { CloseHandle(token); }
    }

    static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }
    static bool WinDown() { return Down(0x5B) || Down(0x5C); }

    static int CurrentMods()
    {
        int m = 0;
        if (Down(0x11)) m |= Settings.ModCtrl;
        if (Down(0x10)) m |= Settings.ModShift;
        if (Down(0x12)) m |= Settings.ModAlt;
        return m;
    }

    static IntPtr KbHook(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var k = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
            int msg = wParam.ToInt32();
            bool down = msg == 0x100 || msg == 0x104, up = msg == 0x101 || msg == 0x105;
            bool injected = (k.flags & 0x10) != 0; // ปุ่มที่โปรแกรมส่งเอง (รวมของเรา) ไม่นับ
            int vk = (int)k.vkCode;
            lastSeen = Environment.TickCount;
            if (injected && vk == 0xE8) probeSeen = true;

            if (!injected)
            {
                if (down && vk == swallowUp) return (IntPtr)1; // กดค้าง (auto-repeat)
                if (down && HotkeyEnabled && !SuspendHotkey && vk == HotVk
                    && CurrentMods() == HotMods && !WinDown())
                {
                    swallowUp = vk;
                    if (HotMods != 0) Input.MaskModifiers(); // ก่อนผู้ใช้ปล่อย Ctrl/Shift/Alt
                    var cb = OnHotkey;
                    if (cb != null) cb();
                    return (IntPtr)1;
                }
                if (up && vk == swallowUp) { swallowUp = -1; return (IntPtr)1; }
                if (down && Tracking)
                {
                    try { Track(vk, k.scanCode); } catch { }
                }
            }
        }
        return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }

    static IntPtr MsHook(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            lastSeen = Environment.TickCount;
            int m = wParam.ToInt32();
            if (m == 0x201 || m == 0x204 || m == 0x207) Clear(); // คลิก = เคอร์เซอร์อาจย้ายที่
        }
        return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }

    static bool IsModifier(int vk)
    {
        return vk == 0x10 || vk == 0x11 || vk == 0x12 || (vk >= 0xA0 && vk <= 0xA5)
            || vk == 0x5B || vk == 0x5C || vk == 0x14 || vk == 0x90 || vk == 0x91;
    }

    static void Track(int vk, uint scan)
    {
        if (IsModifier(vk)) return;
        IntPtr fg = GetForegroundWindow();
        lock (Sync)
        {
            if (fg != lastFg) { ClearLocked(); lastFg = fg; }
            if (Down(0x11) || Down(0x12) || WinDown()) { ClearLocked(); return; } // Ctrl+?, Alt+? ฯลฯ

            if (vk == 0x08) // Backspace
            {
                if (chars.Count > 0) { chars.RemoveAt(chars.Count - 1); langs.RemoveAt(langs.Count - 1); }
                version++;
                return;
            }

            IntPtr hkl = GetKeyboardLayout(GetWindowThreadProcessId(fg, IntPtr.Zero));
            var state = new byte[256];
            if (Down(0x10)) state[0x10] = 0x80;
            if ((GetKeyState(0x14) & 1) != 0) state[0x14] = 1;
            var buf = new char[8];
            int n = ToUnicodeEx((uint)vk, scan, state, buf, buf.Length, 4, hkl); // 4 = ไม่แตะ state ของระบบ

            // ปุ่มที่ไม่ใช่ตัวอักษร (ลูกศร, Enter, Tab, Delete, ...) = เริ่มนับใหม่
            if (n <= 0) { ClearLocked(); return; }
            int lang = (int)((long)hkl & 0xFFFF);
            for (int i = 0; i < n; i++)
            {
                if (buf[i] < 0x20) { ClearLocked(); return; }
                chars.Add(buf[i]);
                langs.Add(lang);
            }
            if (chars.Count > MaxChars)
            {
                chars.RemoveRange(0, chars.Count - MaxChars);
                langs.RemoveRange(0, langs.Count - MaxChars);
            }
            version++;
        }
    }

    public static void Clear() { lock (Sync) ClearLocked(); }

    static void ClearLocked()
    {
        chars.Clear();
        langs.Clear();
        version++;
    }

    // ถ้าหน้าต่างเปลี่ยนไปแล้วตั้งแต่พิมพ์ตัวล่าสุด (เช่น มีหน้าต่างอื่นเด้งมาแย่งโฟกัส) ให้ทิ้งข้อความที่จำไว้
    // ไม่งั้น Backspace จะไปลบข้อความของหน้าต่างใหม่
    public static Snapshot Take()
    {
        IntPtr fg = GetForegroundWindow();
        lock (Sync)
        {
            if (fg != lastFg) { ClearLocked(); lastFg = fg; }
            return new Snapshot { Text = new string(chars.ToArray()), Langs = langs.ToArray(), Version = version };
        }
    }

    // แทนที่ตั้งแต่ start จนจบด้วยข้อความที่แก้แล้ว คืนค่า version ใหม่
    public static int ReplaceFrom(int start, string text, int lang, int expectedVersion)
    {
        lock (Sync)
        {
            if (version != expectedVersion || start > chars.Count) { ClearLocked(); return version; }
            chars.RemoveRange(start, chars.Count - start);
            langs.RemoveRange(start, langs.Count - start);
            foreach (char c in text) { chars.Add(c); langs.Add(lang); }
            version++;
            return version;
        }
    }
}
