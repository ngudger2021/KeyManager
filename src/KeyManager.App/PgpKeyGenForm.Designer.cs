namespace KeyManager.App;

partial class PgpKeyGenForm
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
        this.labelName = new System.Windows.Forms.Label();
        this.textBoxName = new System.Windows.Forms.TextBox();
        this.labelEmail = new System.Windows.Forms.Label();
        this.textBoxEmail = new System.Windows.Forms.TextBox();
        this.labelSize = new System.Windows.Forms.Label();
        this.comboBoxSize = new System.Windows.Forms.ComboBox();
        this.labelPassphrase = new System.Windows.Forms.Label();
        this.textBoxPassphrase = new System.Windows.Forms.TextBox();
        this.labelPassphraseConfirm = new System.Windows.Forms.Label();
        this.textBoxPassphraseConfirm = new System.Windows.Forms.TextBox();
        this.labelNote = new System.Windows.Forms.Label();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonGenerate = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableLayoutMain.SuspendLayout();
        this.flowButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 2;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelName, 0, 0);
        this.tableLayoutMain.Controls.Add(this.textBoxName, 1, 0);
        this.tableLayoutMain.Controls.Add(this.labelEmail, 0, 1);
        this.tableLayoutMain.Controls.Add(this.textBoxEmail, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelSize, 0, 2);
        this.tableLayoutMain.Controls.Add(this.comboBoxSize, 1, 2);
        this.tableLayoutMain.Controls.Add(this.labelPassphrase, 0, 3);
        this.tableLayoutMain.Controls.Add(this.textBoxPassphrase, 1, 3);
        this.tableLayoutMain.Controls.Add(this.labelPassphraseConfirm, 0, 4);
        this.tableLayoutMain.Controls.Add(this.textBoxPassphraseConfirm, 1, 4);
        this.tableLayoutMain.Controls.Add(this.labelNote, 0, 5);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 6);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 6);
        this.tableLayoutMain.RowCount = 7;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.SetColumnSpan(this.labelNote, 2);
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 2);
        this.tableLayoutMain.Size = new System.Drawing.Size(500, 294);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelName
        //
        this.labelName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelName.Location = new System.Drawing.Point(14, 14);
        this.labelName.Name = "labelName";
        this.labelName.Size = new System.Drawing.Size(148, 36);
        this.labelName.TabIndex = 0;
        this.labelName.Text = "Name (user ID):";
        this.labelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxName
        //
        this.textBoxName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxName.Location = new System.Drawing.Point(162, 17);
        this.textBoxName.Name = "textBoxName";
        this.textBoxName.Size = new System.Drawing.Size(324, 23);
        this.textBoxName.TabIndex = 1;
        //
        // labelEmail
        //
        this.labelEmail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelEmail.Location = new System.Drawing.Point(14, 50);
        this.labelEmail.Name = "labelEmail";
        this.labelEmail.Size = new System.Drawing.Size(148, 36);
        this.labelEmail.TabIndex = 2;
        this.labelEmail.Text = "Email:";
        this.labelEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxEmail
        //
        this.textBoxEmail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxEmail.Location = new System.Drawing.Point(162, 53);
        this.textBoxEmail.Name = "textBoxEmail";
        this.textBoxEmail.Size = new System.Drawing.Size(324, 23);
        this.textBoxEmail.TabIndex = 3;
        //
        // labelSize
        //
        this.labelSize.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelSize.Location = new System.Drawing.Point(14, 86);
        this.labelSize.Name = "labelSize";
        this.labelSize.Size = new System.Drawing.Size(148, 36);
        this.labelSize.TabIndex = 4;
        this.labelSize.Text = "Key size (bits):";
        this.labelSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // comboBoxSize
        //
        this.comboBoxSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboBoxSize.Location = new System.Drawing.Point(162, 89);
        this.comboBoxSize.Name = "comboBoxSize";
        this.comboBoxSize.Size = new System.Drawing.Size(140, 23);
        this.comboBoxSize.TabIndex = 5;
        //
        // labelPassphrase
        //
        this.labelPassphrase.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelPassphrase.Location = new System.Drawing.Point(14, 122);
        this.labelPassphrase.Name = "labelPassphrase";
        this.labelPassphrase.Size = new System.Drawing.Size(148, 36);
        this.labelPassphrase.TabIndex = 6;
        this.labelPassphrase.Text = "Key passphrase:";
        this.labelPassphrase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxPassphrase
        //
        this.textBoxPassphrase.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxPassphrase.Location = new System.Drawing.Point(162, 125);
        this.textBoxPassphrase.Name = "textBoxPassphrase";
        this.textBoxPassphrase.Size = new System.Drawing.Size(324, 23);
        this.textBoxPassphrase.TabIndex = 7;
        this.textBoxPassphrase.UseSystemPasswordChar = true;
        //
        // labelPassphraseConfirm
        //
        this.labelPassphraseConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelPassphraseConfirm.Location = new System.Drawing.Point(14, 158);
        this.labelPassphraseConfirm.Name = "labelPassphraseConfirm";
        this.labelPassphraseConfirm.Size = new System.Drawing.Size(148, 36);
        this.labelPassphraseConfirm.TabIndex = 8;
        this.labelPassphraseConfirm.Text = "Confirm passphrase:";
        this.labelPassphraseConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxPassphraseConfirm
        //
        this.textBoxPassphraseConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxPassphraseConfirm.Location = new System.Drawing.Point(162, 161);
        this.textBoxPassphraseConfirm.Name = "textBoxPassphraseConfirm";
        this.textBoxPassphraseConfirm.Size = new System.Drawing.Size(324, 23);
        this.textBoxPassphraseConfirm.TabIndex = 9;
        this.textBoxPassphraseConfirm.UseSystemPasswordChar = true;
        //
        // labelNote
        //
        this.labelNote.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelNote.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelNote.Location = new System.Drawing.Point(14, 194);
        this.labelNote.Name = "labelNote";
        this.labelNote.Size = new System.Drawing.Size(472, 62);
        this.labelNote.TabIndex = 10;
        this.labelNote.Text = "Leave the passphrase empty for none. A passphrase-protected key asks for it at each decrypt/sign. The vault master password always protects the stored copy.";
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonGenerate);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Location = new System.Drawing.Point(14, 256);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.Size = new System.Drawing.Size(472, 44);
        this.flowButtons.TabIndex = 11;
        this.flowButtons.WrapContents = false;
        //
        // buttonGenerate
        //
        this.buttonGenerate.Location = new System.Drawing.Point(376, 3);
        this.buttonGenerate.Name = "buttonGenerate";
        this.buttonGenerate.Size = new System.Drawing.Size(96, 30);
        this.buttonGenerate.TabIndex = 0;
        this.buttonGenerate.Text = "Generate";
        this.buttonGenerate.UseVisualStyleBackColor = true;
        this.buttonGenerate.Click += new System.EventHandler(this.OnGenerate);
        //
        // buttonCancel
        //
        this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.buttonCancel.Location = new System.Drawing.Point(282, 3);
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new System.Drawing.Size(88, 30);
        this.buttonCancel.TabIndex = 1;
        this.buttonCancel.Text = "Cancel";
        this.buttonCancel.UseVisualStyleBackColor = true;
        this.buttonCancel.Click += new System.EventHandler(this.OnCancel);
        //
        // PgpKeyGenForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(500, 294);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "PgpKeyGenForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "New PGP key";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelName;
    private System.Windows.Forms.TextBox textBoxName;
    private System.Windows.Forms.Label labelEmail;
    private System.Windows.Forms.TextBox textBoxEmail;
    private System.Windows.Forms.Label labelSize;
    private System.Windows.Forms.ComboBox comboBoxSize;
    private System.Windows.Forms.Label labelPassphrase;
    private System.Windows.Forms.TextBox textBoxPassphrase;
    private System.Windows.Forms.Label labelPassphraseConfirm;
    private System.Windows.Forms.TextBox textBoxPassphraseConfirm;
    private System.Windows.Forms.Label labelNote;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonGenerate;
    private System.Windows.Forms.Button buttonCancel;
}