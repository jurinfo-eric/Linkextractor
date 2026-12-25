from pathlib import Path
from reportlab.pdfgen import canvas
from reportlab.lib.pagesizes import A4
from reportlab.lib.colors import HexColor, white
from reportlab.platypus import Paragraph
from reportlab.lib.styles import ParagraphStyle
from xml.sax.saxutils import escape

P=Path(__file__).resolve().parent/'LinkTools_Handleiding.pdf'
W,H=A4; M=45; CW=W-2*M
NAVY='#19314E'; TEAL='#13786F'; BLUE='#24578A'; DARK='#263D50'; MUTED='#52677D'; PALE='#EDF5FA'; MINT='#EAF5F2'; BORDER='#D8E4EB'; AMBER='#8B5513'; CREAM='#FFF4DA'; RED='#9C3535'; LIGHTRED='#FBEDEE'
c=canvas.Canvas(str(P),pagesize=A4,pageCompression=1); c.setTitle('LinkTools 2.4 - Handleiding'); c.setAuthor('LinkTools'); c.setCreator('LinkTools - handleiding'); c.setSubject('Offline extractie en afzonderlijke online linkcontrole')
PAGE=0

def box(x,top,w,h,fill,stroke=None,r=8):
 c.setFillColor(HexColor(fill)); c.setStrokeColor(HexColor(stroke or fill)); c.roundRect(x,H-top-h,w,h,r,fill=1,stroke=int(bool(stroke)))
def rect(x,top,w,h,fill):
 c.setFillColor(HexColor(fill)); c.rect(x,H-top-h,w,h,fill=1,stroke=0)
def label(x,top,s,size=10,color=DARK,bold=False):
 c.setFillColor(HexColor(color)); c.setFont('Helvetica-Bold' if bold else 'Helvetica',size); c.drawString(x,H-top-size,s)
def para(x,top,w,s,size=11,leading=15,color=DARK,bold=False):
 st=ParagraphStyle('x',fontName='Helvetica-Bold' if bold else 'Helvetica',fontSize=size,leading=leading,textColor=HexColor(color),spaceBefore=0,spaceAfter=0,splitLongWords=True)
 p=Paragraph(s,st); _,h=p.wrap(w,H); p.drawOn(c,x,H-top-h); return top+h

def page(section,title,sub,accent=TEAL):
 global PAGE; PAGE+=1
 rect(0,0,W,7,accent); label(M,26,'LINKTOOLS',10,NAVY,True); label(M+78,26,'/   HANDLEIDING 2.4',10,MUTED)
 label(M,62,section.upper(),10,accent,True)
 end=para(M,81,CW,title,29,33,NAVY,True)
 end=para(M,end+8,CW,sub,11,15,MUTED)
 rect(M,784,CW,0.7,BORDER); label(M,797,'LinkTools 2.4  |  Gebruikershandleiding',9,MUTED)
 c.setFont('Helvetica',9); c.setFillColor(HexColor(MUTED)); c.drawRightString(W-M,H-806,f'{PAGE} / 5')
 return end+23

def finish(y):
 assert y<773, (PAGE,y)
 c.showPage()
def callout(top,title,body,fill=MINT,color=TEAL):
 # measure body before drawing
 st=ParagraphStyle('tmp',fontName='Helvetica',fontSize=10.6,leading=14.5,textColor=HexColor(DARK))
 p=Paragraph(body,st); _,h=p.wrap(CW-30,H)
 ht=14+14+5+h+13; box(M,top,CW,ht,fill); rect(M,top+7,3,ht-14,color)
 label(M+15,top+11,title,11,color,True); p.drawOn(c,M+15,H-(top+33)-h); return top+ht+16

def step(top,n,title,body,accent=TEAL):
 c.setFillColor(HexColor(accent)); c.circle(M+13,H-top-13,13,fill=1,stroke=0)
 c.setFillColor(white); c.setFont('Helvetica-Bold',11); c.drawCentredString(M+13,H-top-17,str(n))
 x=M+39; label(x,top+1,title,13,NAVY,True); end=para(x,top+23,CW-39,body,11,15)
 return end+16

def subsection(top,title,body):
 label(M,top,title,13,NAVY,True); return para(M,top+22,CW,body,11,15)+15

y=page('Snel aan de slag','Van vertrouwelijk document<br/>naar gecontroleerde links','Twee afzonderlijke Windows-programma’s. De oorspronkelijke documenten blijven lokaal.')
# workflow panels, aligned
panels=[('1','LinkExtractor','OFFLINE','PDF en Word lezen, URL’s opschonen en op privacy controleren.',MINT,TEAL),('2','Linkoverzicht','LOKAAL BESTAND','Nieuwe PDF of DOCX met alleen geselecteerde URL’s. Werking nog niet getest.',PALE,BLUE),('3','LinkChecker','ONLINE NA TOESTEMMING','Alleen geselecteerde URL’s opvragen en een resultaatrapport maken.',PALE,BLUE)]
for i,(n,title,status,body,fill,accent) in enumerate(panels):
 box(M,y,CW,102,fill); label(M+16,y+11,n,26,accent,True); label(M+54,y+10,title,17,NAVY,True); label(M+54,y+34,status,9,accent,True); para(M+54,y+51,CW-70,body,11,15); y+=102
 if i<2:
  c.setStrokeColor(HexColor(MUTED)); c.setLineWidth(1.3); x=M+26; c.line(x,H-y,x,H-y-15); c.line(x,H-y-15,x-4,H-y-10); c.line(x,H-y-15,x+4,H-y-10); y+=21

