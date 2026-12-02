namespace KeyManager.App;

partial class ImportKeyForm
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
        panelFile = new Panel();
        labelFile = new Label();
        textBoxPath = new TextBox();
        buttonBrowse = new Button();
        textBoxContent = new TextBox();
        tableOptions = new TableLayoutPanel();
        labelName = new Label();
        textBoxName = new TextBox();
        labelPassphrase = new Label();
        textBoxKeyPassphrase = new TextBox();
        checkBoxRemember = new CheckBox();
        labelNote = new Label();
        tableButtons = new TableLayoutPanel();
        buttonImport = new Button();
        buttonCancel = new Button();
        panelFile.SuspendLayout();
        tableOptions.SuspendLayout();
        tableButtons.SuspendLayout();
        SuspendLayout();
        // 
        // panelFile
        // 
        panelFile.Controls.Add(labelFile);
        panelFile.Controls.Add(textBoxPath);
        panelFile.Controls.Add(buttonBrowse);
        panelFile.Dock = DockStyle.Top;
        panelFile.Location = new Point(0, 0);
        panelFile.Name = "panelFile";
        panelFile.Padding = new Padding(10, 6, 10, 0);
        panelFile.Size = new Size(860, 46);
        panelFile.TabIndex = 0;
        // 
        // labelFile
        // 
        labelFile.AutoSize = true;
        labelFile.Location = new Point(13, 15);
        labelFile.Name = "labelFile";
        labelFile.Size = new Size(48, 15);
        labelFile.TabIndex = 0;
        labelFile.Text = "Key file:";
        // 
        // textBoxPath
        // 
        textBoxPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        textBoxPath.Location = new Point(70, 12);
        textBoxPath.Name = "textBoxPath";
        textBoxPath.ReadOnly = true;
        textBoxPath.Size = new Size(670, 23);
        textBoxPath.TabIndex = 1;
        // 
        // buttonBrowse
        // 
        buttonBrowse.Anchor = AnchorStyles.Right;
        buttonBrowse.Location = new Point(752, 10);
        buttonBrowse.Name = "buttonBrowse";
        buttonBrowse.Size = new Size(96, 28);
        buttonBrowse.TabIndex = 2;
        buttonBrowse.Text = "Browse…";
        buttonBrowse.UseVisualStyleBackColor = true;
        // 
        // textBoxContent
        // 
        textBoxContent.AcceptsReturn = true;
        textBoxContent.AcceptsTab = true;
        textBoxContent.BackColor = Color.FromArgb(48, 48, 54);
        textBoxContent.BorderStyle = BorderStyle.FixedSingle;
        textBoxContent.Dock = DockStyle.Fill;
        textBoxContent.ForeColor = Color.FromArgb(235, 235, 240);
        textBoxContent.Location = new Point(0, 46);
        textBoxContent.Multiline = true;
        textBoxContent.Name = "textBoxContent";
        textBoxContent.ScrollBars = ScrollBars.Both;
        textBoxContent.Size = new Size(860, 348);
        textBoxContent.TabIndex = 1;
        textBoxContent.WordWrap = false;
        // 
        // tableOptions
        // 
        tableOptions.ColumnCount = 2;
        tableOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        tableOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableOptions.Controls.Add(labelName, 0, 0);
        tableOptions.Controls.Add(textBoxName, 1, 0);
        tableOptions.Controls.Add(labelPassphrase, 0, 1);
        tableOptions.Controls.Add(textBoxKeyPassphrase, 1, 1);
        tableOptions.Controls.Add(checkBoxRemember, 1, 2);
        tableOptions.Controls.Add(labelNote, 0, 3);
        tableOptions.Dock = DockStyle.Bottom;
        tableOptions.Location = new Point(0, 394);
        tableOptions.Name = "tableOptions";
        tableOptions.RowCount = 4;
        tableOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tableOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tableOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tableOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tableOptions.Size = new Size(860, 144);
        tableOptions.TabIndex = 2;
        // 
        // labelName
        // 
        labelName.Dock = DockStyle.Fill;
        labelName.Location = new Point(3, 0);
        labelName.Name = "labelName";
        labelName.Size = new Size(144, 34);
        labelName.TabIndex = 0;
        labelName.Text = "Label (optional):";
        labelName.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // textBoxName
        // 
        textBoxName.Dock = DockStyle.Fill;
        textBoxName.Location = new Point(153, 3);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(704, 23);
        textBoxName.TabIndex = 1;
        // 
        // labelPassphrase
        // 
        labelPassphrase.Dock = DockStyle.Fill;
        labelPassphrase.Location = new Point(3, 34);
        labelPassphrase.Name = "labelPassphrase";
        labelPassphrase.Size = new Size(144, 34);
        labelPassphrase.TabIndex = 2;
        labelPassphrase.Text = "Key passphrase:";
        labelPassphrase.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // textBoxKeyPassphrase
        // 
        textBoxKeyPassphrase.Dock = DockStyle.Fill;
        textBoxKeyPassphrase.Location = new Point(153, 37);
        textBoxKeyPassphrase.Name = "textBoxKeyPassphrase";
        textBoxKeyPassphrase.Size = new Size(704, 23);
        textBoxKeyPassphrase.TabIndex = 3;
        textBoxKeyPassphrase.UseSystemPasswordChar = true;
        // 
        // checkBoxRemember
        // 
        checkBoxRemember.Anchor = AnchorStyles.Left;
        checkBoxRemember.AutoSize = true;
        checkBoxRemember.Location = new Point(153, 73);
        checkBoxRemember.Name = "checkBoxRemember";
        checkBoxRemember.Size = new Size(187, 19);
        checkBoxRemember.TabIndex = 4;
        checkBoxRemember.Text = "Remember passphrase in vault";
        checkBoxRemember.UseVisualStyleBackColor = true;
        // 
        // labelNote
        // 
        tableOptions.SetColumnSpan(labelNote, 2);
        labelNote.Dock = DockStyle.Fill;
        labelNote.ForeColor = Color.FromArgb(160, 160, 170);
        labelNote.Location = new Point(3, 98);
        labelNote.Name = "labelNote";
        labelNote.Size = new Size(854, 46);
        labelNote.TabIndex = 5;
        labelNote.Text = "PGP, SSH private keys, SSH public lines and X.509 certificates are auto-detected. Passphrase-protected keys need their key passphrase here.";
        // 
        // tableButtons
        // 
        tableButtons.ColumnCount = 3;
        tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        tableButtons.Controls.Add(buttonImport, 1, 0);
        tableButtons.Controls.Add(buttonCancel, 2, 0);
        tableButtons.Dock = DockStyle.Bottom;
        tableButtons.Location = new Point(0, 538);
        tableButtons.Name = "tableButtons";
        tableButtons.Padding = new Padding(0, 6, 0, 8);
        tableButtons.RowCount = 1;
        tableButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableButtons.Size = new Size(860, 46);
        tableButtons.TabIndex = 3;
        // 
        // buttonImport
        // 
        buttonImport.Anchor = AnchorStyles.Right;
        buttonImport.Location = new Point(659, 9);
        buttonImport.Name = "buttonImport";
        buttonImport.Size = new Size(98, 26);
        buttonImport.TabIndex = 0;
        buttonImport.Text = "Import";
        buttonImport.UseVisualStyleBackColor = true;
        // 
        // buttonCancel
        // 
        buttonCancel.Anchor = AnchorStyles.Right;
        buttonCancel.DialogResult = DialogResult.Cancel;
        buttonCancel.Location = new Point(769, 9);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(88, 26);
        buttonCancel.TabIndex = 1;
        buttonCancel.Text = "Cancel";
        buttonCancel.UseVisualStyleBackColor = true;
        // 
        // ImportKeyForm
        // 
        AcceptButton = buttonImport;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonCancel;
        ClientSize = new Size(860, 584);
        Controls.Add(textBoxContent);
        Controls.Add(tableOptions);
        Controls.Add(tableButtons);
        Controls.Add(panelFile);
        MinimumSize = new Size(640, 480);
        Name = "ImportKeyForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Import key";
        panelFile.ResumeLayout(false);
        panelFile.PerformLayout();
        tableOptions.ResumeLayout(false);
        tableOptions.PerformLayout();
        tableButtons.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel panelFile;
    private System.Windows.Forms.Label labelFile;
    private System.Windows.Forms.TextBox textBoxPath;
    private System.Windows.Forms.Button buttonBrowse;
    private System.Windows.Forms.TextBox textBoxContent;
    private System.Windows.Forms.TableLayoutPanel tableOptions;
    private System.Windows.Forms.Label labelName;
    private System.Windows.Forms.TextBox textBoxName;
    private System.Windows.Forms.Label labelPassphrase;
    private System.Windows.Forms.TextBox textBoxKeyPassphrase;
    private System.Windows.Forms.CheckBox checkBoxRemember;
    private System.Windows.Forms.Label labelNote;
    private System.Windows.Forms.TableLayoutPanel tableButtons;
    private System.Windows.Forms.Button buttonImport;
    private System.Windows.Forms.Button buttonCancel;
}