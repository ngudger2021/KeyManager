namespace KeyManager.App;

partial class SshKeyGenForm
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
        this.labelAlgorithm = new System.Windows.Forms.Label();
        this.comboBoxAlgorithm = new System.Windows.Forms.ComboBox();
        this.labelComment = new System.Windows.Forms.Label();
        this.textBoxComment = new System.Windows.Forms.TextBox();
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
        this.tableLayoutMain.Controls.Add(this.labelAlgorithm, 0, 0);
        this.tableLayoutMain.Controls.Add(this.comboBoxAlgorithm, 1, 0);
        this.tableLayoutMain.Controls.Add(this.labelComment, 0, 1);
        this.tableLayoutMain.Controls.Add(this.textBoxComment, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelNote, 0, 2);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 3);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 6);
        this.tableLayoutMain.RowCount = 4;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.SetColumnSpan(this.labelNote, 2);
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 2);
        this.tableLayoutMain.Size = new System.Drawing.Size(500, 192);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelAlgorithm
        //
        this.labelAlgorithm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelAlgorithm.Location = new System.Drawing.Point(14, 14);
        this.labelAlgorithm.Name = "labelAlgorithm";
        this.labelAlgorithm.Size = new System.Drawing.Size(148, 36);
        this.labelAlgorithm.TabIndex = 0;
        this.labelAlgorithm.Text = "Algorithm:";
        this.labelAlgorithm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // comboBoxAlgorithm
        //
        this.comboBoxAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboBoxAlgorithm.Location = new System.Drawing.Point(162, 17);
        this.comboBoxAlgorithm.Name = "comboBoxAlgorithm";
        this.comboBoxAlgorithm.Size = new System.Drawing.Size(220, 23);
        this.comboBoxAlgorithm.TabIndex = 1;
        //
        // labelComment
        //
        this.labelComment.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelComment.Location = new System.Drawing.Point(14, 50);
        this.labelComment.Name = "labelComment";
        this.labelComment.Size = new System.Drawing.Size(148, 36);
        this.labelComment.TabIndex = 2;
        this.labelComment.Text = "Comment (like me@host):";
        this.labelComment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxComment
        //
        this.textBoxComment.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxComment.Location = new System.Drawing.Point(162, 53);
        this.textBoxComment.Name = "textBoxComment";
        this.textBoxComment.Size = new System.Drawing.Size(324, 23);
        this.textBoxComment.TabIndex = 3;
        //
        // labelNote
        //
        this.labelNote.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelNote.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelNote.Location = new System.Drawing.Point(14, 86);
        this.labelNote.Name = "labelNote";
        this.labelNote.Size = new System.Drawing.Size(472, 66);
        this.labelNote.TabIndex = 4;
        this.labelNote.Text = "Generates a genuine OpenSSH-format key (openssh-key-v1). The public key can be pasted straight into authorized_keys.";
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonGenerate);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Location = new System.Drawing.Point(14, 152);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.Size = new System.Drawing.Size(472, 44);
        this.flowButtons.TabIndex = 5;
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
        // SshKeyGenForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(500, 192);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SshKeyGenForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "New SSH key";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelAlgorithm;
    private System.Windows.Forms.ComboBox comboBoxAlgorithm;
    private System.Windows.Forms.Label labelComment;
    private System.Windows.Forms.TextBox textBoxComment;
    private System.Windows.Forms.Label labelNote;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonGenerate;
    private System.Windows.Forms.Button buttonCancel;
}