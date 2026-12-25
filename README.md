# Numbers

A simple C# program that prints every number from 1 to N, or from N down to 1.

Made for fun. :3

Runs on **Windows**, **Linux** and **Android**.

## Features

- Ascending or descending order, up to 100,000,000.
- Saving the result to a `.txt` file.
- English, Spanish and Ukrainian.

The screen shows the first 10,000 numbers. The saved file contains all of them.

## Usage

1. Choose a language: `en`, `es` or `uk` (anything else selects English).
2. Choose a method: `1` to increase, `2` to decrease.
3. Enter a number from 1 to 100,000,000.
4. Enter `y` or `yes` to save the result, or anything else to skip (on Android, follow the on-screen prompt).

Enter `exit` to quit.

Files are saved to:

- **Windows:** `%TEMP%\R&C\Numbers`
- **Linux:** `/tmp/R&C/Numbers` (or `$TMPDIR/R&C/Numbers` if `TMPDIR` is set)
- **Android:** `R&C/Numbers` in internal storage (usually `/storage/emulated/0/R&C/Numbers`)

## Running

Download the file for your platform from the Releases page.

**Linux:**

```bash
chmod +x Numbers_*_Desktop-Linux
./Numbers_*_Desktop-Linux
```

All releases up to and including 7.0.1 need ICU.
If it reports a missing ICU package, install `libicu` (`icu-libs` on some distributions).
On Debian and Ubuntu the package name includes a version, for example `libicu74`.
Builds from the current source do not need it.

**Android:** install the `.apk`. Saving files requires storage access ("All files access" on Android 11 and newer).

## Building

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). Android builds also need the MAUI Android workload, an Android SDK and a JDK.

```bash
# Windows and Linux
./Compile/Compile-Numbers_Desktop.sh

# Android
./Compile/Compile-Numbers_Mobile.sh

# Everything
./Compile/Compile-Numbers_All.sh
```

The output goes to `Releases/`.
Android signing is set up as described in `Compile/Mobile-Signature_Info.conf.example`.

## Project structure

| Folder | Contents |
| --- | --- |
| `Core/` | Shared logic and localization |
| `Desktop/` | Console app for Windows and Linux |
| `Mobile/` | Android app (.NET MAUI) |
| `Compile/` | Build scripts |

## Versioning

Versions follow `N1.N2.N3`, with an optional `-Platform` suffix:

- **N1:** a noticeably big change for all platforms.
- **N2:** a small change for all platforms that can be noticed in the code.
- **N3:** a change for only a specific platform.

The `Compile/` folder is not covered by versioning.

## More

- [Changelog](CHANGELOG.md)
- [Contributing guide](CONTRIBUTING.md)
- [Security policy](SECURITY.md)
- [License](LICENSE.md). By contributing, you agree that your contributions will be licensed under the project's [license](LICENSE.md).
