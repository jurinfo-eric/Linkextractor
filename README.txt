LINKTOOLS 2.4 — HANDLEIDING

1. STARTEN
Plaats LinkExtractor.exe en LinkChecker.exe in dezelfde lokale map als u onmiddellijk na extractie online wilt controleren. Beide programma’s kunnen ook afzonderlijk worden gestart. De oorspronkelijke documenten mogen elders staan.

2. LINKEXTRACTOR — OFFLINE
• Kies Bestanden kiezen of Map kiezen. PDF en DOCX worden ondersteund. Schakel Submappen in indien gewenst.
• Laat Ook URL’s in tekst ingeschakeld om ook uitgeschreven adressen te zoeken. Voetnoten en eindnoten worden meegenomen voor zover leesbaar. Afbeeldingen en scans zonder tekstlaag worden niet met OCR verwerkt.
• Trackingparameters verwijderen is standaard ingeschakeld. Bekende trackingparameters worden verwijderd en dubbele links samengevoegd. Schakel deze optie uit en extraheer opnieuw indien een parameter nodig blijkt. Controleer het oorspronkelijke adres dan handmatig; LinkChecker verwijdert bekende trackingparameters nog steeds.
• Klik op Links extraheren. Bekijk alle URL’s en de privacyredenen. Geen privacyrisico gedetecteerd betekent niet dat een URL gegarandeerd vrij is van vertrouwelijke gegevens. Verdachte links zijn standaard niet geselecteerd.
• Selecteer de gewenste links, PDF en/of Word en de uitvoermap. Standaard wordt de bronmap gebruikt. Klik op Exporteren en bevestig de privacycontrole.
• Het overzicht bevat geselecteerde URL’s; hun werking is NIET gecontroleerd.
• Kies Ja om LinkExtractor af te sluiten en LinkChecker te starten met het nieuwe overzicht (PDF indien gekozen, anders Word). Kies Nee om af te sluiten en later of met een ander programma te controleren. Annuleren houdt LinkExtractor open.

3. LINKCHECKER — ONLINE
• Start via LinkExtractor of zelfstandig. Kies Bestanden of Map om een of meerdere overzichten lokaal te lezen. Submappen zijn optioneel. Gebruik bij voorkeur uitsluitend de geëxporteerde overzichten.
• LinkChecker leest aanklikbare hyperlinks; gebruik LinkExtractor voor gewone uitgeschreven URL’s.
• Bekijk de privacyredenen en vink alleen de URL’s aan die u online wilt controleren. Klik op Online controleren en bevestig de toestemming.
• Alleen de geselecteerde URL’s worden opgevraagd; documenten worden niet geüpload. Websites kunnen uw IP-adres en de opgevraagde URL registreren.
• Controle stoppen annuleert de lopende controle. Rapport opslaan maakt een PDF of Word met resultaten, inclusief niet gecontroleerde links.

4. RESULTATEN BEGRIJPEN
Bereikbaar (2xx): succesvol HTTP-antwoord; inhoudelijke juistheid is niet gecontroleerd.
Bereikbaar na doorverwijzing: het eindadres antwoordt succesvol.
Niet gevonden (404/410): de server meldt dat de pagina niet gevonden of verwijderd is.
Nakijken: geen definitief oordeel mogelijk, bijvoorbeeld bij onderstaande meldingen.
Geblokkeerd: het adres voldoet niet aan de netwerkveiligheidsregels.
Niet gecontroleerd: geen afgeronde controle.
301/302/303/307/308: doorverwijzing; maximaal vijf worden gevolgd.
401: aanmelding vereist. 403: toegang geweigerd; de browser kan soms wel toegang krijgen.
405: aanvraagmethode geweigerd. 429: te veel aanvragen.
500: interne serverfout. 502: gatewayfout. 503: tijdelijk niet beschikbaar. 504: gateway-time-out.
DNS: domeinnaam kon niet worden opgezocht. TLS: beveiligde verbinding niet gevalideerd. Timeout: geen tijdig antwoord.
De resultaten zijn een momentopname. Een fout betekent niet altijd dat een link definitief onbruikbaar is.

5. HANDMATIG CONTROLEREN
Klik op URL of Eindadres in LinkChecker en bevestig. De standaardbrowser opent de link, doorgaans in een nieuw tabblad; dit wordt door de browser bepaald. In PDF en Word zijn beide adressen ook aanklikbaar (Word kan Ctrl+klik vereisen). De browser kan cookies, scripts en aanmeldingen gebruiken; de netwerkbeperkingen van LinkChecker gelden daar niet. Klik alleen op vertrouwde links.

6. PRIVACY EN VEILIGHEID
LinkExtractor verwerkt documenten lokaal, zonder AI of netwerkcommunicatie door de applicatie. LinkChecker wacht bij de automatische overgang tot LinkExtractor is afgesloten. Alleen het nieuwe overzicht wordt doorgegeven. Geen documenten worden geüpload. Controleer altijd de URL’s zelf op vertrouwelijke gegevens, ook wanneer geen privacyrisico werd gedetecteerd. Gebruik lokale, niet gesynchroniseerde mappen voor vertrouwelijke documenten.
LinkChecker beperkt automatische aanvragen tot publieke IPv4-adressen, gebruikt geen automatische aanmelding en valideert TLS-certificaten. Er is geen AI, automatische update of verplichte systeemwijziging. Een optionele firewallregel kan door uw beheerder worden ingesteld voor LinkExtractor.

7. HULP EN LICENTIES
Handleiding opent de ingebouwde PDF lokaal, met hoofdstukkeuze, navigatie, zoom, PDF opslaan en Tekst kopiëren. Over bevat de versie en licentievermeldingen. U hoeft geen apart handleidingbestand te bewaren.
