namespace KeyManager.App;

using KeyManager.Core.Vault;

/// <summary>Rename a key and edit its comment, notes, expiry and favorite flag.</summary>
public partial class EditEntryForm : Form
{
    public string EntryName => textBoxName.Text.Trim();
    public string? EntryComment => string.IsNullOrWhiteSpace(textBoxComment.Text) ? null : textBoxComment.Text.Trim();
    public string? EntryNotes => string.IsNullOrWhiteSpace(textBoxNotes.Text) ? null : textBoxNotes.Text.Trim();
    public bool IsFavorite => checkBoxFavorite.Checked;
    public DateTime? ExpiresUtc => checkBoxExpires.Checked ? DateTime.SpecifyKind(dateTimePickerExpires.Value.Date, DateTimeKind.Local).ToUniversalTime() : null;

    /// <summary>Designer entry point.</summary>
    public EditEntryForm() : this(new KeyEntry { Name = "Example" }, null)
    {
    }

    public EditEntryForm(KeyEntry entry, DateTime? currentExpiry)
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonSave, primary: true);
        Text = "Edit properties — " + entry.Name;
        textBoxName.Text = entry.Name;
        textBoxComment.Text = entry.Comment ?? "";
        textBoxNotes.Text = (entry.Notes ?? "").Replace("\n", "\r\n");
        checkBoxFavorite.Checked = entry.Favorite;
        if (currentExpiry is { } expiry)
        {
            checkBoxExpires.Checked = true;
            dateTimePickerExpires.Value = expiry.ToLocalTime().Date;
        }
        else
        {
            dateTimePickerExpires.Value = DateTime.Today.AddYears(1);
        }
        Shown += (_, _) =>
        {
            textBoxName.Focus();
            textBoxName.SelectAll();
        };
    }

    private void OnExpiresChanged(object? sender, EventArgs e) => dateTimePickerExpires.Enabled = checkBoxExpires.Checked;

    private void OnSave(object? sender, EventArgs e)
    {
        if (EntryName.Length == 0)
        {
            Msg.Show(this, "A key needs a name.", "Edit properties", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}
