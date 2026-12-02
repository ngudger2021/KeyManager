namespace KeyManager.App;

using KeyManager.Core.Vault;

/// <summary>Pick recipients for encryption (multi-select) or one key for decryption (single-select).</summary>
public partial class RecipientPickForm : Form
{
    private readonly List<KeyEntry> _candidates;
    private readonly bool _multi;

    public List<KeyEntry> Selected { get; private set; } = new();
    public bool ArmoredOutput => checkBoxArmor.Checked;

    /// <summary>Designer entry point.</summary>
    public RecipientPickForm() : this(new List<KeyEntry>(), pickMode: true, title: "Choose PGP keys")
    {
    }

    public RecipientPickForm(List<KeyEntry> candidates, bool pickMode = true, string title = "Choose PGP keys")
    {
        _candidates = candidates;
        _multi = pickMode;
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonOk, primary: true);

        Text = title;
        buttonOk.Text = pickMode ? "Encrypt" : "Decrypt";
        labelHeader.Text = pickMode
            ? "Encrypt to which key(s)? Check all recipients that apply:"
            : "Which private key should be used?";
        foreach (var candidate in candidates)
        {
            var id = string.IsNullOrEmpty(candidate.Fingerprint) ? "" : "   …" + candidate.Fingerprint![Math.Max(0, candidate.Fingerprint.Length - 9)..];
            checkedListBoxKeys.Items.Add(candidate.Name + "   [" + candidate.Algorithm + "]" + id + (candidate.PrivateData is null ? "   (public only)" : ""));
        }
        if (!pickMode && checkedListBoxKeys.Items.Count > 0)
        {
            checkedListBoxKeys.SelectedIndex = 0;
        }
        checkBoxArmor.Visible = pickMode;
        if (!pickMode)
        {
            // single choice: ticking one clears the others (radio behaviour)
            checkedListBoxKeys.ItemCheck += (_, e) =>
            {
                if (e.NewValue != CheckState.Checked) return;
                BeginInvoke(() =>
                {
                    for (var i = 0; i < checkedListBoxKeys.Items.Count; i++)
                        if (i != e.Index) checkedListBoxKeys.SetItemChecked(i, false);
                });
            };
        }
    }

    private void OnOk(object? sender, EventArgs e)
    {
        if (_multi)
        {
            Selected = checkedListBoxKeys.CheckedIndices.Cast<int>()
                .Where(i => i < _candidates.Count)
                .Select(i => _candidates[i])
                .ToList();
        }
        else
        {
            var index = checkedListBoxKeys.CheckedIndices.Count > 0 ? checkedListBoxKeys.CheckedIndices[0] : checkedListBoxKeys.SelectedIndex;
            Selected = index >= 0 && index < _candidates.Count ? new List<KeyEntry> { _candidates[index] } : new();
        }

        if (Selected.Count == 0)
        {
            Msg.Show(this, "Select at least one key.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}