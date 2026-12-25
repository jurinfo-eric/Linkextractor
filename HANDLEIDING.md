# LinkExtractor 2.4.0 — Handleiding

jurinfo-eric · Windows x64 · Freeware

## 1. Veiligheid vóór gebruik

Plaats, installeer, verspreid of gebruik de software niet binnen een beheerd netwerk zonder voorafgaande veiligheidscontrole en uitdrukkelijke toestemming van de netwerkbeheerder. Dit geldt ook voor persoonlijk gebruik op een beheerde computer. Op een persoonlijke, onbeheerde computer moet u eveneens de veiligheid en geschiktheid beoordelen.

Volgens de aangeleverde VirusTotal-informatie is er één detectie: Bkav Pro — W32.Malware.33F3EDF7. Het vermoeden van een vals-positieve melding is niet bevestigd. De scandatum en het totaal aantal engines zijn nog niet geverifieerd. Schakel antivirus of SmartScreen niet uit, omzeil geen blokkeringen en voer het bestand bij twijfel niet uit. Lees DISCLAIMER.md, SECURITY.md en LICENSE.

## 2. Download en integriteit

De openbare release is in voorbereiding. Download na vrijgave uitsluitend via https://github.com/jurinfo-eric/LinkExtractor/releases. Bewaar het EXE-bestand in een lokale map buiten cloud- en netwerkschijven. Het bestand is circa 178 MB, Windows x64, en bevat een .NET-runtime. Er is geen afzonderlijke installatie voorzien.

Open PowerShell in de map met het bestand:

```powershell
Get-FileHash -Path ".\LinkExtractor.exe" -Algorithm SHA256
```

Vergelijk de uitkomst met:

`2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865`

Een afwijking betekent: bestand niet uitvoeren. Een gelijke hash is geen veiligheidsgarantie. Scanrapport: https://www.virustotal.com/gui/file/2e3ff516e35dd0836b05252dceb02ad18b68cc8dc486026d3e333cf484484865/details

Start alleen na eigen veiligheidsbeoordeling en, indien van toepassing, toestemming van de beheerder.

## 3. Documenten selecteren

- Klik Bestanden kiezen om één of meer PDF- of DOCX-documenten te selecteren.
- Klik Map kiezen om een map te doorzoeken. Submappen is standaard aangevinkt; vink uit voor uitsluitend de gekozen map.
- Kies eerst lokale, niet-kritieke testbestanden. Bewaar originelen en reservekopieën.
- Wissen maakt de huidige lijst en resultaten leeg; het verwijdert geen bronbestanden volgens de aangeleverde code.

## 4. Links extraheren

Ook URL's in tekst staat standaard aangevinkt. Daarmee zoekt het programma naast hyperlinks ook geschreven URL's in leesbare tekst. Trackingparameters verwijderen staat standaard aan.

Klik Links extraheren. De resultaten verschijnen in de tabel. Bekende parameters zoals utm_source en gclid kunnen worden verwijderd, en identieke URL's worden samengevoegd. Wanneer een parameter nodig is, schakel de opschoning uit en extraheer opnieuw.

Alleen HTTP(S)-URL's zijn ondersteund. Scans zonder tekstlaag en tekst in afbeeldingen worden niet via OCR herkend. Beveiligde, beschadigde of afwijkend opgebouwde documenten kunnen ontbrekende resultaten of foutmeldingen veroorzaken.

## 5. Privacycontrole begrijpen

De tabel toont URL, privacycontrole, reden/opschoning en werkingscontrole. Parameters, fragmenten, gebruikersinformatie, mogelijke interne adressen en IP-adressen kunnen een privacywaarschuwing opleveren. Verdachte links zijn in eerste instantie niet geselecteerd.

Controleer alle URL's één voor één. Geen privacyrisico gedetecteerd betekent niet dat vertrouwelijke informatie ontbreekt. Ook paden en domeinen kunnen gevoelig zijn.

Alles selecteren kan eerder uitgesloten links opnieuw aanvinken. Verdachte links uitsluiten verwijdert de selectie bij gedetecteerde risico's; handmatige beoordeling blijft nodig.

## 6. Exporteren

Vink de gewenste links aan. Kies PDF en/of Word en controleer de uitvoermap; standaard wordt de eerste bronmap gebruikt. Klik Andere map om een veilige lokale map te selecteren.

Klik Exporteren en bevestig pas nadat u de URL's op vertrouwelijkheid hebt gecontroleerd. De uitvoer krijgt een naam die begint met Weblinks_, met datum/tijd en een unieke toevoeging. De overzichten bevatten aanklikbare URL's; hun werking, juistheid en actualiteit zijn niet gecontroleerd.

Na export:
- Annuleren: blijf in LinkExtractor.
- Nee: sluit LinkExtractor af.
- Ja: probeer het afzonderlijke LinkChecker.exe te starten. Dit behoort niet tot deze publicatie; kies Annuleren of Nee.

Klik in de export alleen op vertrouwde links; dit kan de browser en het netwerk activeren.

## 7. Voorbeeld en probleemoplossing

Test met een eigen DOCX met bijvoorbeeld https://example.org en dezelfde link tweemaal. Controleer dat dubbele identieke URL's worden samengevoegd. Zet desgewenst ook een link met een fictieve queryparameter in het testdocument en kijk of die gemarkeerd wordt. Controleer het gemaakte PDF- of Word-bestand zonder URL's te openen.

Geen resultaten? Controleer of het PDF- of DOCX-bestand leesbare tekst of hyperlinks bevat en of Ook URL's in tekst is ingeschakeld. Kan export niet worden opgeslagen? Controleer de uitvoermap, vrije ruimte en toegangsrechten.

Bij een antiviruswaarschuwing: stop en vraag zo nodig advies aan uw beveiligingsleverancier of beheerder. Schakel beveiliging niet uit.

## 8. Hulp en licenties

Handleiding opent de ingebouwde, gezamenlijke LinkTools-handleiding; die verwijst ook naar LinkChecker. Over toont versie en ingebedde licentievermeldingen.

Gratis persoonlijk en professioneel gebruik onder de freewarevoorwaarden. Officiële documentatie en meldingskanalen staan op GitHub; plaats geen vertrouwelijke bestanden of URL's in publieke meldingen. Zie THIRD-PARTY-NOTICES.md voor de externe licenties. Het programma vervangt geen eigen juridisch onderzoek of professionele beoordeling.
