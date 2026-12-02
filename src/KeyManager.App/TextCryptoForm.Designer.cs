namespace KeyManager.App;

partial class TextCryptoForm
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
        this.panelTop = new System.Windows.Forms.Panel();
        this.labelTarget = new System.Windows.Forms.Label();
        this.comboBoxTarget = new System.Windows.Forms.ComboBox();
        this.buttonGo = new System.Windows.Forms.Button();
        this.labelNoKeys = new System.Windows.Forms.Label();
        this.splitContainerMain = new System.Windows.Forms.SplitContainer();
        this.panelInput = new System.Windows.Forms.Panel();
        this.labelInputTop = new System.Windows.Forms.Label();
        this.textBoxInput = new System.Windows.Forms.TextBox();
        this.panelOutput = new System.Windows.Forms.Panel();
        this.labelOutputTop = new System.Windows.Forms.Label();
        this.textBoxOutput = new System.Windows.Forms.TextBox();
        this.panelBottom = new System.Windows.Forms.Panel();
        this.buttonCopyResult = new System.Windows.Forms.Button();
        this.buttonSaveResult = new System.Windows.Forms.Button();
        this.buttonLoadInput = new System.Windows.Forms.Button();
        this.buttonClear = new System.Windows.Forms.Button();
        this.panelTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
        this.splitContainerMain.Panel1.SuspendLayout();
        this.splitContainerMain.Panel2.SuspendLayout();
        this.splitContainerMain.SuspendLayout();
        this.panelInput.SuspendLayout();
        this.panelOutput.SuspendLayout();
        this.panelBottom.SuspendLayout();
        this.SuspendLayout();
        //
        // panelTop
        //
        this.panelTop.Controls.Add(this.labelTarget);
        this.panelTop.Controls.Add(this.comboBoxTarget);
        this.panelTop.Controls.Add(this.buttonGo);
        this.panelTop.Controls.Add(this.labelNoKeys);
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Location = new System.Drawing.Point(0, 0);
        this.panelTop.Name = "panelTop";
        this.panelTop.Padding = new System.Windows.Forms.Padding(10, 10, 10, 6);
        this.panelTop.Size = new System.Drawing.Size(920, 54);
        this.panelTop.TabIndex = 0;
        //
        // labelTarget
        //
        this.labelTarget.AutoSize = true;
        this.labelTarget.Location = new System.Drawing.Point(13, 17);
        this.labelTarget.Name = "labelTarget";
        this.labelTarget.Size = new System.Drawing.Size(65, 15);
        this.labelTarget.TabIndex = 0;
        this.labelTarget.Text = "Encrypt to:";
        //
        // comboBoxTarget
        //
        this.comboBoxTarget.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboBoxTarget.Location = new System.Drawing.Point(90, 13);
        this.comboBoxTarget.Name = "comboBoxTarget";
        this.comboBoxTarget.Size = new System.Drawing.Size(460, 23);
        this.comboBoxTarget.TabIndex = 1;
        //
        // buttonGo
        //
        this.buttonGo.Location = new System.Drawing.Point(564, 10);
        this.buttonGo.Name = "buttonGo";
        this.buttonGo.Size = new System.Drawing.Size(110, 28);
        this.buttonGo.TabIndex = 2;
        this.buttonGo.Text = "Encrypt text";
        this.buttonGo.UseVisualStyleBackColor = true;
        //
        // labelNoKeys
        //
        this.labelNoKeys.AutoSize = true;
        this.labelNoKeys.ForeColor = System.Drawing.Color.FromArgb(203, 74, 80);
        this.labelNoKeys.Location = new System.Drawing.Point(690, 17);
        this.labelNoKeys.Name = "labelNoKeys";
        this.labelNoKeys.Size = new System.Drawing.Size(190, 15);
        this.labelNoKeys.TabIndex = 3;
        this.labelNoKeys.Text = "(no PGP keys in the vault)";
        this.labelNoKeys.Visible = false;
        //
        // splitContainerMain
        //
        this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainerMain.Location = new System.Drawing.Point(0, 54);
        this.splitContainerMain.Name = "splitContainerMain";
        this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
        //
        // splitContainerMain.Panel1
        //
        this.splitContainerMain.Panel1.Controls.Add(this.panelInput);
        this.splitContainerMain.Panel1MinSize = 80;
        //
        // splitContainerMain.Panel2
        //
        this.splitContainerMain.Panel2.Controls.Add(this.panelOutput);
        this.splitContainerMain.Panel2MinSize = 80;
        this.splitContainerMain.Size = new System.Drawing.Size(920, 534);
        this.splitContainerMain.SplitterDistance = 258;
        this.splitContainerMain.SplitterWidth = 6;
        this.splitContainerMain.TabIndex = 1;
        //
        // panelInput
        //
        this.panelInput.Controls.Add(this.textBoxInput);
        this.panelInput.Controls.Add(this.labelInputTop);
        this.panelInput.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelInput.Location = new System.Drawing.Point(0, 0);
        this.panelInput.Name = "panelInput";
        this.panelInput.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
        this.panelInput.Size = new System.Drawing.Size(920, 258);
        this.panelInput.TabIndex = 0;
        //
        // labelInputTop
        //
        this.labelInputTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.labelInputTop.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelInputTop.Location = new System.Drawing.Point(10, 6);
        this.labelInputTop.Name = "labelInputTop";
        this.labelInputTop.Size = new System.Drawing.Size(900, 22);
        this.labelInputTop.TabIndex = 0;
        this.labelInputTop.Text = "Input (paste text, an armored message, or a clear-signed message for verification)";
        //
        // textBoxInput
        //
        this.textBoxInput.AcceptsReturn = true;
        this.textBoxInput.AcceptsTab = true;
        this.textBoxInput.BackColor = System.Drawing.Color.FromArgb(48, 48, 54);
        this.textBoxInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.textBoxInput.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxInput.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
        this.textBoxInput.Location = new System.Drawing.Point(10, 28);
        this.textBoxInput.Multiline = true;
        this.textBoxInput.Name = "textBoxInput";
        this.textBoxInput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.textBoxInput.Size = new System.Drawing.Size(900, 222);
        this.textBoxInput.TabIndex = 1;
        this.textBoxInput.WordWrap = false;
        //
        // panelOutput
        //
        this.panelOutput.Controls.Add(this.textBoxOutput);
        this.panelOutput.Controls.Add(this.labelOutputTop);
        this.panelOutput.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelOutput.Location = new System.Drawing.Point(0, 0);
        this.panelOutput.Name = "panelOutput";
        this.panelOutput.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
        this.panelOutput.Size = new System.Drawing.Size(920, 270);
        this.panelOutput.TabIndex = 0;
        //
        // labelOutputTop
        //
        this.labelOutputTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.labelOutputTop.ForeColor = System.Drawing.Color.FromArgb(160, 160, 170);
        this.labelOutputTop.Location = new System.Drawing.Point(10, 6);
        this.labelOutputTop.Name = "labelOutputTop";
        this.labelOutputTop.Size = new System.Drawing.Size(900, 22);
        this.labelOutputTop.TabIndex = 0;
        this.labelOutputTop.Text = "Result";
        //
        // textBoxOutput
        //
        this.textBoxOutput.BackColor = System.Drawing.Color.FromArgb(48, 48, 54);
        this.textBoxOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.textBoxOutput.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxOutput.ForeColor = System.Drawing.Color.FromArgb(235, 235, 240);
        this.textBoxOutput.Location = new System.Drawing.Point(10, 28);
        this.textBoxOutput.Multiline = true;
        this.textBoxOutput.Name = "textBoxOutput";
        this.textBoxOutput.ReadOnly = true;
        this.textBoxOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.textBoxOutput.Size = new System.Drawing.Size(900, 234);
        this.textBoxOutput.TabIndex = 1;
        this.textBoxOutput.WordWrap = false;
        //
        // panelBottom
        //
        this.panelBottom.Controls.Add(this.buttonCopyResult);
        this.panelBottom.Controls.Add(this.buttonSaveResult);
        this.panelBottom.Controls.Add(this.buttonLoadInput);
        this.panelBottom.Controls.Add(this.buttonClear);
        this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelBottom.Location = new System.Drawing.Point(0, 588);
        this.panelBottom.Name = "panelBottom";
        this.panelBottom.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
        this.panelBottom.Size = new System.Drawing.Size(920, 52);
        this.panelBottom.TabIndex = 2;
        //
        // buttonCopyResult
        //
        this.buttonCopyResult.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonCopyResult.Location = new System.Drawing.Point(806, 11);
        this.buttonCopyResult.Name = "buttonCopyResult";
        this.buttonCopyResult.Size = new System.Drawing.Size(104, 30);
        this.buttonCopyResult.TabIndex = 0;
        this.buttonCopyResult.Text = "Copy result";
        this.buttonCopyResult.UseVisualStyleBackColor = true;
        //
        // buttonSaveResult
        //
        this.buttonSaveResult.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonSaveResult.Location = new System.Drawing.Point(704, 11);
        this.buttonSaveResult.Name = "buttonSaveResult";
        this.buttonSaveResult.Size = new System.Drawing.Size(94, 30);
        this.buttonSaveResult.TabIndex = 1;
        this.buttonSaveResult.Text = "Save result…";
        this.buttonSaveResult.UseVisualStyleBackColor = true;
        //
        // buttonLoadInput
        //
        this.buttonLoadInput.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonLoadInput.Location = new System.Drawing.Point(602, 11);
        this.buttonLoadInput.Name = "buttonLoadInput";
        this.buttonLoadInput.Size = new System.Drawing.Size(94, 30);
        this.buttonLoadInput.TabIndex = 2;
        this.buttonLoadInput.Text = "Load input…";
        this.buttonLoadInput.UseVisualStyleBackColor = true;
        //
        // buttonClear
        //
        this.buttonClear.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this.buttonClear.Location = new System.Drawing.Point(510, 11);
        this.buttonClear.Name = "buttonClear";
        this.buttonClear.Size = new System.Drawing.Size(84, 30);
        this.buttonClear.TabIndex = 3;
        this.buttonClear.Text = "Clear";
        this.buttonClear.UseVisualStyleBackColor = true;
        //
        // TextCryptoForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(920, 640);
        this.Controls.Add(this.splitContainerMain);
        this.Controls.Add(this.panelBottom);
        this.Controls.Add(this.panelTop);
        this.MinimumSize = new System.Drawing.Size(700, 480);
        this.Name = "TextCryptoForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Encrypt text (PGP) — KeyManager";
        this.panelTop.ResumeLayout(false);
        this.panelTop.PerformLayout();
        this.splitContainerMain.Panel1.ResumeLayout(false);
        this.splitContainerMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
        this.splitContainerMain.ResumeLayout(false);
        this.panelInput.ResumeLayout(false);
        this.panelInput.PerformLayout();
        this.panelOutput.ResumeLayout(false);
        this.panelOutput.PerformLayout();
        this.panelBottom.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label labelTarget;
    private System.Windows.Forms.ComboBox comboBoxTarget;
    private System.Windows.Forms.Button buttonGo;
    private System.Windows.Forms.Label labelNoKeys;
    private System.Windows.Forms.SplitContainer splitContainerMain;
    private System.Windows.Forms.Panel panelInput;
    private System.Windows.Forms.Label labelInputTop;
    private System.Windows.Forms.TextBox textBoxInput;
    private System.Windows.Forms.Panel panelOutput;
    private System.Windows.Forms.Label labelOutputTop;
    private System.Windows.Forms.TextBox textBoxOutput;
    private System.Windows.Forms.Panel panelBottom;
    private System.Windows.Forms.Button buttonCopyResult;
    private System.Windows.Forms.Button buttonSaveResult;
    private System.Windows.Forms.Button buttonLoadInput;
    private System.Windows.Forms.Button buttonClear;
}