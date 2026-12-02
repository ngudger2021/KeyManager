namespace KeyManager.App;

partial class SecretGenForm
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
        this.labelKind = new System.Windows.Forms.Label();
        this.comboBoxKind = new System.Windows.Forms.ComboBox();
        this.labelValue = new System.Windows.Forms.Label();
        this.textBoxValue = new System.Windows.Forms.TextBox();
        this.labelName = new System.Windows.Forms.Label();
        this.textBoxName = new System.Windows.Forms.TextBox();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonGenerate = new System.Windows.Forms.Button();
        this.buttonRegenerate = new System.Windows.Forms.Button();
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
        this.tableLayoutMain.Controls.Add(this.labelKind, 0, 0);
        this.tableLayoutMain.Controls.Add(this.comboBoxKind, 1, 0);
        this.tableLayoutMain.Controls.Add(this.labelValue, 0, 1);
        this.tableLayoutMain.Controls.Add(this.textBoxValue, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelName, 0, 2);
        this.tableLayoutMain.Controls.Add(this.textBoxName, 1, 2);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 3);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 6);
        this.tableLayoutMain.RowCount = 4;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 2);
        this.tableLayoutMain.Size = new System.Drawing.Size(520, 194);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelKind
        //
        this.labelKind.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelKind.Location = new System.Drawing.Point(14, 14);
        this.labelKind.Name = "labelKind";
        this.labelKind.Size = new System.Drawing.Size(148, 36);
        this.labelKind.TabIndex = 0;
        this.labelKind.Text = "Kind:";
        this.labelKind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // comboBoxKind
        //
        this.comboBoxKind.Dock = System.Windows.Forms.DockStyle.Fill;
        this.comboBoxKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboBoxKind.Location = new System.Drawing.Point(162, 17);
        this.comboBoxKind.Name = "comboBoxKind";
        this.comboBoxKind.Size = new System.Drawing.Size(344, 23);
        this.comboBoxKind.TabIndex = 1;
        //
        // labelValue
        //
        this.labelValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelValue.Location = new System.Drawing.Point(14, 50);
        this.labelValue.Name = "labelValue";
        this.labelValue.Size = new System.Drawing.Size(148, 64);
        this.labelValue.TabIndex = 2;
        this.labelValue.Text = "Value:";
        this.labelValue.TextAlign = System.Drawing.ContentAlignment.TopLeft;
        this.labelValue.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        //
        // textBoxValue
        //
        this.textBoxValue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxValue.Location = new System.Drawing.Point(162, 53);
        this.textBoxValue.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        this.textBoxValue.Multiline = true;
        this.textBoxValue.Name = "textBoxValue";
        this.textBoxValue.ReadOnly = true;
        this.textBoxValue.Size = new System.Drawing.Size(344, 58);
        this.textBoxValue.TabIndex = 3;
        this.textBoxValue.WordWrap = false;
        //
        // labelName
        //
        this.labelName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelName.Location = new System.Drawing.Point(14, 114);
        this.labelName.Name = "labelName";
        this.labelName.Size = new System.Drawing.Size(148, 36);
        this.labelName.TabIndex = 4;
        this.labelName.Text = "Name (optional):";
        this.labelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxName
        //
        this.textBoxName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxName.Location = new System.Drawing.Point(162, 117);
        this.textBoxName.Name = "textBoxName";
        this.textBoxName.Size = new System.Drawing.Size(344, 23);
        this.textBoxName.TabIndex = 5;
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonGenerate);
        this.flowButtons.Controls.Add(this.buttonRegenerate);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Location = new System.Drawing.Point(14, 150);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.Size = new System.Drawing.Size(492, 38);
        this.flowButtons.TabIndex = 6;
        this.flowButtons.WrapContents = false;
        //
        // buttonGenerate
        //
        this.buttonGenerate.Location = new System.Drawing.Point(388, 0);
        this.buttonGenerate.Name = "buttonGenerate";
        this.buttonGenerate.Size = new System.Drawing.Size(104, 30);
        this.buttonGenerate.TabIndex = 0;
        this.buttonGenerate.Text = "Save to vault";
        this.buttonGenerate.UseVisualStyleBackColor = true;
        //
        // buttonRegenerate
        //
        this.buttonRegenerate.Location = new System.Drawing.Point(288, 0);
        this.buttonRegenerate.Name = "buttonRegenerate";
        this.buttonRegenerate.Size = new System.Drawing.Size(94, 30);
        this.buttonRegenerate.TabIndex = 1;
        this.buttonRegenerate.Text = "Regenerate";
        this.buttonRegenerate.UseVisualStyleBackColor = true;
        //
        // buttonCancel
        //
        this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.buttonCancel.Location = new System.Drawing.Point(194, 0);
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new System.Drawing.Size(88, 30);
        this.buttonCancel.TabIndex = 2;
        this.buttonCancel.Text = "Close";
        this.buttonCancel.UseVisualStyleBackColor = true;
        //
        // SecretGenForm
        //
        this.AcceptButton = this.buttonGenerate;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(520, 194);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SecretGenForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Generate one-off secret";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelKind;
    private System.Windows.Forms.ComboBox comboBoxKind;
    private System.Windows.Forms.Label labelValue;
    private System.Windows.Forms.TextBox textBoxValue;
    private System.Windows.Forms.Label labelName;
    private System.Windows.Forms.TextBox textBoxName;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonGenerate;
    private System.Windows.Forms.Button buttonRegenerate;
    private System.Windows.Forms.Button buttonCancel;
}