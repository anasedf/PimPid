# PimPid

**โปรแกรมแก้ข้อความที่พิมพ์ผิดภาษา ไทย ⇄ อังกฤษ บน Windows ด้วยปุ่มลัดเดียว**

[ดาวน์โหลด](https://github.com/anasedf/PimPid/releases/latest) · [แจ้งปัญหา](https://github.com/anasedf/PimPid/issues) · [English](#english)

| พิมพ์ผิดเป็น | แก้ให้เป็น |
|---|---|
| `l;ylfu8iy[` | `สวัสดีครับ` |
| `้ำสสน` | `hello` |

PimPid (พิมพ์ผิด) แปลงข้อความตามตำแหน่งปุ่มระหว่างแป้นไทยเกษมณีกับอังกฤษ QWERTY แล้วสลับภาษาคีย์บอร์ดให้ จึงพิมพ์ต่อได้ทันทีโดยไม่ต้องลบแล้วพิมพ์ใหม่ เป็นโปรแกรมฟรีและเปิดเผยซอร์สโค้ด

<p align="center"><img src="docs/popup.png" width="360" alt="หน้าตั้งค่าของ PimPid"></p>

## ความสามารถ

- แก้คำที่เพิ่งพิมพ์ได้โดยไม่ต้องคลุมดำ
- แก้ข้อความที่คลุมดำไว้
- สลับภาษาคีย์บอร์ดให้หลังแก้
- เปลี่ยนปุ่มลัดได้ และตั้งให้เปิดพร้อม Windows ได้
- ทำงานโดยไม่ต่ออินเทอร์เน็ต

## การติดตั้ง

ใช้ได้กับ Windows 10 และ 11 (ทดสอบบน Windows 11)

### ดาวน์โหลดโดยตรง

1. ดาวน์โหลด `PimPid.exe` จาก[หน้า Releases](https://github.com/anasedf/PimPid/releases/latest)
2. ดับเบิลคลิกเพื่อเปิดใช้งาน ไม่ต้องติดตั้ง

> [!NOTE]
> Windows อาจแสดงข้อความ "Windows protected your PC" เนื่องจากไฟล์ยังไม่ได้ลงลายเซ็นดิจิทัล หากดาวน์โหลดจากหน้า Releases นี้ ให้เลือก **More info → Run anyway** ไฟล์ดังกล่าวสร้างโดย GitHub Actions จากซอร์สโค้ดใน repo นี้

### ติดตั้งผ่าน winget

```powershell
winget install anasedf.PimPid
```

เปิด Terminal หน้าต่างใหม่ แล้วพิมพ์ `pimpid` เพื่อเปิดโปรแกรม เวอร์ชันบน winget อาจออกช้ากว่าหน้า Releases

## วิธีใช้งาน

ปุ่มลัดเริ่มต้นคือ `Ctrl + Shift + Space`

- **แก้คำที่เพิ่งพิมพ์:** พิมพ์เสร็จแล้วกดปุ่มลัด โปรแกรมจะแก้คำล่าสุด กดซ้ำเพื่อแก้คำก่อนหน้า หรือเลือกโหมด "ทั้งประโยค" ในหน้าตั้งค่า
- **แก้ข้อความที่คลุมดำ:** คลุมดำข้อความ แล้วกดปุ่มลัด (ใช้ใน Terminal ไม่ได้)
- **ตั้งค่า:** คลิกไอคอนแมวที่ถาดระบบมุมขวาล่าง หากไม่พบ ให้กดลูกศร **^** ข้างนาฬิกา

## ความเป็นส่วนตัว

PimPid ต้องตรวจจับการกดแป้นพิมพ์ (keyboard hook) เพื่อให้แก้คำที่เพิ่งพิมพ์ได้ โดยมีขอบเขตดังนี้

- **เก็บเท่าที่จำเป็น:** จำตัวอักษรล่าสุดไม่เกิน 300 ตัวในหน่วยความจำเท่านั้น ล้างเมื่อคลิกเมาส์หรือกด Enter และไม่นำไปใช้ข้ามหน้าต่าง
- **ไม่บันทึกข้อความลงไฟล์:** บันทึกเฉพาะค่าที่ตั้งไว้และจำนวนครั้งที่แก้ ใน `%APPDATA%\PimPid\settings.ini`
- **ไม่ส่งข้อมูลออก:** ไม่มีโค้ดเชื่อมต่ออินเทอร์เน็ต

ข้อควรทราบ

- **คลิปบอร์ด:** การแก้ข้อความที่คลุมดำใช้คลิปบอร์ดชั่วคราว แล้วคืนข้อมูลเดิมให้ หากเปิดประวัติคลิปบอร์ด (Win + V) หรือการซิงก์ของ Windows ไว้ ข้อความนั้นอาจถูกเก็บหรือซิงก์ไปด้วย
- **รหัสผ่าน:** โปรแกรมแยกช่องรหัสผ่านออกจากช่องทั่วไปไม่ได้ จึงไม่ควรกดปุ่มลัดในช่องรหัสผ่าน เพราะโปรแกรมจำข้อความที่แก้ล่าสุดไว้ในหน่วยความจำจนกว่าจะแก้ครั้งถัดไปหรือปิดโปรแกรม หน้าตั้งค่าจะซ่อนข้อความนี้ไว้ แต่คลิกเพื่อดูได้

## ข้อจำกัด

- รองรับเฉพาะแป้นไทยเกษมณีและอังกฤษ QWERTY (US)
- แก้ข้อความที่คลุมดำไม่ได้ในโปรแกรมที่ไม่รองรับ `Ctrl + Insert`
- มักใช้กับโปรแกรมที่เปิดด้วยสิทธิ์ Administrator ไม่ได้
- ปุ่มลัดเริ่มต้นซ้ำกับบางโปรแกรม เช่น Excel, Word และ VS Code เปลี่ยนได้ในหน้าตั้งค่า
- โปรแกรมป้องกันไวรัสบางตัวอาจแจ้งเตือน เนื่องจากไฟล์ยังไม่ได้ลงลายเซ็นดิจิทัลและมีการตรวจจับแป้นพิมพ์ หากพบปัญหา โปรด[แจ้งให้ทราบ](https://github.com/anasedf/PimPid/issues) โดยไม่ต้องปิดโปรแกรมป้องกันไวรัส

## การถอนการติดตั้ง

1. ปิด "เปิดพร้อม Windows" ในหน้าตั้งค่า แล้วกด "ปิดโปรแกรม"
2. รัน `winget uninstall anasedf.PimPid` หรือลบ `PimPid.exe` หากดาวน์โหลดโดยตรง
3. หากต้องการลบค่าที่ตั้งไว้ ให้ลบโฟลเดอร์ `%APPDATA%\PimPid`

## สำหรับนักพัฒนา

รัน `build.bat` เพื่อสร้าง `PimPid.exe` โดยใช้ตัวคอมไพล์ C# ของ .NET Framework 4.x ที่มากับ Windows ไม่ต้องติดตั้งเพิ่ม

| ไฟล์ | หน้าที่ |
|---|---|
| `src/PimPid.cs` | จุดเริ่มโปรแกรม ไอคอนถาดระบบ และการแก้ข้อความ |
| `src/Converter.cs` | ตารางจับคู่แป้นไทย ⇄ อังกฤษ |
| `src/Hook.cs` | ตรวจจับปุ่มลัดและจำตัวอักษรที่เพิ่งพิมพ์ |
| `src/PopupForm.cs` | หน้าตั้งค่า |
| `src/ToastForm.cs` | การ์ดแจ้งเตือนเมื่อเปิดโปรแกรม |
| `src/Mascot.cs` | แมวพิกเซล 16×16 (วาดจากโค้ด) |
| `PimPid.ico` | ไอคอนของไฟล์ exe (สร้างจาก `tools/IconGen.cs`) |

---

## English

**PimPid** ("typo" in Thai) fixes text typed in the wrong keyboard layout between Thai (Kedmanee) and English (US QWERTY) on Windows. Type, or select the text, and press `Ctrl + Shift + Space`. PimPid converts the text by key position, then switches your keyboard layout so you can keep typing.

**Install:** download `PimPid.exe` from [Releases](https://github.com/anasedf/PimPid/releases/latest) and run it, or use `winget install anasedf.PimPid` and run `pimpid` from a new terminal. The winget version may lag behind Releases.

**Privacy:** PimPid uses a keyboard hook. It keeps at most the last 300 characters, in memory only, cleared on click or Enter and never used across windows. Nothing typed is written to disk, and the app makes no network connections.

**Good to know**

- **Clipboard:** fixing selected text briefly uses the clipboard, then restores it. If Windows clipboard history or sync is on, that text may be kept or synced.
- **Passwords:** PimPid can't tell when you're in a password field. Don't press the hotkey there: the last fixed text is kept in memory until the next fix or until you quit. The popup hides it, but a click shows it.
- **Limits:** Thai Kedmanee and US QWERTY only. Fixing a selection needs an app that supports `Ctrl + Insert`, and doesn't work in terminals. PimPid usually doesn't work in apps running as administrator.
- **Hotkey:** the default is also used by Excel, Word and VS Code. You can change it in the popup.
- **Antivirus:** some products may flag the app because it is unsigned and listens to the keyboard. Please [open an issue](https://github.com/anasedf/PimPid/issues) rather than turning your antivirus off.
- **Uninstall:** turn off "เปิดพร้อม Windows" (start with Windows) and quit the app, then run `winget uninstall anasedf.PimPid` or delete the exe. Settings are in `%APPDATA%\PimPid`.

**Build:** run `build.bat` (uses the C# compiler bundled with Windows).

## License

[MIT](LICENSE)
