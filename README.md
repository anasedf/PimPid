# PimPid 🐱

**ลืมเปลี่ยนภาษาแล้วพิมพ์ไปหลายคำ? กดปุ่มเดียวแก้ให้หมด**

`l;ylfu8iy[` → `สวัสดีครับ` · `้ำสสน` → `hello`

PimPid (พิมพ์ผิด) เป็นแอปเล็กๆ บน Windows ที่แปลงข้อความที่พิมพ์ผิดภาษา ระหว่างแป้นไทย (เกษมณี) กับอังกฤษ (QWERTY) แล้วสลับภาษาคีย์บอร์ดให้พิมพ์ต่อได้เลย

<p align="center"><img src="docs/popup.png" width="360" alt="PimPid popup"></p>

## ใช้ยังไง

- **คลุมดำข้อความ** ที่พิมพ์ผิดภาษา แล้วกดปุ่มลัด (ค่าเริ่มต้น `Ctrl + Shift + Space`)
- หรือ **ไม่ต้องคลุม** — พิมพ์เสร็จแล้วกดปุ่มลัดได้เลย PimPid จะแก้คำล่าสุดให้ (กดซ้ำเพื่อแก้คำก่อนหน้าเพิ่ม หรือเลือกโหมด "ทั้งประโยค")
- ใน Terminal ใช้ได้เฉพาะแบบไม่ต้องคลุม (ข้อความที่คลุมในนั้นแก้ทับไม่ได้)
- คลิกไอคอนแมวที่ถาดระบบเพื่อตั้งค่า: เปลี่ยนปุ่มลัด, เปิด/ปิด, สลับภาษาอัตโนมัติ, เปิดพร้อม Windows

## ติดตั้ง

**แบบที่ 1: winget** — เปิด Terminal หรือ PowerShell แล้วพิมพ์

```powershell
winget install anasedf.PimPid
```

จากนั้นเปิด Terminal หน้าต่างใหม่ แล้วพิมพ์ `pimpid` เพื่อเปิดโปรแกรม ติ๊ก "เปิดพร้อม Windows" ในหน้าตั้งค่าไว้ ครั้งต่อไปจะเปิดเองตอนเข้า Windows
อัปเดตเป็นเวอร์ชันใหม่ด้วย `winget upgrade anasedf.PimPid`

**แบบที่ 2: ดาวน์โหลดเอง**

1. ดาวน์โหลด `PimPid.exe` จากหน้า [Releases](../../releases/latest)
2. ดับเบิลคลิกเปิดได้เลย ไม่ต้องติดตั้ง

> Windows อาจเตือน "Windows protected your PC" เพราะไฟล์ยังไม่ได้เซ็นดิจิทัล
> กด **More info → Run anyway** (โค้ดทั้งหมดอยู่ใน repo นี้ และไฟล์ใน Releases บิลด์โดย GitHub Actions จากโค้ดนี้โดยตรง)

## ความเป็นส่วนตัว

PimPid ต้องฟังการกดแป้นพิมพ์ (keyboard hook) เพื่อรู้ว่าคุณเพิ่งพิมพ์อะไร จึงแก้คำล่าสุดได้ — แต่:

- จำแค่ตัวอักษรล่าสุดไม่เกิน 300 ตัว **ในหน่วยความจำเท่านั้น** ล้างเมื่อคลิกเมาส์หรือกด Enter และไม่นำไปใช้ข้ามหน้าต่าง
- **ไม่บันทึกสิ่งที่พิมพ์ลงไฟล์** สิ่งที่บันทึกมีแค่ค่าที่ตั้งและจำนวนครั้งที่แก้ (`%APPDATA%\PimPid\settings.ini`)
- **ไม่ต่ออินเทอร์เน็ต** ไม่มีโค้ดส่งข้อมูลออกไปไหนเลย
- **คลิปบอร์ด:** การแก้ข้อความที่คลุมดำต้องใช้คลิปบอร์ดชั่วคราว แล้วจะคืนของเดิมให้ แต่ถ้าเปิดประวัติคลิปบอร์ด (Win + V) หรือการซิงก์ของ Windows ไว้ ข้อความนั้นอาจถูกเก็บหรือซิงก์ไปด้วย
- **รหัสผ่าน:** PimPid แยกไม่ออกว่ากำลังพิมพ์ในช่องรหัสผ่าน จึงจำไว้ชั่วคราวเหมือนข้อความอื่น อย่ากดปุ่มลัดในช่องรหัสผ่าน เพราะข้อความที่แก้ล่าสุดจะโชว์ในป๊อปอัปจนกว่าจะแก้ครั้งถัดไปหรือปิดโปรแกรม

