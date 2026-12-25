# LinkExtractor 2.4.0

**Hyperlinks uit PDF- en Word-documenten halen, met lokale verwerking.**

© 2026 jurinfo-eric · Freeware · Windows x64 · Nederlandstalige interface

[Nederlands](README.md) | [English](README.en.md)

## Download en veiligheidsinformatie

[![Download voor Windows 64-bit](https://img.shields.io/badge/Download-Windows%2064--bit-blue?style=for-the-badge)](https://github.com/jurinfo-eric/Linkextractor/releases/download/v2.4.0/LinkExtractor.exe)

> [!IMPORTANT]
> **Plaats, installeer, verspreid of gebruik deze software niet binnen een beheerd netwerk zonder voorafgaande veiligheidscontrole en uitdrukkelijke toestemming van de netwerkbeheerder. Ook niet voor persoonlijk gebruik op een beheerde computer.** Een VirusTotal-scan vervangt die controle niet.

De eerste openbare release is nog in voorbereiding. Download na vrijgave uitsluitend via de [officiële GitHub Releases](https://github.com/jurinfo-eric/LinkExtractor/releases). Het zelfstandig uitvoerbare EXE-bestand is circa 178 MB en bevat een .NET-runtime (8.0.34); geen afzonderlijke runtime-installatie is voorzien. De werking op uw Windows-configuratie dient te worden beoordeeld.

> [!WARNING]
> Volgens de aangeleverde VirusTotal-informatie is er één detectie: **Bkav Pro — W32.Malware.33F3EDF7**. De auteur vermoedt een vals-positieve melding, maar dit is niet bevestigd. Scandatum en totaal aantal engines zijn nog niet geverifieerd. Een scan of correcte controlesom vormt geen veiligheidsgarantie. Er is geen ingebed Authenticode-certificaat aangetroffen; externe catalogusondertekening werd niet gecontroleerd. Laat antivirus en SmartScreen actief en voer het bestand bij twijfel niet uit.

- [VirusTotal-rapport](https://www.virustotal.com/gui/file/2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865/details)
- SHA-256: `2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865`

Controleer het bestand in PowerShell vanuit de downloadmap:

```powershell
Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256
```

## Wat kan LinkExtractor?

| Functie | Beschrijving |
|---|---|
| Documenten | PDF en DOCX, bestanden of mappen; eventueel submappen |
| Extractie | Aanklikbare HTTP(S)-links en optioneel uitgeschreven URL's |
| Opschoning | Bekende trackingparameters verwijderen en dubbele URL's samenvoegen |
| Privacy | Waarschuwingen bij bepaalde URL-kenmerken; handmatige selectie |
| Export | Overzicht in PDF en/of Word met aanklikbare URL's |

Geen OCR, geen online bereikbaarheidscontrole, geen garantie op volledige extractie of herkenning van gevoelige URL's. De eigen broncode bevat geen directe HTTP-aanvragen; het EXE is niet onafhankelijk op netwerkgedrag getest.

## Snel aan de slag

1. Lees de [disclaimer](DISCLAIMER.md) en [licentie](LICENSE) en beoordeel de veiligheidsinformatie. Gebruik bij twijfel het programma niet.
2. Kies lokale PDF- of DOCX-bestanden via **Bestanden kiezen** of **Map kiezen**.
3. Klik **Links extraheren** en controleer alle URL's. Verdachte links zijn standaard niet geselecteerd.
4. Selecteer de gewenste links, uitvoerformaten en uitvoermap; klik op **Exporteren** en bevestig de privacycontrole.
5. Kies na export **Annuleren** om verder te werken of **Nee** om af te sluiten. **Ja** vereist het afzonderlijke programma LinkChecker, dat niet wordt meegeleverd.

## Documentatie

- [Handleiding PDF](LinkExtractor_Handleiding.pdf) · [Handleiding Markdown](HANDLEIDING.md)
- [Privacy](PRIVACY.md) · [Veiligheid en meldingen](SECURITY.md) · [Disclaimer](DISCLAIMER.md)
- [Freewarelicentie](LICENSE) · [Externe licenties](THIRD-PARTY-NOTICES.md) · [Compileren](BUILD.md)

Gebruik is gratis voor persoonlijke en professionele doeleinden, onder de licentievoorwaarden. Broncode is beschikbaar voor inzage en eigen aanpassingen; dit is geen formele opensourcelicentie. Verspreiding buiten de toegestane GitHub-platformfuncties vereist toestemming, met behoud van dwingend recht en externe licenties. Geen gegarandeerd onderhoud of ondersteuning.

De publicatie van het EXE blijft afhankelijk van afronding van de licentie- en veiligheidscontrole.
