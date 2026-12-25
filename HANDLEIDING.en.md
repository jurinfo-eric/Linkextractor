# LinkExtractor 2.4.0 — User guide

## Before use
Do not store, install, distribute or run this software in a managed network without prior security assessment and explicit authorization from the responsible network administrator. This also applies to personal use on a managed computer. Do not disable security software; if in doubt, do not run the program. Reported by the author: one detection, Bkav Pro — W32.Malware.33F3EDF7; suspected false positive, not confirmed. Scan date and total engine count remain unverified. A scan is not a safety guarantee.

## Download
Use official releases only. In PowerShell run Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256 and compare with 2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865.

## Select documents
Choose Bestanden kiezen (files) or Map kiezen (folder). PDF and DOCX; Submappen (subfolders) is enabled by default. Use local noncritical test files.

## Extract
Ook URL’s in tekst (text URLs) and Trackingparameters verwijderen (remove tracking parameters) are enabled by default. Click Links extraheren. No OCR; HTTP(S) only. Disable tracking removal and extract again if parameters are needed.

## Privacy
Review every URL. Parameters, fragments, credentials, possible internal addresses and IP addresses are flagged. Flagged links are initially unselected. No flag does not guarantee privacy.

## Export
Select links, PDF and/or Word and output folder. Click Exporteren and confirm privacy review. Links are clickable but not checked for availability. Choose Annuleren to stay open, Nee to exit. Ja requires LinkChecker.exe, not included.

## Help
Handleiding opens the bundled combined LinkTools manual. Over shows version and licenses. Check file types, permissions and error messages; retain originals.
