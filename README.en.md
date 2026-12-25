# LinkExtractor 2.4.0

**Extract hyperlinks from PDF and Word documents using local processing.**

© 2026 jurinfo-eric · Freeware · Windows x64 · Dutch-language interface

[Nederlands](README.md) | [English](README.en.md)

## Download and safety information

> [!IMPORTANT]
> **Do not store, install, distribute or run this software in a managed network without prior security assessment and explicit authorization from the network administrator, including personal use on a managed computer.** A VirusTotal scan does not replace that assessment.

The first public release is being prepared. After release, download only from the [official GitHub Releases](https://github.com/jurinfo-eric/LinkExtractor/releases). The standalone EXE is approximately 178 MB and bundles .NET runtime 8.0.34; a separate runtime installation is not intended. Assess compatibility with your Windows configuration.

> [!WARNING]
> The supplied VirusTotal information reports one detection: **Bkav Pro — W32.Malware.33F3EDF7**. The author suspects a false positive, but this is not confirmed. The scan date and total engine count remain unverified. A scan or matching checksum does not guarantee safety. No embedded Authenticode certificate was found; external catalog signing was not checked. Keep antivirus and SmartScreen active and do not run the file if in doubt.

- [VirusTotal report](https://www.virustotal.com/gui/file/2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865/details)
- SHA-256: `2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865`

Check the file in Windows PowerShell from the download folder:

```powershell
Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256
```

## Features

| Feature | Description |
|---|---|
| Documents | PDF and DOCX files or folders; optional subfolders |
| Extraction | Clickable HTTP(S) links and optional plain-text URLs |
| Cleanup | Remove known tracking parameters and deduplicate URLs |
| Privacy | Flag certain URL characteristics; manual selection |
| Export | PDF and/or Word overview with clickable links |

No OCR or online availability checks; no guarantee of complete extraction or detection of sensitive URLs. The application source contains no direct HTTP requests; binary network behaviour has not been independently tested.

## Quick start

1. Read the [disclaimer](DISCLAIMER.en.md) and [license](LICENSE), and assess safety. Do not run if in doubt.
2. Choose local PDF or DOCX files using **Bestanden kiezen** (select files) or **Map kiezen** (select folder).
3. Click **Links extraheren** and review every URL. Flagged links are initially unselected.
4. Select links, formats and output folder, click **Exporteren**, and confirm the privacy review.
5. After export choose **Annuleren** to continue or **Nee** to exit. **Ja** requires the separate LinkChecker program, which is not included.

## Documentation

- [English PDF guide](LinkExtractor_Handleiding.en.pdf) · [Markdown guide](HANDLEIDING.en.md)
- [Privacy](PRIVACY.md) · [Security and reporting](SECURITY.md) · [Disclaimer](DISCLAIMER.en.md)
- [Freeware license](LICENSE) · [Third-party notices](THIRD-PARTY-NOTICES.md) · [Build](BUILD.md)

Free for personal and professional use under the license terms. Source is available for inspection and own-use modifications; this is not a formal open-source license. Redistribution outside permitted GitHub platform functions requires authorization, subject to mandatory law and third-party licenses. No guaranteed maintenance or support.

The EXE remains subject to completion of licensing and security review before public release.
