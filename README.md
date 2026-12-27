# Disk Switcher

Windows Forms app targeting .NET Framework 4.8.

Run `.\build.ps1` from PowerShell to compile with the .NET Framework C# compiler. With no argument it writes the debug executable to `build\debug\DiskSwitcher.exe`; with the `-Release` argument it writes `bin\Release\DiskSwitcher-<version>.exe` (and updates `bin\Release\DiskSwitcher.exe`). The version base is `2.0` (`AppVersion.Base` in `DiskSwitcher.cs`); the build segment comes from `build\number.txt`. Only release builds consume and persist the next number, and a release build also stamps `AppVersion` in `DiskSwitcher.iss` so the installer version matches the executable it embeds (example: `DiskSwitcher-2.0.5.exe`). Set `DISKSWITCHER_SIGN_PFX` (and optionally `DISKSWITCHER_SIGN_PWD`) to Authenticode-sign release output with signtool. The `.csproj` is also available for Visual Studio/MSBuild.

Installers: `DiskSwitcher.iss` builds an Inno Setup installer (`dist\DiskSwitcher-Setup-<version>.exe`, per-user, current) and `DiskSwitcher.wxs` is a legacy WiX installer from the 1.7.x era (per-machine).

At startup, the app checks GitHub Releases for [imV8er/DiskSwicher](https://github.com/imV8er/DiskSwicher) for a newer version (the version is parsed from release asset names such as `DiskSwitcher-Setup-1.7.9.exe`, since tag names are inconsistent). If a newer version is found it is downloaded and installed automatically; with automatic update turned off in Settings, a dialog offers to open the release page instead. The check runs in the background ~5 seconds after launch and fails silently (no prompt, logged to the app logs) when offline.

The Home view includes a Windows shutdown/sleep countdown (1, 5, 15, 30, 60, 120, 240, 480, 720, or 1440 minutes), a cancel action (the countdown is run by the app, so exiting cancels it and shutdown does not force-close applications), one-time restart to Safe Mode, WinGet upgrade launch, and restart-to-firmware launch. Batch actions (open/close/toggle all disks) run elevated via a separate PowerShell process with identity re-verification before each `Set-Disk` call. The Instagram handle in the footer opens `https://www.instagram.com/gokmenerbas/`.
