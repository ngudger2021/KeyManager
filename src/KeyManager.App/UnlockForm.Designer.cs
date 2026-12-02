namespace KeyManager.App;

partial class UnlockForm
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
        this.panelBrand = new System.Windows.Forms.Panel();
        this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
        this.labelBrand = new System.Windows.Forms.Label();
        this.labelTagline = new System.Windows.Forms.Label();
        this.tableLayoutMain = new System.Windows.Forms.TableLayoutPanel();
        this.labelInfo = new System.Windows.Forms.Label();
        this.labelPassword = new System.Windows.Forms.Label();
        this.textBoxPassword = new System.Windows.Forms.TextBox();
        this.panelStrength = new System.Windows.Forms.Panel();
        this.strengthBar = new KeyManager.App.StrengthBar();
        this.labelStrength = new System.Windows.Forms.Label();
        this.labelConfirm = new System.Windows.Forms.Label();
        this.textBoxConfirm = new System.Windows.Forms.TextBox();
        this.checkBoxShow = new System.Windows.Forms.CheckBox();
        this.labelHint = new System.Windows.Forms.Label();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonGo = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.panelBrand.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
        this.tableLayoutMain.SuspendLayout();
        this.panelStrength.SuspendLayout();
        this.flowButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // panelBrand
        //
        this.panelBrand.BackColor = System.Drawing.Color.FromArgb(38, 39, 44);
        this.panelBrand.Controls.Add(this.labelTagline);
        this.panelBrand.Controls.Add(this.labelBrand);
        this.panelBrand.Controls.Add(this.pictureBoxLogo);
        this.panelBrand.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelBrand.Location = new System.Drawing.Point(0, 0);
        this.panelBrand.Name = "panelBrand";
        this.panelBrand.Size = new System.Drawing.Size(480, 88);
        this.panelBrand.TabIndex = 1;
        //
        // pictureBoxLogo
        //
        this.pictureBoxLogo.Location = new System.Drawing.Point(24, 20);
        this.pictureBoxLogo.Name = "pictureBoxLogo";
        this.pictureBoxLogo.Size = new System.Drawing.Size(48, 48);
        this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBoxLogo.TabIndex = 0;
        this.pictureBoxLogo.TabStop = false;
        //
        // labelBrand
        //
        this.labelBrand.AutoSize = true;
        this.labelBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
        this.labelBrand.Location = new System.Drawing.Point(84, 18);
        this.labelBrand.Name = "labelBrand";
        this.labelBrand.Size = new System.Drawing.Size(120, 28);
        this.labelBrand.TabIndex = 1;
        this.labelBrand.Text = "KeyManager";
        //
        // labelTagline
        //
        this.labelTagline.AutoSize = true;
        this.labelTagline.UseMnemonic = false;
        this.labelTagline.ForeColor = System.Drawing.Color.FromArgb(152, 155, 164);
        this.labelTagline.Location = new System.Drawing.Point(86, 48);
        this.labelTagline.Name = "labelTagline";
        this.labelTagline.Size = new System.Drawing.Size(200, 15);
        this.labelTagline.TabIndex = 2;
        this.labelTagline.Text = "Encrypted vault for keys & secrets";
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 1;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelInfo, 0, 0);
        this.tableLayoutMain.Controls.Add(this.labelPassword, 0, 1);
        this.tableLayoutMain.Controls.Add(this.textBoxPassword, 0, 2);
        this.tableLayoutMain.Controls.Add(this.panelStrength, 0, 3);
        this.tableLayoutMain.Controls.Add(this.labelConfirm, 0, 4);
        this.tableLayoutMain.Controls.Add(this.textBoxConfirm, 0, 5);
        this.tableLayoutMain.Controls.Add(this.checkBoxShow, 0, 6);
        this.tableLayoutMain.Controls.Add(this.labelHint, 0, 7);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 8);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Location = new System.Drawing.Point(0, 88);
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(24, 16, 24, 8);
        this.tableLayoutMain.RowCount = 9;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
        this.tableLayoutMain.Size = new System.Drawing.Size(480, 312);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelInfo
        //
        this.labelInfo.AutoEllipsis = true;
        this.labelInfo.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelInfo.ForeColor = System.Drawing.Color.FromArgb(152, 155, 164);
        this.labelInfo.Name = "labelInfo";
        this.labelInfo.TabIndex = 0;
        this.labelInfo.Text = "No vault was found at:";
        //
        // labelPassword
        //
        this.labelPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelPassword.Name = "labelPassword";
        this.labelPassword.TabIndex = 1;
        this.labelPassword.Text = "Master password";
        this.labelPassword.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        //
        // textBoxPassword
        //
        this.textBoxPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.textBoxPassword.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.textBoxPassword.Name = "textBoxPassword";
        this.textBoxPassword.TabIndex = 2;
        this.textBoxPassword.UseSystemPasswordChar = true;
        this.textBoxPassword.TextChanged += new System.EventHandler(this.OnPasswordChanged);
        //
        // panelStrength
        //
        this.panelStrength.Controls.Add(this.strengthBar);
        this.panelStrength.Controls.Add(this.labelStrength);
        this.panelStrength.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelStrength.Margin = new System.Windows.Forms.Padding(0);
        this.panelStrength.Name = "panelStrength";
        this.panelStrength.TabIndex = 3;
        //
        // strengthBar
        //
        this.strengthBar.Location = new System.Drawing.Point(0, 9);
        this.strengthBar.Name = "strengthBar";
        this.strengthBar.Size = new System.Drawing.Size(330, 6);
        this.strengthBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.strengthBar.TabIndex = 0;
        //
        // labelStrength
        //
        this.labelStrength.Dock = System.Windows.Forms.DockStyle.Right;
        this.labelStrength.ForeColor = System.Drawing.Color.FromArgb(152, 155, 164);
        this.labelStrength.Name = "labelStrength";
        this.labelStrength.Size = new System.Drawing.Size(100, 26);
        this.labelStrength.TabIndex = 1;
        this.labelStrength.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // labelConfirm
        //
        this.labelConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelConfirm.Name = "labelConfirm";
        this.labelConfirm.TabIndex = 4;
        this.labelConfirm.Text = "Confirm password";
        this.labelConfirm.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        //
        // textBoxConfirm
        //
        this.textBoxConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxConfirm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.textBoxConfirm.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.textBoxConfirm.Name = "textBoxConfirm";
        this.textBoxConfirm.TabIndex = 5;
        this.textBoxConfirm.UseSystemPasswordChar = true;
        //
        // checkBoxShow
        //
        this.checkBoxShow.AutoSize = true;
        this.checkBoxShow.Name = "checkBoxShow";
        this.checkBoxShow.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this.checkBoxShow.TabIndex = 6;
        this.checkBoxShow.Text = "Show password";
        this.checkBoxShow.UseVisualStyleBackColor = true;
        this.checkBoxShow.CheckedChanged += new System.EventHandler(this.OnShowChanged);
        //
        // labelHint
        //
        this.labelHint.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelHint.ForeColor = System.Drawing.Color.FromArgb(235, 176, 64);
        this.labelHint.Name = "labelHint";
        this.labelHint.TabIndex = 7;
        this.labelHint.Text = "There is no password recovery. If the master password is lost, the vault contents are unrecoverable.";
        //
        // flowButtons
        //
        this.flowButtons.Controls.Add(this.buttonGo);
        this.flowButtons.Controls.Add(this.buttonCancel);
        this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flowButtons.Margin = new System.Windows.Forms.Padding(0);
        this.flowButtons.Name = "flowButtons";
        this.flowButtons.TabIndex = 8;
        this.flowButtons.WrapContents = false;
        //
        // buttonGo
        //
        this.buttonGo.Name = "buttonGo";
        this.buttonGo.Size = new System.Drawing.Size(120, 34);
        this.buttonGo.TabIndex = 0;
        this.buttonGo.Text = "Create vault";
        this.buttonGo.UseVisualStyleBackColor = true;
        this.buttonGo.Click += new System.EventHandler(this.OnGo);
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
        // UnlockForm
        //
        this.AcceptButton = this.buttonGo;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.buttonCancel;
        this.ClientSize = new System.Drawing.Size(480, 400);
        this.Controls.Add(this.tableLayoutMain);
        this.Controls.Add(this.panelBrand);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "UnlockForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "KeyManager — Create Vault";
        this.panelBrand.ResumeLayout(false);
        this.panelBrand.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.panelStrength.ResumeLayout(false);
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelBrand;
    private System.Windows.Forms.PictureBox pictureBoxLogo;
    private System.Windows.Forms.Label labelBrand;
    private System.Windows.Forms.Label labelTagline;
    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelInfo;
    private System.Windows.Forms.Label labelPassword;
    private System.Windows.Forms.TextBox textBoxPassword;
    private System.Windows.Forms.Panel panelStrength;
    private KeyManager.App.StrengthBar strengthBar;
    private System.Windows.Forms.Label labelStrength;
    private System.Windows.Forms.Label labelConfirm;
    private System.Windows.Forms.TextBox textBoxConfirm;
    private System.Windows.Forms.CheckBox checkBoxShow;
    private System.Windows.Forms.Label labelHint;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonGo;
    private System.Windows.Forms.Button buttonCancel;
}
