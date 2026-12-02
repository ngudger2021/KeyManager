namespace KeyManager.App;

/// <summary>Themed drop-in replacement for MessageBox.Show (same signatures, dark styling, icon glyphs).</summary>
public static class Msg
{
    public static DialogResult Show(string text, string caption, MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        => Show(null, text, caption, buttons, icon, defaultButton);

    public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.None, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        using var dialog = new MessageDialog(text, caption, buttons, icon, defaultButton);
        return owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
    }

    private sealed class MessageDialog : Form
    {
        public MessageDialog(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            Text = caption;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Dpi;
            UiTheme.Apply(this);

            var (glyph, color) = icon switch
            {
                MessageBoxIcon.Error => ('', UiTheme.Danger),
                MessageBoxIcon.Warning => (Icons.Warning, UiTheme.Warning),
                MessageBoxIcon.Question => (Icons.Info, UiTheme.Accent),
                MessageBoxIcon.Information => (Icons.Info, UiTheme.Accent),
                _ => ('\0', UiTheme.Accent),
            };

            var textFont = UiTheme.UiFont(9.5F);
            var measured = TextRenderer.MeasureText(text, textFont, new Size(420, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            var textHeight = Math.Max(measured.Height, 36);
            var textWidth = Math.Max(measured.Width, 220);
            var iconWidth = glyph == '\0' ? 0 : 52;

            var body = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.WindowBack, Padding = new Padding(24, 22, 24, 18) };
            if (glyph != '\0')
            {
                body.Controls.Add(new PictureBox
                {
                    Image = Icons.Glyph(glyph, 32, color),
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Location = new Point(24, 22),
                    Size = new Size(36, 36),
                });
            }
            body.Controls.Add(new Label
            {
                Text = text,
                Font = textFont,
                ForeColor = UiTheme.Text,
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(24 + iconWidth, 22),
                Size = new Size(textWidth + 4, textHeight + 4),
            });

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = UiTheme.Surface,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(16, 11, 16, 0),
                WrapContents = false,
            };

            var specs = buttons switch
            {
                MessageBoxButtons.OKCancel => new[] { ("Cancel", DialogResult.Cancel), ("OK", DialogResult.OK) },
                MessageBoxButtons.YesNo => new[] { ("No", DialogResult.No), ("Yes", DialogResult.Yes) },
                MessageBoxButtons.YesNoCancel => new[] { ("Cancel", DialogResult.Cancel), ("No", DialogResult.No), ("Yes", DialogResult.Yes) },
                MessageBoxButtons.RetryCancel => new[] { ("Cancel", DialogResult.Cancel), ("Retry", DialogResult.Retry) },
                _ => new[] { ("OK", DialogResult.OK) },
            };

            // specs run right-to-left; "default button" indexes left-to-right, like MessageBox.
            var ordered = specs.Reverse().ToArray();
            var defaultIndex = Math.Min((int)defaultButton / 256, ordered.Length - 1);
            Button? defaultControl = null;
            Button? cancelControl = null;
            foreach (var (label, result) in specs)
            {
                var button = new Button { Text = label, DialogResult = result, Size = new Size(88, 32), Margin = new Padding(8, 0, 0, 0) };
                var isDefault = ordered[defaultIndex].Item2 == result;
                var affirmative = result is DialogResult.OK or DialogResult.Yes or DialogResult.Retry;
                UiTheme.StyleButton(button, primary: isDefault && affirmative);
                if (isDefault) defaultControl = button;
                if (result is DialogResult.Cancel or DialogResult.No && cancelControl is null) cancelControl = button;
                footer.Controls.Add(button);
            }

            Controls.Add(body);
            Controls.Add(footer);
            ClientSize = new Size(24 + iconWidth + textWidth + 28, 22 + textHeight + 18 + 54 + 8);
            AcceptButton = defaultControl;
            if (buttons == MessageBoxButtons.OK) CancelButton = defaultControl;
            else if (buttons != MessageBoxButtons.YesNo) CancelButton = cancelControl;
            else ControlBox = false;
            Shown += (_, _) => defaultControl?.Focus();
        }
    }
}