y+=19; y=subsection(y,'Eenmalig klaarzetten','Plaats <b>LinkExtractor.exe</b> en <b>LinkChecker.exe</b> in dezelfde lokale map wanneer u de automatische overgang wilt gebruiken. Ze kunnen ook onafhankelijk worden gestart. De brondocumenten mogen in andere mappen staan.')
y=callout(y,'Wat gaat er online?','Niet het oorspronkelijke document en ook niet het linkoverzicht. LinkChecker vraagt alleen geselecteerde URL’s op. Websites kunnen het IP-adres en de opgevraagde URL registreren. Controleer de URL’s daarom altijd vooraf.')
finish(y)

y=page('Programma 1  /  offline','Links extraheren','Maak een nieuw overzicht zonder de oorspronkelijke documentinhoud te delen.')
y=step(y,1,'Selecteer uw bronbestanden','Klik op <b>Bestanden kiezen</b> of <b>Map kiezen</b>. U kunt PDF en DOCX combineren. Vink <b>Submappen</b> aan vóór u de map kiest als u die ook wilt doorzoeken.')
y=step(y,2,'Kies de extractieopties','Laat <b>Ook URL’s in tekst</b> aangevinkt om naast hyperlinks uitgeschreven adressen te zoeken. Voetnoten en eindnoten worden meegenomen voor zover leesbaar. Bekende trackingparameters worden standaard verwijderd. Identieke URL’s worden samengevoegd.')
y=step(y,3,'Bekijk en selecteer de links','Klik op <b>Links extraheren</b>. Controleer de privacyredenen en vink vertrouwelijke URL’s uit. Mogelijk risicovolle links zijn standaard uitgevinkt. U kunt alle links (de)selecteren of verdachte links uitsluiten.')
y=step(y,4,'Exporteer naar PDF of Word','Kies <b>PDF</b>, <b>Word</b> of beide. De uitvoermap is standaard de eerste bronmap of de geselecteerde hoofdmap. Via <b>Andere map</b> kiest u een andere locatie. Klik op <b>Exporteren</b> en bevestig de privacycontrole.')
y=step(y,5,'Kies de volgende stap','<b>Ja</b>: sluit LinkExtractor af en start LinkChecker met het nieuwe PDF-overzicht (of Word als alleen Word werd gekozen). <b>Nee</b>: sluit af en controleer later of met een ander programma. <b>Annuleren</b>: blijf in het offline programma.')
y=callout(y,'Werking niet gecontroleerd','Een export is nog geen controlerapport. LinkExtractor bezoekt geen websites en test geen bereikbaarheid. Controleer eerst ook de gegevens in de URL-paden zelf.',CREAM,AMBER)
finish(y)

y=page('Programma 2  /  online','Links controleren','Pas na uw toestemming worden de geselecteerde URL’s rechtstreeks opgevraagd.',BLUE)
y=step(y,1,'Open een linkoverzicht','Start LinkChecker via LinkExtractor of zelfstandig. Kies <b>Bestanden</b> of <b>Map</b>; submappen zijn optioneel. Gebruik bij voorkeur uitsluitend de geëxporteerde linkoverzichten. De bestanden worden lokaal gelezen.',BLUE)
y=step(y,2,'Controleer de selectie','Bekijk de URL’s en de privacyredenen. LinkChecker leest aanklikbare hyperlinks en verwijdert bekende trackingparameters. Gebruik LinkExtractor om ook gewone uitgeschreven URL’s te vinden.',BLUE)
y=step(y,3,'Start de online controle','Klik op <b>Online controleren</b> en bevestig de waarschuwing. Tijdens de controle verschijnen resultaat, code, uitleg en het uiteindelijke adres. Met <b>Controle stoppen</b> annuleert u de lopende aanvraag.',BLUE)
y=step(y,4,'Controleer een link handmatig','Klik op <b>URL</b> of <b>Eindadres</b> en bevestig. De link opent in de standaardbrowser, doorgaans in een nieuw tabblad. Het tabbladgedrag hangt af van uw browserinstellingen.',BLUE)
y=step(y,5,'Bewaar het resultaatrapport','Klik op <b>Rapport opslaan</b> en kies PDF of Word. Ook niet-gecontroleerde links worden vermeld. URL’s en eindadressen zijn in de rapporten aanklikbaar (Word kan Ctrl+klik vereisen).',BLUE)
y=callout(y,'Let op bij handmatig openen','De browser kan cookies, scripts, aanmeldingen en doorverwijzingen gebruiken. De netwerkbeperkingen van LinkChecker gelden daar niet. Klik alleen op vertrouwde links.',CREAM,AMBER)
finish(y)

