using System.Drawing;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using PdfSharp.Drawing;
using DocumentFormat.OpenXml.Packaging;
using W = DocumentFormat.OpenXml.Wordprocessing;

namespace LinkExtractor;
static class Program
{
    [STAThread] static void Main() { ApplicationConfiguration.Initialize(); Application.Run(new MainForm()); }
}
static class Extractor
{
    static readonly Regex Url = new(@"(?:https?://|www\.)[^\s<>""\u201c\u201d]+", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(2));
    public static bool Valid(string s) => Uri.TryCreate(s, UriKind.Absolute, out var u) && (u.Scheme == "http" || u.Scheme == "https") && !string.IsNullOrEmpty(u.Host);
    static IEnumerable<string> TextLinks(string text) { foreach (Match m in Url.Matches(text)) { var s=m.Value.TrimEnd('.', ',', ';', ':', '!', '?'); while(s.EndsWith(')') && s.Count(c=>c==')')>s.Count(c=>c=='(')) s=s[..^1]; if(s.StartsWith("www.",StringComparison.OrdinalIgnoreCase)) s="https://"+s; if(Valid(s)) yield return s; } }
    static readonly HashSet<string> Tracking = new(StringComparer.OrdinalIgnoreCase) { "utm_source", "utm_medium", "utm_campaign", "utm_term", "utm_content", "utm_id", "utm_source_platform", "utm_creative_format", "utm_marketing_tactic", "fbclid", "gclid", "dclid", "msclkid" };
    public static string Clean(string s) {
        int hash=s.IndexOf('#'); int q=s.IndexOf('?');
        if(q<0 || (hash>=0 && q>hash)) return s;
        int end=hash<0?s.Length:hash;
        var parts=s[(q+1)..end].Split('&');
        var keep=parts.Where(part=>!Tracking.Contains(Uri.UnescapeDataString(part.Split('=')[0]))).ToArray();
        if(keep.Length==parts.Length) return s;
        return s[..q]+(keep.Length==0?"":"?"+string.Join("&",keep))+s[end..];
    }
    public static string Reasons(string s) {
        var u=new Uri(s); var reasons=new List<string>();
        if(u.Query.Length>0) reasons.Add("URL-parameters");
        if(u.Fragment.Length>0) reasons.Add("Fragment");
        if(u.UserInfo.Length>0) reasons.Add("Gebruikersgegevens");
        if(u.IsLoopback || !u.Host.Contains('.') || u.Host.EndsWith(".local",StringComparison.OrdinalIgnoreCase) || u.Host.EndsWith(".internal",StringComparison.OrdinalIgnoreCase)) reasons.Add("Mogelijk intern adres");
        if(System.Net.IPAddress.TryParse(u.Host.Trim('[',']'),out _)) reasons.Add("IP-adres");
        return string.Join("; ",reasons);
    }
    public static bool Risk(string s) => Reasons(s).Length>0;
    public static void Read(string file, HashSet<string> links, List<string> errors, bool text)
    {
        void Add(string? s) { if(s!=null && Valid(s)) links.Add(s); }
        void Attempt(Action a,string stage) { try { a(); } catch(Exception e) { errors.Add($"{Path.GetFileName(file)} — {stage}: {e.Message}"); } }
        if(Path.GetExtension(file).Equals(".pdf",StringComparison.OrdinalIgnoreCase)) {
            Attempt(()=> { using var pdf=PdfReader.Open(file,PdfDocumentOpenMode.Import); foreach(var page in pdf.Pages) { var annotations=page.Elements.GetArray("/Annots"); if(annotations==null) continue; for(int i=0;i<annotations.Elements.Count;i++) { var d=annotations.Elements.GetDictionary(i); var a=d?.Elements.GetDictionary("/A"); if(a?.Elements.GetName("/S")=="/URI") Add(a.Elements.GetString("/URI")); } } },"PDF-hyperlinks");
            if(text) Attempt(()=> { using var pdf=UglyToad.PdfPig.PdfDocument.Open(file); foreach(var page in pdf.GetPages()) foreach(var s in TextLinks(UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor.ContentOrderTextExtractor.GetText(page))) Add(s); },"PDF-tekst");
        } else Attempt(()=> { using var zip=ZipFile.OpenRead(file); foreach(var entry in zip.Entries) { if(!entry.FullName.StartsWith("word/",StringComparison.Ordinal) || entry.Length>64*1024*1024) continue; if(entry.FullName.EndsWith(".rels",StringComparison.OrdinalIgnoreCase)) { using var stream=entry.Open(); var x=XDocument.Load(stream); foreach(var r in x.Descendants().Where(e=>e.Name.LocalName=="Relationship")) if(((string?)r.Attribute("Type"))?.EndsWith("/hyperlink")==true) Add((string?)r.Attribute("Target")); } else if(text && entry.FullName.EndsWith(".xml",StringComparison.OrdinalIgnoreCase)) { using var stream=entry.Open(); var x=XDocument.Load(stream); foreach(var p in x.Descendants().Where(e=>e.Name.LocalName=="p")) foreach(var s in TextLinks(string.Concat(p.Descendants().Where(e=>e.Name.LocalName=="t").Select(e=>e.Value)))) Add(s); foreach(var e in x.Descendants().Where(e=>e.Name.LocalName=="instrText" || e.Name.LocalName=="fldSimple")) foreach(var s in TextLinks(e.Name.LocalName=="fldSimple" ? e.Attributes().FirstOrDefault(a=>a.Name.LocalName=="instr")?.Value??"" : e.Value)) Add(s); } } },"Word");
    }
}
static class Exporter
{
    const string Warning = "STATUS: WERKING VAN DE LINKS NIET GECONTROLEERD";
    const string Explanation1 = "Links uitsluitend lokaal geëxtraheerd, zonder AI of internetverbinding.";
    const string Explanation2 = "Bereikbaarheid, geldigheid en juistheid zijn nog niet onderzocht.";
    const string Explanation3 = "Dit overzicht dient voor een afzonderlijke online controle van de links.";
    public static void Pdf(string path, string[] links) {
        using var doc=new PdfDocument(); doc.Info.Title="Overzicht weblinks";
        var navy=XColor.FromArgb(25,49,78); var blue=new XSolidBrush(XColor.FromArgb(20,83,145)); var dark=new XSolidBrush(navy); var font=new XFont("Arial",10); var heading=new XFont("Arial",22,XFontStyleEx.Bold); var small=new XFont("Arial",9); XGraphics? g=null; PdfPage? page=null; double y=0; int pn=0;
        void NewPage(){g?.Dispose(); page=doc.AddPage(); page.Size=PdfSharp.PageSize.A4; g=XGraphics.FromPdfPage(page); pn++; g.DrawRectangle(dark,0,0,page.Width.Point,12); g.DrawString("Overzicht weblinks",heading,dark,42,55); g.DrawString($"{DateTime.Now:dd/MM/yyyy}  |  {links.Length} unieke links  |  Niet online gecontroleerd",small,dark,42,77); g.DrawString(Warning,new XFont("Arial",10,XFontStyleEx.Bold),dark,42,99); g.DrawString(Explanation1,small,dark,42,114); g.DrawString(Explanation2,small,dark,42,127); g.DrawString(Explanation3,small,dark,42,140); g.DrawLine(new XPen(navy,0.7),42,151,page.Width.Point-42,151); g.DrawString($"Pagina {pn}",small,dark,42,page.Height.Point-28); y=173; }
        NewPage(); for(int i=0;i<links.Length;i++){var url=links[i]; var display=$"{i+1:D3}   {url}"; int offset=0; while(offset<display.Length){if(y>page!.Height.Point-65) NewPage(); int n=1; while(offset+n<display.Length && g!.MeasureString(display.Substring(offset,n+1),font).Width<page!.Width.Point-90) n++; var line=display.Substring(offset,n); g!.DrawString(line,font,blue,42,y); double width=g.MeasureString(line,font).Width; var rect=new PdfRectangle(g.Transformer.WorldToDefaultPage(new XRect(42,y-11,width,15))); page!.AddWebLink(rect,url); y+=15; offset+=n;} y+=9; } g?.Dispose(); doc.Save(path);
    }
    public static void Word(string path,string[] links){ using var doc=WordprocessingDocument.Create(path,DocumentFormat.OpenXml.WordprocessingDocumentType.Document); var main=doc.AddMainDocumentPart(); var body=new W.Body(); main.Document=new W.Document(body);
        W.Paragraph Para(string s,string size,string color,bool bold=false){var props=new W.RunProperties(new W.Color{Val=color},new W.FontSize{Val=size}); if(bold) props.Append(new W.Bold()); return new W.Paragraph(new W.Run(props,new W.Text(s)));}
        body.Append(Para("Overzicht weblinks","44","19314E",true),Para($"{DateTime.Now:dd/MM/yyyy} | {links.Length} unieke links | Niet online gecontroleerd","20","52677D"),Para(Warning,"22","19314E",true),Para(Explanation1,"20","52677D"),Para(Explanation2,"20","52677D"),Para(Explanation3,"20","52677D"));
        for(int i=0;i<links.Length;i++){var rel=main.AddHyperlinkRelationship(new Uri(links[i]),true); var p=new W.Paragraph(new W.ParagraphProperties(new W.SpacingBetweenLines{After="120"}),new W.Run(new W.Text($"{i+1:D3}   "){Space=DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve}),new W.Hyperlink(new W.Run(new W.RunProperties(new W.Color{Val="145391"},new W.Underline{Val=W.UnderlineValues.Single}),new W.Text(links[i]))){Id=rel.Id}); body.Append(p); }
        var footer=main.AddNewPart<FooterPart>(); footer.Footer=new W.Footer(new W.Paragraph(new W.Run(new W.Text("Werking niet gecontroleerd | Pagina "){Space=DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve}),new W.SimpleField{Instruction="PAGE"})); footer.Footer.Save(); body.Append(new W.SectionProperties(new W.FooterReference{Type=W.HeaderFooterValues.Default,Id=main.GetIdOfPart(footer)},new W.PageSize{Width=11906,Height=16838},new W.PageMargin{Top=1000,Bottom=1000,Left=1000,Right=1000})); main.Document.Save(); }
}
sealed class MainForm : Form
{
    readonly List<string> files=new(); readonly ListBox sources=new(){Dock=DockStyle.Fill}; readonly DataGridView grid=new(){Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells};
    readonly CheckBox clean=new(){Text="Trackingparameters verwijderen",AutoSize=true,Checked=true};
    readonly CheckBox recursive=new(){Text="Submappen",AutoSize=true,Checked=true}, text=new(){Text="Ook URL's in tekst",AutoSize=true,Checked=true}, pdf=new(){Text="PDF",Checked=true,AutoSize=true}, word=new(){Text="Word",Checked=true,AutoSize=true};
    readonly TextBox output=new(){Width=420,ReadOnly=true}; readonly Label status=new(){AutoSize=true}; readonly ProgressBar progress=new(){Width=180}; readonly Button scan=new(){Text="Links extraheren",AutoSize=true}, save=new(){Text="Exporteren",AutoSize=true,Enabled=false}; readonly FlowLayoutPanel controls=new(){Dock=DockStyle.Fill,AutoSize=true};
    public MainForm(){Text="PDF & Word Link Extractor — offline"; Size=new Size(1100,780); MinimumSize=new Size(760,600); Font=new Font("Segoe UI",10); BackColor=Color.White; var root=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=1,RowCount=8}; Controls.Add(root); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Percent,25)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Percent,75)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var headingPanel=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12,7,12,8),BackColor=UiTheme.Navy}; headingPanel.Controls.Add(new Label{Text="LinkExtractor  •  OFFLINE",Font=new Font("Segoe UI",22,FontStyle.Bold),ForeColor=Color.White,AutoSize=true}); headingPanel.Controls.Add(new Label{Text="Vertrouwelijke PDF- en Word-documenten blijven lokaal.",Font=new Font("Segoe UI",10),ForeColor=Color.FromArgb(210,236,231),AutoSize=true}); root.Controls.Add(headingPanel);
        FlowLayoutPanel Bar(params Control[] items){var p=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,WrapContents=true}; p.Controls.AddRange(items); return p;}
        Button Btn(string label,Action action){var b=new Button{Text=label,AutoSize=true}; b.Click+=(_,_)=>action(); return b;}
        root.Controls.Add(Bar(Btn("Bestanden kiezen",()=>{using var d=new OpenFileDialog{Multiselect=true,Filter="Documenten|*.pdf;*.docx"}; if(d.ShowDialog()==DialogResult.OK) AddFiles(d.FileNames,Path.GetDirectoryName(d.FileNames[0])!);}),Btn("Map kiezen",()=>{using var d=new FolderBrowserDialog(); if(d.ShowDialog()==DialogResult.OK){try{AddFiles(Directory.EnumerateFiles(d.SelectedPath,"*",new EnumerationOptions{RecurseSubdirectories=recursive.Checked,IgnoreInaccessible=true,AttributesToSkip=FileAttributes.ReparsePoint}).Where(IsDocument),d.SelectedPath);}catch(Exception e){LargeMessageBox.Show(e.Message);}}}),Btn("Wissen",()=>{files.Clear();sources.Items.Clear();grid.Rows.Clear();output.Clear();save.Enabled=false;}),recursive,text,clean,Btn("Handleiding",()=>ManualWindow.Show(this)),Btn("Over",ShowAbout))); root.Controls.Add(sources);
        root.Controls.Add(Bar(scan,progress,status)); grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText="Export",Width=65}); grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="URL (controleer vóór delen)",AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill,ReadOnly=true,DefaultCellStyle=new DataGridViewCellStyle{WrapMode=DataGridViewTriState.True}}); grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Privacycontrole",Width=190,ReadOnly=true,DefaultCellStyle=new DataGridViewCellStyle{WrapMode=DataGridViewTriState.True}}); grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Reden / opschoning",Width=160,ReadOnly=true,DefaultCellStyle=new DataGridViewCellStyle{WrapMode=DataGridViewTriState.True}}); grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Werkingscontrole",Width=135,ReadOnly=true}); root.Controls.Add(grid);
        root.Controls.Add(Bar(Btn("Alles selecteren",()=>SelectRows(true)),Btn("Alles deselecteren",()=>SelectRows(false)),Btn("Verdachte links uitsluiten",()=>{foreach(DataGridViewRow r in grid.Rows) if(Extractor.Risk((string)r.Cells[1].Value)) r.Cells[0].Value=false;})));
        root.Controls.Add(Bar(new Label{Text="Uitvoermap:",AutoSize=true},output,Btn("Andere map",()=>{using var d=new FolderBrowserDialog();if(d.ShowDialog()==DialogResult.OK)output.Text=d.SelectedPath;}),pdf,word,save)); root.Controls.Add(new Label{Text="Offline • Werking van links NIET gecontroleerd. Controleer alle URL’s vóór delen.",AutoSize=true,ForeColor=Color.DarkGreen}); clean.CheckedChanged+=(_,_)=>{grid.Rows.Clear();save.Enabled=false;status.Text="Optie gewijzigd: extraheer de links opnieuw.";}; scan.Click+=async (_,_)=>await Scan(); save.Click+=(_,_)=>Save(); UiTheme.Apply(this,UiTheme.Teal); UiTheme.StatusColors(grid,2); UiTheme.StatusColors(grid,4);
    }
    void ShowAbout(){
        using var dialog=new Form{Text="Over — PDF & Word Link Extractor",Size=new Size(850,650),MinimumSize=new Size(500,400),StartPosition=FormStartPosition.CenterParent,Font=new Font("Segoe UI",10)};
        var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(16),ColumnCount=1,RowCount=4};
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); layout.RowStyles.Add(new RowStyle(SizeType.Percent,100)); layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        dialog.Controls.Add(layout);
        layout.Controls.Add(new Label{Text="PDF & Word Link Extractor — 2.4.0",AutoSize=true,Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=Color.FromArgb(25,49,78)});
        layout.Controls.Add(new Label{Text="Lokale verwerking zonder AI of gegevensoverdracht.\nPDFsharp-GDI 6.2.0 (MIT) • PdfPig 0.1.11 (Apache-2.0)\nOpen XML SDK 3.3.0 (MIT) • .NET / Windows Forms (MIT en externe kennisgevingen)",AutoSize=true});
        using var stream=typeof(MainForm).Assembly.GetManifestResourceStream("LinkExtractor.ThirdPartyLicenses.txt");
        using var reader=stream==null?null:new StreamReader(stream);
        var notices=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Dock=DockStyle.Fill,Text=reader?.ReadToEnd()??"Licentiegegevens ontbreken. Neem contact op met de beheerder."};
        layout.Controls.Add(notices);
        var bar=new FlowLayoutPanel{AutoSize=true,Dock=DockStyle.Fill}; var copy=new Button{Text="Licenties kopiëren",AutoSize=true}; copy.Click+=(_,_)=>Clipboard.SetText(notices.Text); var close=new Button{Text="Sluiten",AutoSize=true,DialogResult=DialogResult.OK}; bar.Controls.AddRange(new Control[]{copy,close}); layout.Controls.Add(bar); dialog.AcceptButton=close; UiTheme.Apply(dialog,UiTheme.Teal); dialog.ShowDialog(this);
    }
    static bool IsDocument(string f)=>Path.GetExtension(f).Equals(".pdf",StringComparison.OrdinalIgnoreCase)||Path.GetExtension(f).Equals(".docx",StringComparison.OrdinalIgnoreCase);
    void AddFiles(IEnumerable<string> paths,string folder){foreach(var f in paths.Where(IsDocument))if(!files.Contains(f,StringComparer.OrdinalIgnoreCase)){files.Add(f);sources.Items.Add(f);} if(output.Text.Length==0)output.Text=folder;grid.Rows.Clear();save.Enabled=false;status.Text=$"{files.Count} bestanden";}
    void SelectRows(bool value){foreach(DataGridViewRow r in grid.Rows)r.Cells[0].Value=value;}
    async Task Scan(){if(files.Count==0){LargeMessageBox.Show("Selecteer eerst documenten.");return;} var snapshot=files.ToArray(); bool includeText=text.Checked; bool removeTracking=clean.Checked; var links=new HashSet<string>(StringComparer.Ordinal);var errors=new List<string>(); grid.Rows.Clear(); save.Enabled=false; var root=Controls[0];root.Enabled=false; progress.Maximum=snapshot.Length;progress.Value=0; var reporter=new Progress<int>(n=>{progress.Value=n;status.Text=$"{n}/{snapshot.Length}";}); try{await Task.Run(()=>{for(int i=0;i<snapshot.Length;i++){Extractor.Read(snapshot[i],links,errors,includeText);((IProgress<int>)reporter).Report(i+1);}});var normalized=new Dictionary<string,bool>(StringComparer.Ordinal); foreach(var original in links){var cleaned=removeTracking?Extractor.Clean(original):original; if(!Extractor.Valid(cleaned)) cleaned=original; normalized[cleaned]=normalized.GetValueOrDefault(cleaned)||cleaned!=original;} foreach(var entry in normalized.OrderBy(x=>x.Key,StringComparer.Ordinal)){var reason=Extractor.Reasons(entry.Key); bool risk=reason.Length>0; if(entry.Value) reason+=(reason.Length>0?"; ":"")+"Tracking verwijderd"; grid.Rows.Add(!risk,entry.Key,risk?"Handmatige controle aanbevolen":"Geen privacyrisico gedetecteerd",reason.Length==0?"Geen kenmerken gevonden":reason,"Niet gecontroleerd");} status.Text=$"{normalized.Count} unieke links; {errors.Count} fouten";save.Enabled=normalized.Count>0;if(errors.Count>0)LargeMessageBox.Show(string.Join(Environment.NewLine,errors.Take(30)),"Lokale verwerkingsmeldingen");}catch(Exception e){LargeMessageBox.Show(e.Message);}finally{root.Enabled=true;}}
    void Save(){grid.EndEdit();var links=grid.Rows.Cast<DataGridViewRow>().Where(r=>r.Cells[0].Value is true).Select(r=>(string)r.Cells[1].Value).ToArray();if(links.Length==0||(!pdf.Checked&&!word.Checked)){LargeMessageBox.Show("Selecteer links en minstens één uitvoerformaat.");return;} if(LargeMessageBox.Show("De werking van de links is NIET gecontroleerd. De geselecteerde URL's kunnen vertrouwelijke gegevens bevatten. Heb je ze op privacy gecontroleerd?","Privacycontrole",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;try{Directory.CreateDirectory(output.Text);var stem=Path.Combine(output.Text,"Weblinks_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+"_"+Guid.NewGuid().ToString("N")[..6]);if(pdf.Checked)Exporter.Pdf(stem+".pdf",links);if(word.Checked)Exporter.Word(stem+".docx",links);var choice=LargeMessageBox.Show("Overzicht opgeslagen. Werking NIET gecontroleerd.\nJa: sluit dit programma en start LinkChecker.\nNee: sluit af en controleer later of met een ander programma.\nAnnuleren: blijf hier.","Volgende stap",MessageBoxButtons.YesNoCancel); if(choice==DialogResult.Yes){var exe=Path.Combine(AppContext.BaseDirectory,"LinkChecker.exe"); if(!File.Exists(exe)){LargeMessageBox.Show("LinkChecker.exe ontbreekt. Start het later handmatig.");return;} var psi=new System.Diagnostics.ProcessStartInfo(exe){UseShellExecute=false}; psi.ArgumentList.Add("--wait");psi.ArgumentList.Add(Environment.ProcessId.ToString());psi.ArgumentList.Add(pdf.Checked?stem+".pdf":stem+".docx"); System.Diagnostics.Process.Start(psi); Close();} else if(choice==DialogResult.No) Close();}catch(Exception e){LargeMessageBox.Show(e.Message,"Exportfout");}}
}
