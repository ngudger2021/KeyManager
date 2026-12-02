namespace KeyManager.App;

partial class RecipientPickForm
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
        this.labelHeader = new System.Windows.Forms.Label();
        this.checkedListBoxKeys = new System.Windows.Forms.CheckedListBox();
        this.tableBottom = new System.Windows.Forms.TableLayoutPanel();
        this.checkBoxArmor = new System.Windows.Forms.CheckBox();
        this.buttonOk = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableBottom.SuspendLayout();
        this.SuspendLayout();
        //
        // labelHeader
        //
        this.labelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.labelHeader.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelHeader.Location = new System.Drawing.Point(0, 0);
        this.labelHeader.Name = "labelHeader";
        this.labelHeader.Padding = new System.Windows.Forms.Padding(14, 8, 8, 4);
        this.labelHeader.Size = new System.Drawing.Size(640, 36);
        this.labelHeader.TabIndex = 0;
        this.labelHeader.Text = "Encrypt to which key(s)?";
        //
        // checkedListBoxKeys
        //
        this.checkedListBoxKeys.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.checkedListBoxKeys.CheckOnClick = true;
        this.checkedListBoxKeys.Dock = System.Windows.Forms.DockStyle.Fill;
        this.checkedListBoxKeys.Location = new System.Drawing.Point(8, 36);
        this.checkedListBoxKeys.Name = "checkedListBoxKeys";
        this.checkedListBoxKeys.Size = new System.Drawing.Size(624, 336);
        this.checkedListBoxKeys.TabIndex = 1;
        //
        // tableBottom
        //
        this.tableBottom.ColumnCount = 3;
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
        this.tableBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
        this.tableBottom.Controls.Add(this.checkBoxArmor, 0, 0);
        this.tableBottom.Controls.Add(this.buttonOk, 1, 0);
        this.tableBottom.Controls.Add(this.buttonCancel, 2, 0);
        this.tableBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.tableBottom.Location = new System.Drawing.Point(8, 380);
        this.tableBottom.Name = "tableBottom";
        this.tableBottom.Padding = new System.Windows.Forms.Padding(0, 6, 0, 8);
        this.tableBottom.RowCount = 1;
        this.tableBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableBottom.Size = new System.Drawing.Size(624, 44);
        this.tableBottom.TabIndex = 2;
        //
        // checkBoxArmor
        //
        this.checkBoxArmor.AutoSize = true;
        this.checkBoxArmor.Checked = true;
        this.checkBoxArmor.CheckState = System.Windows.Forms.CheckState.Checked;
        this.checkBoxArmor.Dock = System.Windows.Forms.DockStyle.Fill;
        this.checkBoxArmor.Location = new System.Drawing.Point(3, 9);
        this.checkBoxArmor.Name = "checkBoxArmor";
        this.checkBoxArmor.Size = new System.Drawing.Size(394, 31);
        this.checkBoxArmor.TabIndex = 0;
        this.checkBoxArmor.Text = "ASCII-armor output (.asc text instead of binary)";
        this.checkBoxArmor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.checkBoxArmor.UseVisualStyleBackColor = true;
        //
        // buttonOk
        //
        this.buttonOk.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonOk.Location = new System.Drawing.Point(402, 9);
        this.buttonOk.Name = "buttonOk";
        this.buttonOk.Size = new System.Drawing.Size(98, 30);
        this.buttonOk.TabIndex = 1;
        this.buttonOk.Text = "Encrypt";
        this.buttonOk.UseVisualStyleBackColor = true;
        this.buttonOk.Click += new System.EventHandler(this.OnOk);
        //
        // buttonCancel
        //
        this.buttonCancel.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.buttonCancel.Location = new System.Drawing.Point(506, 9);
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new System.Drawing.Size(88, 30);
        this.buttonCancel.TabIndex = 2;
        this.buttonCancel.Text = "Cancel";
        this.buttonCancel.UseVisualStyleBackColor = true;
        //
        // RecipientPickForm
        //
        this.AcceptButton = this.buttonOk;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.buttonCancel;
        this.ClientSize = new System.Drawing.Size(640, 432);
        this.Controls.Add(this.checkedListBoxKeys);
        this.Controls.Add(this.labelHeader);
        this.Controls.Add(this.tableBottom);
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "RecipientPickForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Choose PGP keys";
        this.tableBottom.ResumeLayout(false);
        this.tableBottom.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Label labelHeader;
    private System.Windows.Forms.CheckedListBox checkedListBoxKeys;
    private System.Windows.Forms.TableLayoutPanel tableBottom;
    private System.Windows.Forms.CheckBox checkBoxArmor;
    private System.Windows.Forms.Button buttonOk;
    private System.Windows.Forms.Button buttonCancel;
}