y=page('Resultaten','Wat betekenen de meldingen?','Gebruik het resultaat, de HTTP-code en de Nederlandstalige uitleg samen.',BLUE)
rows=[('2xx','Bereikbaar','Succesvol HTTP-antwoord; inhoud is niet beoordeeld.',MINT,TEAL),('2xx na 3xx','Bereikbaar na doorverwijzing','Het eindadres antwoordt succesvol.',MINT,TEAL),('404 / 410','Niet gevonden','De server meldt dat de pagina ontbreekt of is verwijderd.',LIGHTRED,RED),('Overig / fout','Nakijken','Geen definitief oordeel mogelijk. Zie de uitleg hieronder.',CREAM,AMBER),('Privacy','Geblokkeerd','Adres voldoet niet aan de netwerkveiligheidsregels.',CREAM,AMBER),('Geen / gestopt','Niet gecontroleerd','Geen afgeronde online controle.',PALE,MUTED)]
for code,status,desc,fill,accent in rows:
 box(M,y,CW,52,fill,r=5); label(M+12,y+7,code,9,accent,True); label(M+116,y+6,status,11,accent,True); para(M+116,y+22,CW-130,desc,10,12); y+=58

y+=6; label(M,y,'Veelvoorkomende codes en fouten',13,NAVY,True); y+=23
pairs=[('301 / 302 / 303 / 307 / 308','De pagina is doorverwezen; maximaal vijf omleidingen.'),('401 / 403','Aanmelding vereist of toegang geweigerd.'),('405 / 429','Methode geweigerd of te veel aanvragen.'),('500 / 502','Interne serverfout of gatewayfout.'),('503 / 504','Tijdelijk niet beschikbaar of gateway-time-out.'),('DNS / TLS / Timeout','Domein niet gevonden, TLS niet gevalideerd of geen tijdig antwoord.')]
for i,(k,v) in enumerate(pairs):
 if i%2==0: rect(M,y,CW,29,PALE)
 label(M+8,y+5,k,8.8,NAVY,True); para(M+155,y+4,CW-163,v,9.3,11.3); y+=29
finish(y+4)

y=page('Vertrouwelijk werken','Privacy, veiligheid en hulp','De twee programma’s zijn bewust gescheiden; de gebruiker bepaalt wanneer er online wordt gecontroleerd.')
y=subsection(y,'1. Controleer URL’s zelf','De lokale privacycontrole zoekt herkenbare kenmerken, zoals queryparameters, fragmenten, gebruikersgegevens en interne adressen. <b>Geen privacyrisico gedetecteerd</b> betekent niet dat de URL gegarandeerd vrij is van vertrouwelijke gegevens of dat hij werkt. Controleer ook tokens en gegevens in URL-paden.')
y=subsection(y,'2. Bewaar de bron lokaal','Gebruik een lokale map die niet automatisch met clouddiensten wordt gesynchroniseerd. De programma’s uploaden geen documenten. Bij de automatische overgang wacht LinkChecker tot LinkExtractor is afgesloten, en wordt alleen het nieuwe overzicht doorgegeven.')
y=subsection(y,'3. Beperkte automatische netwerkcontrole','LinkChecker beperkt automatische aanvragen tot publieke IPv4-adressen, gebruikt geen automatische aanmelding of cookies en valideert TLS-certificaten. Een controle duurt maximaal 15 seconden per link, inclusief doorverwijzingen. Er is geen AI of verplichte systeemwijziging. De beheerder kan optioneel een firewallregel instellen voor LinkExtractor.')
y=subsection(y,'4. Als een link ontbreekt of niet werkt','Gescande PDF’s en afbeeldingen worden niet met OCR verwerkt. Over meerdere regels afgebroken URL’s of complexe acties kunnen worden gemist. In uitzonderlijke gevallen zijn trackingparameters nodig; schakel de opschoning in LinkExtractor uit, extraheer opnieuw en controleer het originele adres handmatig. LinkChecker blijft trackingparameters verwijderen. Een fout kan tijdelijk zijn of door automatische toegangsbeperkingen ontstaan. Bereikbaarheid is geen bewijs van inhoudelijke juistheid.')
y=subsection(y,'5. Handleiding en licenties','Klik in beide programma’s op <b>Handleiding</b> om deze PDF offline te bekijken. Met <b>PDF opslaan</b> bewaart u een kopie. Onder <b>Over</b> staan de versie en licentievermeldingen. U hoeft geen apart handleidingbestand bij de EXE’s te bewaren.')
y=callout(y,'Resultaten zijn een momentopname','Controleer belangrijke links zo nodig nog eens handmatig in een vertrouwde browser.',PALE,BLUE)
finish(y)
c.save(); print(P)
