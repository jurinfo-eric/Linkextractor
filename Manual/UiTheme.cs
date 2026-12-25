using System.Drawing;
using System.Windows.Forms;

namespace LinkExtractor;

// Shared, local presentation layer. The offline and online routines are untouched.
internal static class UiTheme
{
    internal static readonly Color Navy=Color.FromArgb(25,49,78);
    internal static readonly Color Teal=Color.FromArgb(19,120,111);
    internal static readonly Color Blue=Color.FromArgb(36,87,138);
    static readonly Color Canvas=Color.FromArgb(242,247,250);
    static readonly Color Ink=Color.FromArgb(38,61,80);
    static readonly Color Border=Color.FromArgb(202,217,227);
    static readonly Color Alt=Color.FromArgb(246,249,251);
    static readonly Color Muted=Color.FromArgb(82,103,125);

    internal static void Apply(Form form,Color accent)
    {
        if(SystemInformation.HighContrast) return;
        form.BackColor=Canvas; form.ForeColor=Ink;
        void Visit(Control control)
        {
            switch(control)
            {
                case Button button:
                    StyleButton(button,accent); break;
                case DataGridView grid:
                    grid.EnableHeadersVisualStyles=false;
                    grid.BackgroundColor=Color.White; grid.BorderStyle=BorderStyle.FixedSingle; grid.GridColor=Border;
                    grid.ColumnHeadersDefaultCellStyle.BackColor=Navy; grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Navy; grid.ColumnHeadersDefaultCellStyle.SelectionForeColor=Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(5,5,5,5);
                    grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                    grid.DefaultCellStyle.BackColor=Color.White; grid.DefaultCellStyle.ForeColor=Ink;
                    grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(212,232,248); grid.DefaultCellStyle.SelectionForeColor=Navy;
                    grid.DefaultCellStyle.Padding=new Padding(4,4,4,4);
                    grid.AlternatingRowsDefaultCellStyle.BackColor=Alt;
                    grid.RowsDefaultCellStyle.Padding=new Padding(4,4,4,4);
                    break;
                case ListBox list: list.BackColor=Color.White; list.ForeColor=Ink; break;
                case TextBoxBase input: input.BackColor=Color.White; input.ForeColor=Ink; break;
                case CheckBox check: check.ForeColor=Ink; break;
            }
            foreach(Control child in control.Controls) Visit(child);
        }
        Visit(form);
    }
    static void StyleButton(Button button,Color accent)
    {
        bool primary=button.Text is "Links extraheren" or "Exporteren" or "Online controleren" or "Rapport opslaan" or "PDF opslaan";
        bool stop=button.Text=="Controle stoppen";
        button.FlatStyle=FlatStyle.Flat; button.UseVisualStyleBackColor=false;
        button.BackColor=primary?accent:stop?Color.FromArgb(255,244,218):Color.White;
        button.ForeColor=primary?Color.White:stop?Color.FromArgb(139,85,19):Navy;
        button.FlatAppearance.BorderColor=primary?accent:Border; button.FlatAppearance.BorderSize=1;
        button.FlatAppearance.MouseOverBackColor=primary?ControlPaint.Dark(accent,0.12f):Color.FromArgb(231,241,247);
        button.FlatAppearance.MouseDownBackColor=primary?ControlPaint.Dark(accent,0.22f):Color.FromArgb(212,229,240);
        button.MinimumSize=new Size(button.MinimumSize.Width,Math.Max(34,button.MinimumSize.Height));
        if(button.AutoSize) button.Padding=new Padding(7,2,7,2);
    }
    internal static void StatusColors(DataGridView grid,int statusColumn)
    {
        if(SystemInformation.HighContrast) return;
        grid.CellFormatting+=(_,e)=>{
            if(e.RowIndex<0||e.ColumnIndex!=statusColumn)return;
            string value=e.Value as string??"";
            (Color bg,Color fg)=value switch {
                "Bereikbaar" or "Bereikbaar na doorverwijzing" or "Geen privacyrisico gedetecteerd" => (Color.FromArgb(230,246,240),Color.FromArgb(15,100,82)),
                "Niet gevonden" => (Color.FromArgb(251,235,235),Color.FromArgb(156,53,53)),
                "Nakijken" or "Geblokkeerd" or "Handmatige controle aanbevolen" => (Color.FromArgb(255,244,218),Color.FromArgb(125,77,14)),
                _ => (Color.FromArgb(239,244,248),Muted)
            };
            e.CellStyle.BackColor=bg; e.CellStyle.ForeColor=fg;
            e.CellStyle.SelectionBackColor=bg; e.CellStyle.SelectionForeColor=fg;
        };
    }
}