## ข้อจำกัด

- รองรับเฉพาะแป้นไทยเกษมณีกับอังกฤษ QWERTY (US)
- แอปที่ไม่รองรับ `Ctrl + Insert` จะแก้แบบคลุมดำไม่ได้
- โปรแกรมที่เปิดแบบ Administrator มักใช้ด้วยไม่ได้
- `Ctrl + Shift + Space` ซ้ำกับปุ่มลัดของบางแอป เช่น Excel, Word และ VS Code เปลี่ยนได้ในหน้าตั้งค่า
- แอนติไวรัสบางตัวอาจเตือน เพราะไฟล์ยังไม่ได้เซ็นดิจิทัลและโปรแกรมต้องฟังการกดแป้นพิมพ์ ถ้าเจอ [แจ้งได้ที่นี่](https://github.com/anasedf/PimPid/issues) ไม่ต้องปิดแอนติไวรัส

## ถอนการติดตั้ง

1. ปิด "เปิดพร้อม Windows" ในหน้าตั้งค่า แล้วกด "ปิดโปรแกรม"
2. รัน `winget uninstall anasedf.PimPid` หรือลบ `PimPid.exe` ถ้าดาวน์โหลดเอง
3. ถ้าต้องการลบค่าที่ตั้งไว้ด้วย ให้ลบโฟลเดอร์ `%APPDATA%\PimPid`

## บิลด์เอง

ไม่ต้องลงอะไรเพิ่ม ใช้ตัวคอมไพล์ C# ที่มากับ Windows อยู่แล้ว (.NET Framework 4.x)

```bat
build.bat
```

ได้ `PimPid.exe` ในโฟลเดอร์เดียวกัน

| ไฟล์ | หน้าที่ |
|---|---|
| `src/PimPid.cs` | จุดเริ่มโปรแกรม, ไอคอนถาดระบบ, การแก้ข้อความ |
| `src/Converter.cs` | ตารางจับคู่แป้นไทย ⇄ อังกฤษ |
| `src/Hook.cs` | จับปุ่มลัด + จำตัวอักษรที่เพิ่งพิมพ์ |
| `src/PopupForm.cs` | ป๊อปอัปตั้งค่า |
| `src/ToastForm.cs` | การ์ดแจ้งเตือนตอนเปิดแอป |
| `src/Mascot.cs` | แมวพิกเซล 16×16 (วาดจากโค้ด) |
| `PimPid.ico` | ไอคอนของไฟล์ exe (สร้างจาก `tools/IconGen.cs`) |

---

## English

**PimPid** ("typo" in Thai) fixes text typed in the wrong keyboard layout between Thai (Kedmanee) and English (US QWERTY) on Windows. Select the text — or just keep typing — and press the hotkey (`Ctrl + Shift + Space` by default). It converts by key position, then switches your keyboard layout so you can keep going.

Install with `winget install anasedf.PimPid` (then run `pimpid` from a new terminal), or download `PimPid.exe` from [Releases](../../releases/latest) — no install needed. Keystrokes are only held in memory (last ≤300 chars, cleared on click or Enter, and never used across windows); nothing typed is ever written to disk, and the app makes no network connections.

**Good to know**

- **Clipboard:** fixing selected text briefly uses the clipboard, then restores it. If Windows clipboard history or sync is on, that text may be kept or synced.
- **Passwords:** PimPid can't tell when you're in a password field. Don't press the hotkey there: the last fixed text stays visible in the popup until the next fix or until you quit.
- **Limits:** Thai Kedmanee and US QWERTY only. Fixing a selection needs an app that supports `Ctrl + Insert`. It usually doesn't work in apps running as administrator.
- **Hotkey:** the default is also used by Excel, Word and VS Code. You can change it in the popup.
- **Antivirus:** some products may flag the app because it is unsigned and listens to the keyboard. Please [open an issue](https://github.com/anasedf/PimPid/issues) rather than turning your antivirus off.
- **Uninstall:** turn off "เปิดพร้อม Windows" (start with Windows) and quit the app, then run `winget uninstall anasedf.PimPid` or delete the exe. Settings are in `%APPDATA%\PimPid`.

Build from source with `build.bat` (uses the C# compiler bundled with Windows).

License: [MIT](LICENSE)
