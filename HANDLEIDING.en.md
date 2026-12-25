# LinkExtractor 2.4.0 — User guide

jurinfo-eric · Windows x64 · Freeware · Dutch interface

## 1. Safety before use

Do not store, install, distribute or run the software in a managed network without prior security assessment and explicit authorization from the network administrator. This also applies to personal use on a managed computer. On an unmanaged personal computer you must still assess safety and suitability.

The supplied VirusTotal information reports one detection: Bkav Pro — W32.Malware.33F3EDF7. The suspected false positive has not been confirmed. The scan date and total engine count remain unverified. Do not disable antivirus or SmartScreen, bypass blocks or execute the file if in doubt. Read DISCLAIMER.en.md, SECURITY.md and LICENSE.

## 2. Download and integrity

The public release is being prepared. After release, download only from https://github.com/jurinfo-eric/LinkExtractor/releases. Keep the executable in a local folder outside cloud-synced folders and network drives. It is approximately 178 MB, targets Windows x64 and bundles a .NET runtime. A separate installation is not intended.

Open PowerShell in the folder containing the file:

```powershell
Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256
```

Compare the result with:

`2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865`

Do not run a file with a different checksum. A match does not guarantee safety. Scan report: https://www.virustotal.com/gui/file/2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865/details

Run only after assessing safety and, where applicable, obtaining administrator authorization.

## 3. Select documents

- Click Bestanden kiezen (select files) to choose one or more PDF or DOCX documents.
- Click Map kiezen (select folder) to scan a folder. Submappen (subfolders) is checked by default; uncheck it to scan only the chosen folder.
- Start with local noncritical files. Preserve originals and backups.
- Wissen (clear) clears the current selection and results; it does not delete source files according to the supplied code.

## 4. Extract links

Ook URL's in tekst (include text URLs) is enabled by default and searches readable text as well as hyperlinks. Trackingparameters verwijderen (remove tracking parameters) is also enabled by default.

Click Links extraheren (extract links). Results appear in the table. Known parameters such as utm_source and gclid may be removed and identical URLs deduplicated. If a necessary parameter is removed, disable cleanup and extract again.

Only HTTP(S) URLs are supported. Scans without a text layer and text in images are not recognized by OCR. Password-protected, damaged or unusual documents may produce errors or incomplete results.

## 5. Understand privacy indicators

The table shows the URL, privacy check, reason/cleanup and availability status. Query parameters, fragments, user information, possible internal addresses and IP addresses may trigger a privacy warning. Flagged links are initially unselected.

Review every URL manually. No detected privacy risk does not mean confidential information is absent. Paths and hostnames may also be sensitive.

Alles selecteren (select all) may reselect previously excluded links. Verdachte links uitsluiten (exclude suspicious links) deselects detected risks; manual review is still necessary.

## 6. Export

Select desired links, PDF and/or Word, and verify the output folder (initially the first source folder). Choose Andere map (other folder) to select a safe local folder.

Click Exporteren (export) and confirm only after checking the URLs for confidentiality. Output filenames begin with Weblinks_, followed by date/time and a unique suffix. Reports contain clickable URLs, but availability, accuracy and currency have not been checked.

After export:
- Annuleren (cancel): stay in LinkExtractor.
- Nee (no): exit LinkExtractor.
- Ja (yes): attempt to launch the separate LinkChecker.exe, which is not included in this publication. Choose Annuleren or Nee.

Only open trusted hyperlinks in the exported document; doing so may activate the browser and network communication.

## 7. Example and troubleshooting

Test using your own DOCX containing https://example.org and the same link twice. Verify that identical URLs are deduplicated. Optionally add a link with a fictitious query parameter and check whether it is flagged. Review the resulting PDF or Word file without opening links.

No results? Check that a PDF or DOCX contains readable text or hyperlinks and that Include text URLs is enabled. Export fails? Verify the output folder, free space and access permissions.

Antivirus warning? Stop and consult your security vendor or administrator if necessary. Do not disable protections.

## 8. Help and licenses

Handleiding (manual) opens the built-in combined LinkTools guide, which also refers to LinkChecker. Over (about) shows the version and embedded license notices.

Free for personal and professional use under the freeware terms. Official documentation and reporting channels are on GitHub; do not post confidential documents or URLs in public reports. See THIRD-PARTY-NOTICES.md. This software is not a substitute for independent legal research or professional judgment.
