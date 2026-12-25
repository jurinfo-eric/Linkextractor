using System.Drawing;
using System.Windows.Forms;

namespace LinkExtractor;

// The PDF and its page previews are compiled into each EXE. No external viewer,
// temporary file, browsing component or network connection is needed to read it.
internal static class ManualWindow
{
    const string ResourcePrefix = "LinkTools.Manual.";
    static Stream OpenResource(string name) => typeof(ManualWindow).Assembly.GetManifestResourceStream(ResourcePrefix + name)
        ?? throw new InvalidOperationException("Onderdeel van de ingebouwde handleiding ontbreekt: " + name);

    public static void Show(Form owner)
    {
        using var form = new Form { Text = "Handleiding - LinkTools 2.4", StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 11), ShowInTaskbar = false, MinimizeBox = false, AutoScaleMode = AutoScaleMode.Dpi };
        var area = Screen.FromControl(owner).WorkingArea;
        form.Size = new Size(Math.Max(300,Math.Min(1020,area.Width-40)),Math.Max(300,Math.Min(850,area.Height-40)));
        form.MinimumSize = new Size(Math.Min(610,form.Width),Math.Min(400,form.Height));
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var title = new Label { Text="LinkTools | PDF-handleiding", AutoSize=true, Font=new Font("Segoe UI",17,FontStyle.Bold), Margin=new Padding(8,4,8,7) };
        layout.Controls.Add(title,0,0);
        var nav = new FlowLayoutPanel { Dock=DockStyle.Fill, AutoSize=true, WrapContents=true };
        var chapters = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList, Width=260, AccessibleName="Hoofdstuk" };
        chapters.Items.AddRange(new object[]{"1. Snel aan de slag","2. LinkExtractor - offline","3. LinkChecker - online","4. Resultaten en foutcodes","5. Privacy, veiligheid en hulp"});
        var zoom = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList, Width=108, AccessibleName="Zoom" };
        zoom.Items.AddRange(new object[]{"Passend","125%","150%","200%"}); zoom.SelectedIndex=0;
        var previous = new Button {Text="Vorige", AutoSize=true}; var next = new Button {Text="Volgende", AutoSize=true};
        var count = new Label {AutoSize=true, Margin=new Padding(7,9,7,3)};
        nav.Controls.AddRange(new Control[]{previous,next,chapters,zoom,count}); layout.Controls.Add(nav,0,1);
        var viewport = new Panel { Dock=DockStyle.Fill, AutoScroll=true, BackColor=Color.FromArgb(218,228,235), BorderStyle=BorderStyle.FixedSingle };
        var picture = new PictureBox { SizeMode=PictureBoxSizeMode.Zoom, Location=new Point(12,12), BackColor=Color.White, TabStop=false, AccessibleName="PDF-pagina" };
        viewport.Controls.Add(picture); layout.Controls.Add(viewport,0,2);
        void FitPage()
        {
            var img=picture.Image; if(img==null) return;
            viewport.AutoScrollPosition=Point.Empty;
            int available=Math.Max(120,viewport.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-30);
            double factor=zoom.SelectedIndex switch {1=>1.25,2=>1.5,3=>2.0,_=>1.0};
            int width=(int)(available*factor);
            picture.Size=new Size(width,Math.Max(1,(int)Math.Round((double)img.Height*width/img.Width)));
            picture.Location=new Point(12,12); viewport.AutoScrollMinSize=new Size(width+24,picture.Height+24);
        }
        void DisplayPage()
        {
            int page=chapters.SelectedIndex+1; if(page<1) return;
            try {
                using var stream=OpenResource($"page-{page}.png");
                using var original=Image.FromStream(stream);
                var old=picture.Image; picture.Image=new Bitmap(original); old?.Dispose(); FitPage();
                previous.Enabled=page>1; next.Enabled=page<chapters.Items.Count; count.Text=$"{page} / {chapters.Items.Count}";
            } catch(Exception ex) { LargeMessageBox.Show(ex.Message,"Handleiding openen mislukt"); }
        }
        previous.Click+=(_,_)=>{if(chapters.SelectedIndex>0) chapters.SelectedIndex--;};
        next.Click+=(_,_)=>{if(chapters.SelectedIndex<chapters.Items.Count-1) chapters.SelectedIndex++;};
        chapters.SelectedIndexChanged+=(_,_)=>DisplayPage(); zoom.SelectedIndexChanged+=(_,_)=>FitPage(); viewport.SizeChanged+=(_,_)=>FitPage();
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,FlowDirection=FlowDirection.RightToLeft,WrapContents=true};
        var close=new Button {Text="Sluiten",DialogResult=DialogResult.OK,AutoSize=true};
        var save=new Button {Text="PDF opslaan",AutoSize=true};
        var copy=new Button {Text="Tekst kopiëren",AutoSize=true};
        save.Click+=(_,_)=>{
            using var dialog=new SaveFileDialog { Filter="PDF-document|*.pdf", FileName="LinkTools_Handleiding.pdf", AddExtension=true, DefaultExt="pdf", OverwritePrompt=true };
            if(dialog.ShowDialog(form)!=DialogResult.OK)return;
            try { using var pdf=OpenResource("LinkTools_Handleiding.pdf"); using var output=File.Create(dialog.FileName); pdf.CopyTo(output); }
            catch(Exception ex){LargeMessageBox.Show(ex.Message,"PDF opslaan mislukt");}
        };
        copy.Click+=(_,_)=>{try {using var source=typeof(ManualWindow).Assembly.GetManifestResourceStream("LinkTools.Handleiding.txt") ?? throw new InvalidOperationException("Handleidingtekst ontbreekt."); using var reader=new StreamReader(source); Clipboard.SetText(reader.ReadToEnd().ReplaceLineEndings(Environment.NewLine));} catch(Exception ex){LargeMessageBox.Show(ex.Message,"Kopiëren mislukt");}};
        actions.Controls.AddRange(new Control[]{close,save,copy}); layout.Controls.Add(actions,0,3);
        form.Controls.Add(layout); form.CancelButton=close;
        UiTheme.Apply(form,System.Drawing.Color.FromArgb(19,120,111));
        title.ForeColor=SystemInformation.HighContrast?SystemColors.WindowText:UiTheme.Navy;
        form.Shown+=(_,_)=>{chapters.SelectedIndex=0;};
        try {form.ShowDialog(owner);} finally {var old=picture.Image; picture.Image=null; old?.Dispose();}
    }
}
