# Disk Switcher

**TR:** İşletim sistemini kullanmayan diskleri tek tıkla çevrimdışı / çevrimiçi yapan, çıkarılabilir diskleri çıkarıp geri getiren küçük bir Windows uygulaması. Yanında uyku/kapatma zamanlayıcısı ve birkaç bakım kısayolu da vardır.

**EN:** A small Windows app that takes disks not used by the operating system offline or online in one click, and ejects and restores removable drives. It also has a sleep/shutdown timer and a few maintenance shortcuts.

## Ekran görüntüleri / Screenshots

<!-- docs/screenshots/ altına eklenecek / to be added under docs/screenshots/:
![Ana pencere / Main window](docs/screenshots/main.png)
![Tepsi menüsü / Tray menu](docs/screenshots/tray.png)
Görüntülerde disk seri numarası, kişisel birim etiketi veya klasör adı görünmemeli.
No disk serial numbers, personal volume labels or folder names in the images. -->

*Yakında / Coming soon.*

## Özellikler

- Disk listesi: çevrimiçi/çevrimdışı durumu, sürücü harfleri, doluluk ve okuma/yazma hızı
- Diskleri tek tek ya da toplu olarak aç, kapat, tersine çevir; çıkarılabilir diskleri çıkar ve geri getir
- Windows'un ve sayfalama dosyasının bulunduğu diskler korunur
- Disk sağ tık menüsü: klasörü aç, biçimlendir, CHKDSK, yeniden adlandır, en iyi duruma getir, Disk Temizleme (cleanmgr), en büyük 10 dosyayı Gezgin arama penceresinde listele
- Zamanlanmış uyku veya kapatma (1 dakika – 24 saat). Geri sayımı uygulama yürütür: uygulamadan çıkarsanız iptal olur; kapatma, programları zorla kapatmaz. Son 30 saniyede çıkan uyarıdan iptal edebilir veya 9 dakika erteleyebilirsiniz
- Kısayollar: ağ sıfırlama, SFC/DISM onarımı, Disk Yönetimi, `winget upgrade --all`, Chrome güncelleme sayfası, sürücü taraması, bir kerelik Güvenli Mod, BIOS/UEFI'ye yeniden başlatma
- "Activate": internetten üçüncü taraf Microsoft Activation Scripts (MAS) betiğini indirip çalıştırır
- Bütün araçlar ve disk işlemleri ⚙ ve sistem tepsisi menüsünde de bulunur; Türkçe/İngilizce arayüz, Windows açık/koyu temasına uyum
- GitHub Releases üzerinden otomatik güncelleme (Ayarlar'dan kapatılabilir); elle denetimde "Güncelle" düğmesi de sessizce kurar. Kurulum dosyası yalnızca HTTPS ile bu depodan indirilir ve SHA-256 değeri doğrulanmadan çalıştırılmaz

## Features

- Disk list with online/offline state, drive letters, usage and read/write speed
- Open, close or toggle disks one by one or all at once; eject and restore removable drives
- The disks holding Windows and the paging file are protected
- Disk context menu: open folder, format, CHKDSK, rename, optimize, Disk Cleanup (cleanmgr), list the 10 largest files in an Explorer search window
- Scheduled sleep or shutdown (1 minute – 24 hours). The app runs the countdown: exiting cancels it, and shutdown does not force-close programs. A warning in the last 30 seconds lets you cancel or snooze for 9 minutes
- Shortcuts: network reset, SFC/DISM repair, Disk Management, `winget upgrade --all`, Chrome update page, driver scan, one-time Safe Mode, restart to BIOS/UEFI
- "Activate": downloads and runs the third-party Microsoft Activation Scripts (MAS) from the internet
- All tools and disk actions are also in the ⚙ and system tray menu; Turkish/English interface, follows the Windows light/dark theme
- Automatic updates from GitHub Releases (can be turned off in Settings); the "Update" button after a manual check also installs silently. The installer is downloaded only over HTTPS from this repository and is not run unless its SHA-256 matches

## Kurulum / Installation

1. [Releases](https://github.com/imV8er/DiskSwitcher/releases/latest) sayfasından `DiskSwitcher-Setup-<sürüm>.exe` dosyasını indirin. / Download `DiskSwitcher-Setup-<version>.exe` from the Releases page.
2. Dosyayı çalıştırın; yönetici izni istemeden yalnızca sizin kullanıcınıza kurulur. / Run it; it installs for your user only, without administrator rights.
3. Kurulum dosyası imzasız olduğu için Windows SmartScreen uyarı verebilir. / The installer is not code-signed, so Windows SmartScreen may warn you.

## Sistem gereksinimleri / Requirements

- Windows 10 veya 11 / Windows 10 or 11
- .NET Framework 4.8
- Disk ve sistem işlemleri için yönetici onayı (UAC) / Administrator approval (UAC) for disk and system actions

## Derleme / Building

Run `.\build.ps1` from PowerShell to compile with the C# compiler. With no argument it writes the debug executable to `build\debug\DiskSwitcher.exe`; with `-Release` it writes `bin\Release\DiskSwitcher-<version>.exe` (and updates `bin\Release\DiskSwitcher.exe`). The version base is `2.0` (`AppVersion.Base` in `DiskSwitcher.cs`); the build number comes from `build\number.txt`. Only release builds consume the next number, and they also stamp `AppVersion` in `DiskSwitcher.iss`. Set `DISKSWITCHER_SIGN_PFX` (and optionally `DISKSWITCHER_SIGN_PWD`) to Authenticode-sign release output with signtool. The `.csproj` is also available for Visual Studio/MSBuild.

`DiskSwitcher.iss` builds the Inno Setup installer (`dist\DiskSwitcher-Setup-<version>.exe`). `DiskSwitcher.wxs` is a legacy WiX installer from the 1.7.x era.

The update check runs about 5 seconds after launch against the GitHub releases API, trying `imV8er/DiskSwitcher` first and then `imV8er/DiskSwicher`. The version is parsed from release asset names. A release asset without a `sha256:` digest is never installed.
