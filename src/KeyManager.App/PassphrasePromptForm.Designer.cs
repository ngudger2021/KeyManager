namespace KeyManager.App;

partial class PassphrasePromptForm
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
        this.labelPrompt = new System.Windows.Forms.Label();
        this.textBoxPassphrase = new System.Windows.Forms.TextBox();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonOk = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableLayoutMain.SuspendLayout();
        this.flowButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 1;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelPrompt, 0, 0);
        this.tableLayoutMain.Controls.Add(this.textBoxPassphrase, 0, 1);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 2);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Location = new System.Drawing.Point(0, 0);
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(14, 14, 14, 6);
        this.tableLayoutMain.RowCount = 3;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
        this.tableLayoutMain.Size = new System.Drawing.Size(462, 150);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelPrompt
        //
        this.labelPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelPrompt.Location = new System.Drawing.Point(14, 14);
        this.labelPrompt.Name = "labelPrompt";
        this.labelPrompt.Size = new System.Drawing.Size(434, 58);
        this.labelPrompt.TabIndex = 0;
        this.labelPrompt.Text = "Enter the key passphrase:";
        //
        // textBoxPassphrase
        //
        this.textBoxPassphrase.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxPassphrase.Location = new System.Drawing.Point(14, 75);
        this.textBoxPassphrase.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
        this.textBoxPassphrase.Name = "textBoxPassphrase";
        this.textBoxPassphrase.Size = new System.Drawing.Size(434, 23);
        this.textBoxPassphrase.TabIndex = 1;
        this.textBoxPassphrase.UseSystemPasswordChar = true;
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonOk);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Location = new System.Drawing.Point(14, 114);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.Size = new System.Drawing.Size(434, 46);
        this.flowButtons.TabIndex = 2;
        this.flowButtons.WrapContents = false;
        //
        // buttonOk
        //
        this.buttonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.buttonOk.Location = new System.Drawing.Point(340, 3);
        this.buttonOk.Name = "buttonOk";
        this.buttonOk.Size = new System.Drawing.Size(94, 30);
        this.buttonOk.TabIndex = 0;
        this.buttonOk.Text = "OK";
        this.buttonOk.UseVisualStyleBackColor = true;
        this.buttonOk.Click += new System.EventHandler(this.OnOk);
        //
        // buttonCancel
        //
        this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.buttonCancel.Location = new System.Drawing.Point(246, 3);
        this.buttonCancel.Name = "buttonCancel";
        this.buttonCancel.Size = new System.Drawing.Size(88, 30);
        this.buttonCancel.TabIndex = 1;
        this.buttonCancel.Text = "Cancel";
        this.buttonCancel.UseVisualStyleBackColor = true;
        //
        // PassphrasePromptForm
        //
        this.AcceptButton = this.buttonOk;
        this.CancelButton = this.buttonCancel;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(462, 150);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "PassphrasePromptForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Key passphrase";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelPrompt;
    private System.Windows.Forms.TextBox textBoxPassphrase;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonOk;
    private System.Windows.Forms.Button buttonCancel;
}