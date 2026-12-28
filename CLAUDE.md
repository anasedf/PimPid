# PimPid

Windows tray app that fixes text typed in the wrong keyboard layout (Thai Kedmanee ⇄ US QWERTY). Hotkey converts the selection, or the just-typed text if nothing is selected, then switches the keyboard layout. Public repo: https://github.com/anasedf/PimPid (MIT). The user communicates in Thai.

## Build / run

- `build.bat` → `PimPid.exe` (icon: committed `PimPid.ico`; regenerate it by hand with `tools/IconGen.cs` only when `src/Mascot.cs` art changes. Don't run it from `build.bat`: antivirus can block the temporary exe). Uses the .NET Framework 4.x `csc.exe` bundled with Windows; no other deps.
- **Stop the running app before building** (`Get-Process PimPid | Stop-Process -Force`), or the exe is locked.
- **C# 5 only** (csc v4.x): no `$""` interpolation, `?.`, `nameof`, expression-bodied members, or auto-property initializers. Sources are UTF-8 with Thai comments; compile with `/codepage:65001`.
- Dev modes: `PimPid.exe --preview out.png on|off|bubble|reveal|error [scale]` renders the popup to PNG (use this to check UI changes visually); `PimPid.exe --bench out.txt <scale>` times rendering.
- The keyboard hook ignores injected input (by design, so it doesn't see its own Backspaces), so the typing/hotkey path can't be tested by simulated keys. Ask the user to try it.

## Layout

- `src/PimPid.cs`: entry point (`Program`), `MainForm` (tray icon, fix logic: `FixTyped` = backspace+retype from buffer, `FixSelection` = clipboard copy/convert/paste; copies with Ctrl+Insert, never Ctrl+C, which would interrupt terminals; skips terminal windows and editors' no-selection line copies), `Input` (SendInput).
- `src/Converter.cs`: hard-coded Thai/English key-position map + direction guess.
- `src/Hook.cs`: low-level keyboard/mouse hook on its own thread. Detects the hotkey (swallows it, and injects an unassigned key 0xE8 so Windows doesn't see a bare Ctrl+Shift/Alt press) and keeps a ≤300-char in-memory buffer of typed chars + layout per char (via `ToUnicodeEx`), cleared on click/Enter/arrows/window change. A watchdog on the same thread (`Watch`) reinstalls the hooks when Windows silently drops them, checks with an injected 0xE8, and reports via `OnStatus` after two failures in a row (skipped for elevated foreground windows, which never reach our hook).
- `src/PopupForm.cs`: custom-drawn layered-window popup (all settings live here; there is no separate settings window). Card is drawn on an opaque bitmap with ClearType, cached, and only redrawn when dirty. Fade/slide only update alpha/position via `LayeredSurface`.
- `src/ToastForm.cs`: launch toast (not shown when started with `--startup`, i.e. at Windows login).
- `src/Layered.cs`: `LayeredSurface` wrapper around `UpdateLayeredWindow`.
- `src/Mascot.cs`: 16×16 pixel cat drawn from a char grid (original art). Drawn at integer device-pixel sizes to stay crisp.
- `src/Settings.cs`: `%APPDATA%\PimPid\settings.ini` (settings + daily fix counts only, never typed text).
- Per-monitor DPI v2 is enabled; popup scale is read from the monitor at show time.

## Privacy rules (keep these true; README promises them)

Typed text stays in memory only, nothing typed is written to disk, and there is no network code.

## Git / release

- Repo-local identity is set: `anasedf <153298034+anasedf@users.noreply.github.com>`. Don't use the user's real email. Don't force-push.
- Release: push tag `vX.Y.Z` → `.github/workflows/build.yml` builds and attaches `PimPid.exe` to a GitHub Release. Bump `AssemblyVersion`/`AssemblyFileVersion` in `src/PimPid.cs` first.
- winget: package `anasedf.PimPid` (portable, command `pimpid`); manifests in `winget/<version>/`. v1.0.0 PR: microsoft/winget-pkgs#449601 (merged and published 2026-12-08; `winget install anasedf.PimPid` works). For new versions: `wingetcreate update anasedf.PimPid --version X.Y.Z --urls "<release exe url>|neutral" --submit` (the user runs it; it needs their GitHub login). `|neutral` is required because the tool detects the exe as x86; move the `manifests/` folder it leaves behind into `winget/<version>/`.

## Planned next (v1.1.0)

Build key maps automatically from the keyboard layouts installed on the machine (`GetKeyboardLayoutList` + `ToUnicodeEx` per key), so any one-key-one-char layout pair (Russian, Lao, Thai Pattachote, …) works without hand-written tables. Keep the current Thai table as a fallback. UI translation (moving strings out of code) and `CONTRIBUTING.md` come later.
