namespace KeyManager.App;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.tableLayoutMain = new System.Windows.Forms.TableLayoutPanel();
        this.labelSecurity = new System.Windows.Forms.Label();
        this.labelAutoLock = new System.Windows.Forms.Label();
        this.numericAutoLock = new System.Windows.Forms.NumericUpDown();
        this.labelAutoLockHint = new System.Windows.Forms.Label();
        this.checkBoxLockOnMinimize = new System.Windows.Forms.CheckBox();
        this.labelClipboard = new System.Windows.Forms.Label();
        this.numericClipboard = new System.Windows.Forms.NumericUpDown();
        this.labelClipboardHint = new System.Windows.Forms.Label();
        this.labelDisplay = new System.Windows.Forms.Label();
        this.checkBoxMaskSecrets = new System.Windows.Forms.CheckBox();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonSave = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableLayoutMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numericAutoLock)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numericClipboard)).BeginInit();
        this.flowButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 3;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelSecurity, 0, 0);
        this.tableLayoutMain.Controls.Add(this.labelAutoLock, 0, 1);
        this.tableLayoutMain.Controls.Add(this.numericAutoLock, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelAutoLockHint, 2, 1);
        this.tableLayoutMain.Controls.Add(this.checkBoxLockOnMinimize, 0, 2);
        this.tableLayoutMain.Controls.Add(this.labelClipboard, 0, 3);
        this.tableLayoutMain.Controls.Add(this.numericClipboard, 1, 3);
        this.tableLayoutMain.Controls.Add(this.labelClipboardHint, 2, 3);
        this.tableLayoutMain.Controls.Add(this.labelDisplay, 0, 4);
        this.tableLayoutMain.Controls.Add(this.checkBoxMaskSecrets, 0, 5);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 6);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(24, 14, 24, 8);
        this.tableLayoutMain.RowCount = 7;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.SetColumnSpan(this.labelSecurity, 3);
        this.tableLayoutMain.SetColumnSpan(this.checkBoxLockOnMinimize, 3);
        this.tableLayoutMain.SetColumnSpan(this.labelDisplay, 3);
        this.tableLayoutMain.SetColumnSpan(this.checkBoxMaskSecrets, 3);
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 3);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelSecurity
        //
        this.labelSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelSecurity.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
        this.labelSecurity.ForeColor = System.Drawing.Color.FromArgb(112, 115, 125);
        this.labelSecurity.Name = "labelSecurity";
        this.labelSecurity.Text = "SECURITY";
        this.labelSecurity.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        //
        // labelAutoLock
        //
        this.labelAutoLock.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelAutoLock.Name = "labelAutoLock";
        this.labelAutoLock.Text = "Auto-lock after inactivity";
        this.labelAutoLock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // numericAutoLock
        //
        this.numericAutoLock.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numericAutoLock.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
        this.numericAutoLock.Name = "numericAutoLock";
        this.numericAutoLock.Size = new System.Drawing.Size(74, 23);
        this.numericAutoLock.TabIndex = 1;
        //
        // labelAutoLockHint
        //
        this.labelAutoLockHint.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelAutoLockHint.ForeColor = System.Drawing.Color.FromArgb(152, 155, 164);
        this.labelAutoLockHint.Name = "labelAutoLockHint";
        this.labelAutoLockHint.Text = "minutes (0 = never)";
        this.labelAutoLockHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // checkBoxLockOnMinimize
        //
        this.checkBoxLockOnMinimize.AutoSize = true;
        this.checkBoxLockOnMinimize.Name = "checkBoxLockOnMinimize";
        this.checkBoxLockOnMinimize.TabIndex = 2;
        this.checkBoxLockOnMinimize.Text = "Lock the vault when the window is minimized";
        this.checkBoxLockOnMinimize.UseVisualStyleBackColor = true;
        //
        // labelClipboard
        //
        this.labelClipboard.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelClipboard.Name = "labelClipboard";
        this.labelClipboard.Text = "Clear copied secrets after";
        this.labelClipboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // numericClipboard
        //
        this.numericClipboard.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.numericClipboard.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
        this.numericClipboard.Name = "numericClipboard";
        this.numericClipboard.Size = new System.Drawing.Size(74, 23);
        this.numericClipboard.TabIndex = 3;
        //
        // labelClipboardHint
        //
        this.labelClipboardHint.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelClipboardHint.ForeColor = System.Drawing.Color.FromArgb(152, 155, 164);
        this.labelClipboardHint.Name = "labelClipboardHint";
        this.labelClipboardHint.Text = "seconds (0 = never)";
        this.labelClipboardHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // labelDisplay
        //
        this.labelDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelDisplay.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
        this.labelDisplay.ForeColor = System.Drawing.Color.FromArgb(112, 115, 125);
        this.labelDisplay.Name = "labelDisplay";
        this.labelDisplay.Text = "DISPLAY";
        this.labelDisplay.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        //
        // checkBoxMaskSecrets
        //
        this.checkBoxMaskSecrets.AutoSize = true;
        this.checkBoxMaskSecrets.Name = "checkBoxMaskSecrets";
        this.checkBoxMaskSecrets.TabIndex = 4;
        this.checkBoxMaskSecrets.Text = "Hide secret values until \"Reveal\" is clicked";
        this.checkBoxMaskSecrets.UseVisualStyleBackColor = true;
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonSave);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.TabIndex = 5;
        this.flowButtons.WrapContents = false;
        //
        // buttonSave
        //
        this.buttonSave.Name = "buttonSave";
        this.buttonSave.Size = new System.Drawing.Size(100, 34);
        this.buttonSave.TabIndex = 0;
        this.buttonSave.Text = "Save";
        this.buttonSave.UseVisualStyleBackColor = true;
        this.buttonSave.Click += new System.EventHandler(this.OnSave);
        //
        // buttonCancel
        //
        this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new System.Drawing.Size(92, 34);
        this.buttonCancel.TabIndex = 1;
        this.buttonCancel.Text = "Cancel";
        this.buttonCancel.UseVisualStyleBackColor = true;
        //
        // SettingsForm
        //
        this.AcceptButton = this.buttonSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.buttonCancel;
        this.ClientSize = new System.Drawing.Size(520, 330);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SettingsForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Settings";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numericAutoLock)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numericClipboard)).EndInit();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelSecurity;
    private System.Windows.Forms.Label labelAutoLock;
    private System.Windows.Forms.NumericUpDown numericAutoLock;
    private System.Windows.Forms.Label labelAutoLockHint;
    private System.Windows.Forms.CheckBox checkBoxLockOnMinimize;
    private System.Windows.Forms.Label labelClipboard;
    private System.Windows.Forms.NumericUpDown numericClipboard;
    private System.Windows.Forms.Label labelClipboardHint;
    private System.Windows.Forms.Label labelDisplay;
    private System.Windows.Forms.CheckBox checkBoxMaskSecrets;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonSave;
    private System.Windows.Forms.Button buttonCancel;
}
