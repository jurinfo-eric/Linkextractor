# Externe licenties / Third-party notices

## Vastgestelde componenten / Identified components

De volgende versies zijn uit de .NET single-file bundel van het oorspronkelijke EXE gehaald zonder het uit te voeren. The versions below were identified by reading the original executable's .NET bundle without executing it.

| Component | Version | License / evidence |
|---|---|---|
| PDFsharp-GDI | 6.2.0 | MIT, © 2025 empira |
| PdfPig | 0.1.11 | Apache-2.0, UglyToad |
| DocumentFormat.OpenXml | 3.3.0 | MIT, © Microsoft Corporation |
| DocumentFormat.OpenXml.Framework | 3.3.0 | MIT, © Microsoft Corporation |
| Microsoft.Extensions.DependencyInjection | 8.0.1 | MIT |
| Microsoft.Extensions.DependencyInjection.Abstractions | 8.0.2 | MIT |
| Microsoft.Extensions.Logging | 8.0.1 | MIT |
| Microsoft.Extensions.Logging.Abstractions | 8.0.2 | MIT |
| Microsoft.Extensions.Options | 8.0.2 | MIT |
| Microsoft.Extensions.Primitives | 8.0.0 | MIT |
| System.IO.Packaging | 8.0.1 | MIT; identified in build notices |
| System.Security.Cryptography.Pkcs | 8.0.1 | MIT; identified in build notices |
| Microsoft.NETCore.App.Runtime.win-x64 | 8.0.34 | Windows runtime distribution terms and third-party notices |
| Microsoft.WindowsDesktop.App.Runtime.win-x64 | 8.0.34 | Windows runtime distribution terms and third-party notices |

System.IO.Packaging and System.Security.Cryptography.Pkcs are listed in the embedded restore notices but not separately in the executable's dependency-library list. Their precise binary provenance requires further review.

## Meegeleverde teksten / Included texts

- [ThirdPartyLicenses.txt](licenses/ThirdPartyLicenses.txt): exact embedded resource recovered from LinkExtractor.dll inside the original EXE (576,169 bytes). Includes package metadata, copyright statements, notices and generic MIT and Apache 2.0 texts. The original source placeholder was replaced by this exact resource; no EXE modification.
- [LinkExtractor.deps.json](licenses/LinkExtractor.deps.json) and [LinkExtractor.runtimeconfig.json](licenses/LinkExtractor.runtimeconfig.json): original embedded manifests, not reconstructed.
- [MIT](LinkExtractor/MIT.txt) and [Apache-2.0](LinkExtractor/Apache-2.0.txt): original generic source-project license texts.

The author's freeware conditions apply solely to the author's material, not to third-party components. Preserve the upstream copyright notices and licenses when redistributing those components.

## Bronverwijzingen / References

- PDFsharp: https://www.nuget.org/packages/PDFsharp-GDI/6.2.0 and https://github.com/empira/PDFsharp
- PdfPig: https://www.nuget.org/packages/PdfPig/0.1.11 and https://github.com/UglyToad/PdfPig
- Open XML SDK: https://www.nuget.org/packages/DocumentFormat.OpenXml/3.3.0
- .NET distribution terms: https://github.com/dotnet/core/blob/main/license-information.md
- .NET runtime license notices: https://github.com/dotnet/runtime
- Windows Forms: https://github.com/dotnet/winforms

The three direct dependency license types agree with the embedded metadata and public project information. The .NET source is primarily MIT; Windows product distributions and runtime packs can have separate .NET Library License terms. Do not treat the runtime as merely a generic MIT component.

## Resterende controle vóór openbare verspreiding / Remaining publication gate

De teruggevonden tekst is niet automatisch bewijs dat alle verplichte kennisgevingen aanwezig zijn. Controleer de exacte runtimepacks versie 8.0.34, hun LICENSE, THIRD-PARTY-NOTICES en eventuele extra voorwaarden; controleer ook upstream copyright/NOTICE-bestanden van de exacte PdfPig, PDFsharp en Open XML-versies. Gebruik de originele buildcache of officiële NuGet-pakketten; voeg de originele teksten ongewijzigd toe. Controleer daarnaast de actuele kwetsbaarheden van alle componenten. Niet publiceren zolang de volledigheid en toepasselijke voorwaarden niet zijn bevestigd.

The recovered file is not proof of complete compliance. Verify exact runtime packs and upstream license/NOTICE files; preserve original notices, check current vulnerabilities and do not publish until review is complete. See the separate maintainer instructions.

The separate newly generated PDF guides embed DejaVu Sans fonts; their accompanying distribution notice is in [DejaVu-font-license.txt](licenses/DejaVu-font-license.txt). This does not change the original executable.
