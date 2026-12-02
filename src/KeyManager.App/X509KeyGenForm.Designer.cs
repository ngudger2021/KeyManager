namespace KeyManager.App;

partial class X509KeyGenForm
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
        this.labelCommonName = new System.Windows.Forms.Label();
        this.textBoxCommonName = new System.Windows.Forms.TextBox();
        this.labelKeyType = new System.Windows.Forms.Label();
        this.comboBoxKeyType = new System.Windows.Forms.ComboBox();
        this.labelYears = new System.Windows.Forms.Label();
        this.numericUpDownYears = new System.Windows.Forms.NumericUpDown();
        this.labelPassword = new System.Windows.Forms.Label();
        this.textBoxPassword = new System.Windows.Forms.TextBox();
        this.labelNote = new System.Windows.Forms.Label();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonGenerate = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableLayoutMain.SuspendLayout();
        this.flowButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYears)).BeginInit();
        this.SuspendLayout();
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 2;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelCommonName, 0, 0);
        this.tableLayoutMain.Controls.Add(this.textBoxCommonName, 1, 0);
        this.tableLayoutMain.Controls.Add(this.labelKeyType, 0, 1);
        this.tableLayoutMain.Controls.Add(this.comboBoxKeyType, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelYears, 0, 2);
        this.tableLayoutMain.Controls.Add(this.numericUpDownYears, 1, 2);
        this.tableLayoutMain.Controls.Add(this.labelPassword, 0, 3);
        this.tableLayoutMain.Controls.Add(this.textBoxPassword, 1, 3);
        this.tableLayoutMain.Controls.Add(this.labelNote, 0, 4);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 5);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 6);
        this.tableLayoutMain.RowCount = 6;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.SetColumnSpan(this.labelNote, 2);
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 2);
        this.tableLayoutMain.Size = new System.Drawing.Size(500, 256);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelCommonName
        //
        this.labelCommonName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelCommonName.Location = new System.Drawing.Point(14, 14);
        this.labelCommonName.Name = "labelCommonName";
        this.labelCommonName.Size = new System.Drawing.Size(168, 36);
        this.labelCommonName.TabIndex = 0;
        this.labelCommonName.Text = "Common name (CN):";
        this.labelCommonName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxCommonName
        //
        this.textBoxCommonName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxCommonName.Location = new System.Drawing.Point(182, 17);
        this.textBoxCommonName.Name = "textBoxCommonName";
        this.textBoxCommonName.Size = new System.Drawing.Size(304, 23);
        this.textBoxCommonName.TabIndex = 1;
        //
        // labelKeyType
        //
        this.labelKeyType.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelKeyType.Location = new System.Drawing.Point(14, 50);
        this.labelKeyType.Name = "labelKeyType";
        this.labelKeyType.Size = new System.Drawing.Size(168, 36);
        this.labelKeyType.TabIndex = 2;
        this.labelKeyType.Text = "Key type:";
        this.labelKeyType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // comboBoxKeyType
        //
        this.comboBoxKeyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboBoxKeyType.Location = new System.Drawing.Point(182, 53);
        this.comboBoxKeyType.Name = "comboBoxKeyType";
        this.comboBoxKeyType.Size = new System.Drawing.Size(160, 23);
        this.comboBoxKeyType.TabIndex = 3;
        //
        // labelYears
        //
        this.labelYears.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelYears.Location = new System.Drawing.Point(14, 86);
        this.labelYears.Name = "labelYears";
        this.labelYears.Size = new System.Drawing.Size(168, 36);
        this.labelYears.TabIndex = 4;
        this.labelYears.Text = "Valid for (years):";
        this.labelYears.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // numericUpDownYears
        //
        this.numericUpDownYears.Location = new System.Drawing.Point(182, 89);
        this.numericUpDownYears.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        this.numericUpDownYears.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numericUpDownYears.Name = "numericUpDownYears";
        this.numericUpDownYears.Size = new System.Drawing.Size(90, 23);
        this.numericUpDownYears.TabIndex = 5;
        this.numericUpDownYears.Value = new decimal(new int[] { 2, 0, 0, 0 });
        //
        // labelPassword
        //
        this.labelPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelPassword.Location = new System.Drawing.Point(14, 122);
        this.labelPassword.Name = "labelPassword";
        this.labelPassword.Size = new System.Drawing.Size(168, 36);
        this.labelPassword.TabIndex = 6;
        this.labelPassword.Text = ".pfx password (optional):";
        this.labelPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxPassword
        //
        this.textBoxPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxPassword.Location = new System.Drawing.Point(182, 125);
        this.textBoxPassword.Name = "textBoxPassword";
        this.textBoxPassword.Size = new System.Drawing.Size(304, 23);
        this.textBoxPassword.TabIndex = 7;
        this.textBoxPassword.UseSystemPasswordChar = true;
        //
        // labelNote
        //
        this.labelNote.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelNote.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelNote.Location = new System.Drawing.Point(14, 158);
        this.labelNote.Name = "labelNote";
        this.labelNote.Size = new System.Drawing.Size(472, 58);
        this.labelNote.TabIndex = 8;
        this.labelNote.Text = "Empty password = a random one is generated (shown after creation and stored in the vault).";
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonGenerate);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Location = new System.Drawing.Point(14, 216);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.Size = new System.Drawing.Size(472, 44);
        this.flowButtons.TabIndex = 9;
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
        //
        // X509KeyGenForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(500, 256);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "X509KeyGenForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "New X.509 certificate";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.numericUpDownYears)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelCommonName;
    private System.Windows.Forms.TextBox textBoxCommonName;
    private System.Windows.Forms.Label labelKeyType;
    private System.Windows.Forms.ComboBox comboBoxKeyType;
    private System.Windows.Forms.Label labelYears;
    private System.Windows.Forms.NumericUpDown numericUpDownYears;
    private System.Windows.Forms.Label labelPassword;
    private System.Windows.Forms.TextBox textBoxPassword;
    private System.Windows.Forms.Label labelNote;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonGenerate;
    private System.Windows.Forms.Button buttonCancel;
}