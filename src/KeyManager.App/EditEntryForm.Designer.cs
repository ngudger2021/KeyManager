namespace KeyManager.App;

partial class EditEntryForm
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
        this.labelComment = new System.Windows.Forms.Label();
        this.textBoxComment = new System.Windows.Forms.TextBox();
        this.labelExpires = new System.Windows.Forms.Label();
        this.flowExpiry = new System.Windows.Forms.FlowLayoutPanel();
        this.checkBoxExpires = new System.Windows.Forms.CheckBox();
        this.dateTimePickerExpires = new System.Windows.Forms.DateTimePicker();
        this.labelNotes = new System.Windows.Forms.Label();
        this.textBoxNotes = new System.Windows.Forms.TextBox();
        this.checkBoxFavorite = new System.Windows.Forms.CheckBox();
        this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.buttonSave = new System.Windows.Forms.Button();
        this.buttonCancel = new System.Windows.Forms.Button();
        this.tableLayoutMain.SuspendLayout();
        this.flowExpiry.SuspendLayout();
        this.flowButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // tableLayoutMain
        //
        this.tableLayoutMain.ColumnCount = 2;
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
        this.tableLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.Controls.Add(this.labelName, 0, 0);
        this.tableLayoutMain.Controls.Add(this.textBoxName, 1, 0);
        this.tableLayoutMain.Controls.Add(this.labelComment, 0, 1);
        this.tableLayoutMain.Controls.Add(this.textBoxComment, 1, 1);
        this.tableLayoutMain.Controls.Add(this.labelExpires, 0, 2);
        this.tableLayoutMain.Controls.Add(this.flowExpiry, 1, 2);
        this.tableLayoutMain.Controls.Add(this.labelNotes, 0, 3);
        this.tableLayoutMain.Controls.Add(this.textBoxNotes, 1, 3);
        this.tableLayoutMain.Controls.Add(this.checkBoxFavorite, 1, 4);
        this.tableLayoutMain.Controls.Add(this.flowButtons, 0, 5);
        this.tableLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tableLayoutMain.Name = "tableLayoutMain";
        this.tableLayoutMain.Padding = new System.Windows.Forms.Padding(20, 20, 20, 8);
        this.tableLayoutMain.RowCount = 6;
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tableLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
        this.tableLayoutMain.SetColumnSpan(this.flowButtons, 2);
        this.tableLayoutMain.TabIndex = 0;
        //
        // labelName
        //
        this.labelName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelName.Name = "labelName";
        this.labelName.Text = "Name";
        this.labelName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxName
        //
        this.textBoxName.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxName.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
        this.textBoxName.Name = "textBoxName";
        this.textBoxName.TabIndex = 0;
        //
        // labelComment
        //
        this.labelComment.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelComment.Name = "labelComment";
        this.labelComment.Text = "Comment";
        this.labelComment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // textBoxComment
        //
        this.textBoxComment.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxComment.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
        this.textBoxComment.Name = "textBoxComment";
        this.textBoxComment.TabIndex = 1;
        //
        // labelExpires
        //
        this.labelExpires.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelExpires.Name = "labelExpires";
        this.labelExpires.Text = "Expiry";
        this.labelExpires.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // flowExpiry
        //
        this.flowExpiry.Controls.Add(this.checkBoxExpires);
        this.flowExpiry.Controls.Add(this.dateTimePickerExpires);
        this.flowExpiry.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowExpiry.Margin = new System.Windows.Forms.Padding(0);
        this.flowExpiry.Name = "flowExpiry";
        this.flowExpiry.TabIndex = 2;
        this.flowExpiry.WrapContents = false;
        //
        // checkBoxExpires
        //
        this.checkBoxExpires.AutoSize = true;
        this.checkBoxExpires.Margin = new System.Windows.Forms.Padding(3, 9, 12, 3);
        this.checkBoxExpires.Name = "checkBoxExpires";
        this.checkBoxExpires.TabIndex = 0;
        this.checkBoxExpires.Text = "Expires on";
        this.checkBoxExpires.UseVisualStyleBackColor = true;
        this.checkBoxExpires.CheckedChanged += new System.EventHandler(this.OnExpiresChanged);
        //
        // dateTimePickerExpires
        //
        this.dateTimePickerExpires.Enabled = false;
        this.dateTimePickerExpires.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dateTimePickerExpires.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        this.dateTimePickerExpires.Name = "dateTimePickerExpires";
        this.dateTimePickerExpires.Size = new System.Drawing.Size(140, 23);
        this.dateTimePickerExpires.TabIndex = 1;
        //
        // labelNotes
        //
        this.labelNotes.Dock = System.Windows.Forms.DockStyle.Fill;
        this.labelNotes.Name = "labelNotes";
        this.labelNotes.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
        this.labelNotes.Text = "Notes";
        //
        // textBoxNotes
        //
        this.textBoxNotes.AcceptsReturn = true;
        this.textBoxNotes.Dock = System.Windows.Forms.DockStyle.Fill;
        this.textBoxNotes.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
        this.textBoxNotes.Multiline = true;
        this.textBoxNotes.Name = "textBoxNotes";
        this.textBoxNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.textBoxNotes.TabIndex = 3;
        //
        // checkBoxFavorite
        //
        this.checkBoxFavorite.AutoSize = true;
        this.checkBoxFavorite.Name = "checkBoxFavorite";
        this.checkBoxFavorite.TabIndex = 4;
        this.checkBoxFavorite.Text = "Pin to top as a favorite";
        this.checkBoxFavorite.UseVisualStyleBackColor = true;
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
        // EditEntryForm
        //
        this.AcceptButton = this.buttonSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.buttonCancel;
        this.ClientSize = new System.Drawing.Size(520, 360);
        this.Controls.Add(this.tableLayoutMain);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "EditEntryForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Edit properties";
        this.tableLayoutMain.ResumeLayout(false);
        this.tableLayoutMain.PerformLayout();
        this.flowExpiry.ResumeLayout(false);
        this.flowExpiry.PerformLayout();
        this.flowButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutMain;
    private System.Windows.Forms.Label labelName;
    private System.Windows.Forms.TextBox textBoxName;
    private System.Windows.Forms.Label labelComment;
    private System.Windows.Forms.TextBox textBoxComment;
    private System.Windows.Forms.Label labelExpires;
    private System.Windows.Forms.FlowLayoutPanel flowExpiry;
    private System.Windows.Forms.CheckBox checkBoxExpires;
    private System.Windows.Forms.DateTimePicker dateTimePickerExpires;
    private System.Windows.Forms.Label labelNotes;
    private System.Windows.Forms.TextBox textBoxNotes;
    private System.Windows.Forms.CheckBox checkBoxFavorite;
    private System.Windows.Forms.FlowLayoutPanel flowButtons;
    private System.Windows.Forms.Button buttonSave;
    private System.Windows.Forms.Button buttonCancel;
}
