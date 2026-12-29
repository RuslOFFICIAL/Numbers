# Changelog

All notable changes to **Numbers** are listed here, newest first.

The format is based on [Keep a Changelog](https://keepachangelog.com/), and this project follows [Semantic Versioning](https://semver.org/).

Each version's date is the date of its last commit.

## [Unreleased]

### Security
- Restricted reading configuration files to only needed variables.

## [7.1.0] - 2026-12-29

### Changed
- Desktop (Linux): files are now saved to `~/.local/share/R&C/Numbers` (or `$XDG_DATA_HOME/R&C/Numbers`).
- Mobile: files are now saved to `Documents/R&C/Numbers`.
- Result filenames now include milliseconds.
- Updated save locations and Android storage access details in `README.md`.

### Fixed
- An interrupted save no longer leaves an unfinished file that looks complete; data is written to a `.part` file first.
- Desktop: Ctrl+C during a save now cancels it and removes the unfinished file.
- Build: a failed build no longer deletes the previous release files.

### Security
- Desktop (Linux): no longer saves to shared `/tmp`, where other users could plant symlinks.
- Saving no longer overwrites or follows an existing file or link.
- Mobile: removed "All files access" and storage read permissions; disabled app data backup.
- Build: Android signing passwords are no longer passed on the command line.
- Added keystore files to `.gitignore`.

## [7.0.3] - 2026-12-27

### Changed
- Cosmetic strings changes.

## [7.0.2] - 2026-12-26

### Added
- `v` before version.

### Changed
- Desktop (Linux): enabled invariant globalization, with Spanish and Ukrainian number separators now set in `AppText.cs`.
- Rewrote `README.md`.
- Code comments.
- `[]` names in `.md` files.

### Fixed
- Desktop (Linux): crash on startup when `libicu` is not installed.

## [7.0.1] - 2026-12-21

### Added
- `CONTRIBUTORS.md`.

### Changed
- `#!/bin/bash` to `#!/usr/bin/env bash` in `.sh` scripts.

### Fixed
- Bugs.

## [7.0.0] - 2026-12-20

### Added
- `CHANGELOG.md`, `SECURITY.md` and `.gitattributes`.

### Changed
- Moved shared logic of Desktop and Mobile to `Core/` (`NumbersEngine`, `TerminalSession`, `AppText`, shared localization). Platform code only implements `IPlatform`.
- Updated `.gitignore`.
- Replaced `zxjljgugvj` attribution with `ie550vxs` in `LanguageManager.cs` and removed `you` phrasing in scripts and documentation.
- `.bat` scripts to `.sh`.
- Tabs to spaces in files.
- ASCII `.png` in mobile.

### Fixed
- Desktop: endless loop when the input stream ends; literal `\n` in the file-system error; broken `\n` in Windows paths; files saved to the current folder on Linux when `TEMP` is unset.
- Mobile: swapped Spanish and Ukrainian `ErrorPermissionPrompt`; input stuck disabled after an error; `exit` not stopping the flow; clipped input field on narrow screens; "All files access" on Android 11+.
- Build: stale `net9.0-android` conditions, APK name detection, missing `Releases` folder.

## [6.5.0] - 2026-10-31

### Changed
- Updated .NET SDK target from `9.0` to `10.0`.
- Updated `LICENSE.md` from MIT to GPL and updated `CONTRIBUTING.md`.
- Converted line endings from CRLF to LF across the project and suppressed out-of-support warnings in `Numbers_Mobile.csproj`.

### Fixed
- Mobile UI bug in `Mobile/MainPage.xaml.cs` and build script formatting.

## [6.4.2] - 2026-10-20

### Added
- `LICENSE.md` (MIT), `CONTRIBUTING.md`, and `CODE_OF_CONDUCT.md`.

### Changed
- Updated `README.md`, `Mobile-Signature_Info.conf.example`, and batch script formatting (`&` to ` & `).

## [6.4.1] - 2026-08-29

### Changed
- Updated Spanish and Ukrainian localizations for Desktop and Mobile.

## [6.4.0] - 2026-08-26

### Added
- `"exit"` option at every input prompt to exit the program.

### Changed
- Made compiled Linux executable file executable automatically in `Compile-Numbers_Desktop.bat`.

## [6.3.0] - 2026-08-03

### Added
- Execution loop and language selection option on every iteration in the Desktop version.

## [6.2.0] - 2026-07-19

### Changed
- Updated separator line behavior in Mobile version.

### Fixed
- Issue #2 across Desktop and Mobile.

## [6.1.0] - 2026-07-19

### Changed
- Renamed Android project/folder to Mobile (`Numbers_Mobile`).
- Version is back to three digits.

## [6.0.0.0] - 2026-07-15

### Added
- Linux support and unified `Desktop` project (`Numbers_Desktop`).

### Fixed
- Issue #1 in Windows version.

## [5.4.0.1-Windows] - 2026-07-13

### Fixed
- Preventive bugfix in `Windows/Program.cs`.

## [5.4.0.0] - 2026-07-13

### Added
- Re-added `displayLimit` on Android and updated compile scripts.

### Fixed
- Bug in Android and Windows output handling.

## [5.3.0.1-Android] - 2026-07-13

### Changed
- Cosmetic update for the Android UI (`MainPage.xaml`).

## [5.3.0.0] - 2026-07-13

### Fixed
- Fixes and updates to compile scripts.

## [5.2.0.0] - 2026-07-13

### Changed
- Version update across project files and `README.md`.

## [5.1.0] - 2026-07-13

### Fixed
- Fixes in Android and localization files.

## [5.0.0] - 2026-07-13

### Added
- New number output method and `LanguageManager` (contributed by `@zxjljgugvj`).
- `Compile/` folder with build scripts for Windows, Android, and All platforms.

## [4.1.0] - 2026-07-12

### Changed
- Updated Spanish and Ukrainian localizations.

### Removed
- Individual platform README files in favor of the root `README.md`.

## [4.0.0] - 2026-07-12

### Added
- English and Spanish localizations (`Strings.resx`, `Strings.es.resx`).

## [3.0.0] - 2026-06-26

### Changed
- Updated `README.md` documentation.

## [2.0.0] - 2026-06-08

### Changed
- Set platform-specific version variables to resolve build errors.

## [1.1.1-Android] - 2026-06-07

### Changed
- Minor static modifier update in `Android/MainPage.xaml.cs`.

## [1.1.0] - 2026-06-06

### Changed
- Updated version numbering scheme and `README.md`.

## [1.0.1] - 2026-06-05

### Changed
- Updated .NET target version from 8.0 to 9.0 and updated description.

## [1.0] - 2026-06-05

### Added
- Initial release combining Windows and Android versions of Numbers in one repository.
