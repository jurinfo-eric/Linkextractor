# DISCLAIMER – TERMS OF USE, SAFETY WARNINGS AND LIMITATION OF LIABILITY

LinkExtractor v2.4.0 — jurinfo-eric. English translation of the Dutch disclaimer.

## 1. General – availability free of charge

The software is made available free of charge to assist users with certain administrative, legal, documentary or other tasks.

It is provided as is and as available, without any express or implied warranty, except where mandatory law provides otherwise.

Although care is sought in developing, compiling and checking the software, it cannot be guaranteed to be completely error-free, uninterrupted, secure or suitable for every particular application, computer configuration or circumstance of use.

## 2. Antivirus checks via VirusTotal

Where expressly stated for the relevant version, the executable is checked via VirusTotal before publication. VirusTotal is an independent online platform that allows files to be examined by multiple antivirus products and security systems.

- Program: LinkExtractor
- Version: 2.4.0
- Scan date: not yet verified
- Result: one reported detection; total number of engines not yet verified
- Report: https://www.virustotal.com/gui/file/2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865/details
- SHA-256: 2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865

Users can consult and assess the scan result independently. A favourable VirusTotal result does not guarantee that the file is free of malware, vulnerabilities or other security risks. Results may change over time due to new definitions, changed detection methods or further security analyses.

## 3. Possible false-positive antivirus detections

According to the information supplied, one engine, Bkav Pro, reported W32.Malware.33F3EDF7. The author suspects a false positive, but this has not been confirmed. The scan date and total engine count remain unverified. A scan is not a guarantee of safety.

One or more antivirus products may mark an executable as suspicious, unwanted or potentially harmful even if it contains no malicious functionality. Such an incorrect detection is generally known as a false positive.

Earlier checks of software developed by the author included isolated reports from Bkav Pro while almost all other antivirus products reported no threat.

Such reports may relate to:
- Heuristic or behaviour-based detection methods.
- The small number of users of recently developed software.
- Lack of an established digital reputation.
- Lack of a digital signing certificate.
- The way a self-contained executable is assembled.
- Embedded libraries and runtime components.
- The way certain files are loaded or unpacked at runtime.

The actual cause of this detection has not been established. An isolated detection may be a false positive, but should not be treated as such without further investigation. The author cannot guarantee that it is incorrect or that it will disappear in future scans.

Users are expressly advised to assess the available scan results independently and not to execute the program if in doubt.

## 4. Windows Defender SmartScreen and other Windows security warnings

When downloading or running the software, Microsoft Windows Defender SmartScreen or another Windows security feature may display a warning, including:
- Windows protected your PC.
- Unknown publisher.
- Unrecognized app.
- The file is not commonly downloaded.
- Running this file may pose a risk.

Such warnings may relate to the lack of a digital signing certificate, limited download history or the absence of an established digital reputation. A warning does not necessarily mean that the program contains malware. Conversely, absence of a warning does not guarantee safety.

Users should carefully assess every warning and decide whether to run the program within applicable security rules. The author does not advise disabling or bypassing Windows Defender SmartScreen, Microsoft Defender Antivirus or other safeguards.

## 5. Users' antivirus and security software

Users' antivirus or security products may temporarily delay, prevent or block downloading, opening or running the software. The executable may:
- Undergo additional security checks.
- Be run temporarily in an isolated environment.
- Be quarantined.
- Be automatically removed.
- Be classified as unknown, suspicious or potentially unwanted.

This may occur with Microsoft Defender Antivirus, AVG, Avast, Norton, Bitdefender, McAfee, ESET, Kaspersky or other products. Their assessment methods are outside the author's control.

Users are advised to keep antivirus and other protections active and current. If a warning or block occurs, do not run the file without further investigation; consult the antivirus vendor or system administrator if necessary. The author does not recommend disabling antivirus, reducing security settings or creating blanket exceptions for the software.

## 6. Digital signatures and certificates

Unless expressly stated otherwise, the software may be distributed without a commercial code-signing certificate. In view of its free-of-charge nature, paid certification or reputation services are not necessarily used.

The supplied executable has no embedded Authenticode certificate according to a static PE-header check; external catalog signing was not checked.

The absence of a digital signature does not in itself mean that software contains malicious code. A digital signature can help verify the publisher's identity and the integrity of a signed file, but cannot guarantee that software is safe, error-free or free of vulnerabilities. Signed software may also trigger antivirus detections and security warnings.

## 7. Authenticity of downloaded files

Users are advised to obtain the software only from the author's official publication channels, such as the official GitHub repository and associated GitHub Releases.

Where a SHA-256 checksum is published, compare it with the checksum of the downloaded file. In Windows PowerShell, from the folder containing the EXE, use:

```powershell
Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256
```

A matching checksum shows that the downloaded file corresponds to the file for which that checksum was published, provided that the published checksum itself is authentic. A match does not independently establish safety.

The author cannot vouch for files modified, repackaged, distributed or made available by third parties through unofficial channels.

## 8. Technical dependencies and external libraries

The software may use external libraries, frameworks, runtime components and other technical dependencies, including Microsoft .NET and third-party libraries. See THIRD-PARTY-NOTICES.md for the identified versions and remaining verification requirements.

During development, supported software versions and current security updates are sought where reasonably possible. Nevertheless, faults, vulnerabilities or other security issues may be discovered in such components later.

