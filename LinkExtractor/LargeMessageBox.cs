using System.Drawing;
using System.Windows.Forms;
namespace LinkExtractor;

// Larger, resizable local dialogs; no network or system changes.
internal static class LargeMessageBox
{
    public static DialogResult Show(string text, string caption = "LinkTools",
        MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        using var form = new Form { Text = caption, StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Segoe UI", 11), ShowInTaskbar = false, MinimizeBox = false,
            MaximizeBox = true, AutoScaleMode = AutoScaleMode.Dpi };
        var owner = Form.ActiveForm;
        var area = (owner == null ? Screen.PrimaryScreen! : Screen.FromControl(owner)).WorkingArea;
        form.Size = new Size(Math.Min(800, area.Width - 40), Math.Min(460, area.Height - 40));
        form.MinimumSize = new Size(Math.Min(480, form.Width), Math.Min(300, form.Height));
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 3 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = caption, AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(25,49,78), Margin = new Padding(0,0,0,12) }, 0, 0);
        layout.Controls.Add(new TextBox { Text = text, Multiline = true, ReadOnly = true, WordWrap = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = SystemColors.Window, TabStop = false }, 0, 1);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0,12,0,0) };
        (string, DialogResult)[] choices = buttons switch {
            MessageBoxButtons.YesNo => new[] { ("Ja", DialogResult.Yes), ("Nee", DialogResult.No) },
            MessageBoxButtons.YesNoCancel => new[] { ("Ja", DialogResult.Yes), ("Nee", DialogResult.No), ("Annuleren", DialogResult.Cancel) },
            MessageBoxButtons.OKCancel => new[] { ("OK", DialogResult.OK), ("Annuleren", DialogResult.Cancel) },
            _ => new[] { ("OK", DialogResult.OK) }
        };
        var controls = choices.Select(c => new Button { Text = c.Item1, DialogResult = c.Item2, Size = new Size(110,40), Margin = new Padding(6) }).ToArray();
        foreach (var b in controls.Reverse()) panel.Controls.Add(b);
        var index = defaultButton == MessageBoxDefaultButton.Button2 ? 1 : defaultButton == MessageBoxDefaultButton.Button3 ? 2 : 0;
        form.AcceptButton = controls[Math.Min(index, controls.Length-1)];
        form.CancelButton = controls[^1];
        layout.Controls.Add(panel, 0, 2); form.Controls.Add(layout); UiTheme.Apply(form,UiTheme.Teal);
        form.Shown += (_,_) => controls[Math.Min(index, controls.Length-1)].Focus();
        return owner == null ? form.ShowDialog() : form.ShowDialog(owner);
    }
}
