# DiskPeek

**A lightweight Windows storage monitoring utility.**

DiskPeek provides a quick overview of your connected storage devices, displaying useful information about their capacity, health and temperature.

## Features

- Automatic drive detection
- SSD and HDD identification
- Drive capacity and free-space monitoring
- Filesystem and volume label detection
- Storage health monitoring
- Drive temperature monitoring
- Visual storage usage indicators
- Low-space warnings
- Manual refresh functionality
- Diagnostic information

## Screenshots

*Screenshots coming soon.*

## Requirements

- Windows 10 or later
- .NET 10 Desktop Runtime
- Administrator privileges may be required for temperature monitoring.

## Installation

1. Download `DiskPeek.exe` from the [GitHub Releases](../../releases) page.
2. Download the accompanying SHA-256 checksum file.
3. Optionally verify the executable using `CheckDiskPeek.ps1`.
4. Run `DiskPeek.exe`.

## SHA-256 Verification

DiskPeek releases include a SHA-256 checksum for integrity verification.

Download both the executable and checksum file into the same directory, then run:

`Verify-DiskPeek.ps1`

The script compares the executable's SHA-256 hash against the published checksum.

## Development

DiskPeek is developed using:

- C#
- .NET 10
- Windows Forms
- Visual Studio Community

## Roadmap

| Version | Status |
|---|---|
| 0.9 | Development milestone completed |
| 0.10 | Beta — feature completion |
| 0.11 | Beta — refinement and testing |
| 1.0 | Stable release |

## Project Status

**Current version: 0.9.4.7-INDEV**

This is an experimental development build. Features, interface elements and functionality may change before the stable release.

## License

MIT License. See [LICENSE](LICENSE) for details.

---

**DiskPeek** — Know your drives.

#LICENSE
### Icon attribution

Application icon based on artwork by WPZOOM.
Licensed under Creative Commons Attribution-ShareAlike 3.0.
https://www.wpzoom.com/
