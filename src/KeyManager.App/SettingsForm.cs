namespace KeyManager.App;

/// <summary>Auto-lock, clipboard and display preferences.</summary>
public partial class SettingsForm : Form
{
    public SettingsForm()
    {
        InitializeComponent();
        UiTheme.Apply(this);
        UiTheme.StyleButton(buttonSave, primary: true);
        var settings = AppSettings.Current;
        numericAutoLock.Value = Math.Clamp(settings.AutoLockMinutes, 0, (int)numericAutoLock.Maximum);
        numericClipboard.Value = Math.Clamp(settings.ClipboardClearSeconds, 0, (int)numericClipboard.Maximum);
        checkBoxLockOnMinimize.Checked = settings.LockOnMinimize;
        checkBoxMaskSecrets.Checked = settings.MaskSecrets;
    }

    private void OnSave(object? sender, EventArgs e)
    {
        var settings = AppSettings.Current;
        settings.AutoLockMinutes = (int)numericAutoLock.Value;
        settings.ClipboardClearSeconds = (int)numericClipboard.Value;
        settings.LockOnMinimize = checkBoxLockOnMinimize.Checked;
        settings.MaskSecrets = checkBoxMaskSecrets.Checked;
        settings.Save();
        DialogResult = DialogResult.OK;
        Close();
    }
}
