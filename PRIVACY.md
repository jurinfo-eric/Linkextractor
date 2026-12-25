# Privacy / Gegevensverwerking

## Nederlands

De aangeleverde LinkExtractor-broncode leest PDF- en DOCX-documenten lokaal. Er zijn geen directe HTTP-aanvragen in de onderzochte eigen code. De toepassing is niet ontworpen om documenten te uploaden; er is geen AI-functie in deze code. De gebruiker kiest bronbestanden en de uitvoermap; die is standaard de eerst gekozen bronmap. De export bevat de geselecteerde URL's als aanklikbare hyperlinks.

De privacy-indicatoren herkennen bepaalde kenmerken (queryparameters, fragmenten, gebruikersinformatie, mogelijke interne adressen en IP-adressen). Ook URL's zonder melding kunnen vertrouwelijke gegevens bevatten, bijvoorbeeld in het pad of domein. Controleer alle URL's handmatig.

Openen van hyperlinks in de uitvoer, opslag in gesynchroniseerde of gedeelde mappen, systeemdiensten, en optioneel starten van LinkChecker (apart programma, niet meegeleverd) kunnen netwerkverkeer veroorzaken. Gebruik lokale, niet-gesynchroniseerde mappen voor vertrouwelijke gegevens. Behoud originele documenten. Geen gebruik op beheerde netwerken zonder voorafgaande controle en toestemming van de netwerkbeheerder, ook voor persoonlijk gebruik. De binaire netwerkactiviteit is niet onafhankelijk getest.

## English

The supplied source reads PDF and DOCX locally. The inspected application code contains no direct HTTP requests and is not designed to upload documents; it contains no AI feature. Users choose source files and the output folder (initially the first selected source folder). Exports contain selected URLs as clickable hyperlinks.

Privacy indicators detect certain characteristics (query parameters, fragments, user information, possible internal addresses and IP addresses). Unflagged URLs may still contain sensitive information, for instance in the path or host. Review all links manually.

Opening exported hyperlinks, using synchronized or shared folders, system services, and optionally launching LinkChecker (separate program, not included) may cause network communication. Use local, non-synchronized folders for confidential data. Preserve originals. Managed network use requires prior administrator assessment and authorization, even for personal use. Binary network behaviour has not been independently tested.