Self-contained executables may include their own runtime, which is not necessarily updated when users update their operating system or a separately installed runtime. Users are therefore advised to consult the latest available version of the software. The author guarantees no particular period of maintenance, updates or support for any published version.

## 9. Processing files and data

According to the supplied source code, LinkExtractor processes documents locally. Exported files contain clickable URLs; opening them can cause network communication. Do not use synchronized folders for confidential data. Optional launching of LinkChecker is a separate action; it is not included in this release.

Users remain responsible for files and data submitted to the software. Unless expressly stated otherwise, the software should not be assumed suitable for every possible file format, document structure, file size or exceptional technical circumstance.

Users are expressly advised to:
- Make backups of important files first.
- Preserve original documents carefully.
- First test the software using noncritical files.
- Independently verify the results.
- Not supply confidential or sensitive files to external online checking services unless authorized to do so.
- Comply with applicable data protection, professional secrecy and confidentiality rules.

Actual data processing, any network communication and use of external services are described in the relevant program documentation where applicable.

## 10. Legal and documentary applications

LinkExtractor performs no OCR or availability checks; its privacy indicators are not exhaustive.

When used to process, organize, analyse, facilitate access to or consult legal documents, legislation, case law, Belgian Official Gazette publications or other official documents, the software serves solely as an aid.

Automatically generated results, such as bookmarks, tables of contents, hyperlinks, classifications, references, summaries and other processing results, may be incomplete or incorrect. These examples refer to software generally; LinkExtractor specifically extracts hyperlinks.

The software does not replace independent legal research, professional judgment or consultation of official and authentic sources. Where a generated result conflicts with the applicable official or authentic source, users must rely on the legally authoritative source. Users remain responsible for checking the currency, accuracy, completeness and legal relevance of information used.

## 11. Personal and professional use in managed network environments

The software is free for personal and professional use, subject to the license, applicable law and security rules.

Do not store, install, distribute, deploy or run the software on a managed network, network server, shared network drive or computer in a managed environment without prior security assessment and explicit authorization from the responsible network administrator, system administrator or IT officer. This requirement also applies to personal use on a computer within a managed network.

This includes businesses, law firms, public services, judicial institutions, educational institutions and other organizations with managed IT infrastructure. Users must comply with internal IT and security rules. Free availability does not authorize bypassing organizational safeguards, access controls or installation restrictions.

A VirusTotal scan and availability of source code do not replace the required prior administrative security assessment. On an unmanaged personal computer users must still assess safety and suitability, keep protections active and current, and verify the checksum and scan information. Do not execute the software if in doubt.

## 12. Use at the user's own responsibility

Downloading, installing, opening and using the software is at the user's own responsibility to the extent permitted by law. Users must assess whether the software is suitable for the intended purpose and whether available technical and security information is sufficient for responsible use.

If in doubt about safety, reliability, suitability or correct operation, postpone or discontinue use.

## 13. Limitation of liability

To the extent permitted by applicable law, the author cannot be held liable for damage resulting from downloading, installing, running, using or being unable to use the software. This includes, insofar as such a limitation is legally permitted:
- Loss, damage or alteration of files and data.
- Technical faults and system problems.
- Incorrect, incomplete or misleading results.
- Loss of time, income or business opportunities.
- Interruption of professional or administrative work.
- Antivirus warnings, blocks or quarantine measures.
- Security incidents and problems with external components.
- Damage from incorrect, imprudent or unintended use.
- Direct, indirect and consequential damage.

Nothing in this disclaimer seeks to exclude or limit liability where such exclusion or limitation is prohibited by applicable law. In particular, it does not affect liability for intentional fault, fault affecting life or physical integrity, or other liability or legal rights that cannot lawfully be derogated from. Nor does it seek to deprive a contract of its essential substance.

## 14. Source code and license terms

See LICENSE and THIRD-PARTY-NOTICES.md. If source code is publicly available, users may consult, inspect, compile or modify it within applicable license terms. Source availability provides an additional opportunity for transparency and review, but cannot guarantee that the software was independently audited or certified.

The software and included third-party components may be governed by separate licenses. This disclaimer does not prejudice rights, obligations or warranties arising from applicable software licenses or mandatory law.

## 15. Maintenance, support and future versions

Free availability does not constitute a commitment to ongoing technical support, development, bug fixes, security updates or compatibility with future operating system and third-party software versions.

Subject to applicable licenses and legal obligations, the author reserves the right to modify, suspend or discontinue development, support or distribution.

Errors, security issues and suspected false positives may be reported through the designated contact or reporting channels. Use the private channel described in SECURITY.md for sensitive vulnerability reports when enabled. Do not disclose confidential information publicly.

## 16. Applicable law and statutory protection

Belgian law applies insofar as legally permitted. This choice does not prejudice protections that users enjoy under applicable mandatory national, European or international law.

If any provision is wholly or partly invalid, void or unenforceable, the remaining provisions continue to apply insofar as legally possible.

## 17. Final provision

Before downloading or running the software, users are requested to read this disclaimer, available documentation, applicable license terms and published security information.

The author seeks to make free software available transparently, carefully and responsibly, without offering absolute guarantees of safety, reliability, completeness or suitability.

If in doubt about safety or correct operation, do not execute the software.
