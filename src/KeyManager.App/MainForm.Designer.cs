namespace KeyManager.App;

partial class MainForm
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
        components = new System.ComponentModel.Container();
        menuStripMain = new MenuStrip();
        menuFile = new ToolStripMenuItem();
        menuFileNewVault = new ToolStripMenuItem();
        menuFileOpenVault = new ToolStripMenuItem();
        menuFileRecent = new ToolStripMenuItem();
        menuFileSep1 = new ToolStripSeparator();
        menuFileBackup = new ToolStripMenuItem();
        menuFileLock = new ToolStripMenuItem();
        menuFileChangePassword = new ToolStripMenuItem();
        menuFileSep2 = new ToolStripSeparator();
        menuFileSettings = new ToolStripMenuItem();
        menuFileSep3 = new ToolStripSeparator();
        menuFileExit = new ToolStripMenuItem();
        menuKeys = new ToolStripMenuItem();
        menuKeysNewPgp = new ToolStripMenuItem();
        menuKeysNewSsh = new ToolStripMenuItem();
        menuKeysNewX509 = new ToolStripMenuItem();
        menuKeysNewSecret = new ToolStripMenuItem();
        menuKeysSep1 = new ToolStripSeparator();
        menuKeysImport = new ToolStripMenuItem();
        menuKeysSep2 = new ToolStripSeparator();
        menuKeysEdit = new ToolStripMenuItem();
        menuKeysFavorite = new ToolStripMenuItem();
        menuKeysSep3 = new ToolStripSeparator();
        menuKeysCopy = new ToolStripMenuItem();
        menuKeysCopyFingerprint = new ToolStripMenuItem();
        menuKeysExportPublic = new ToolStripMenuItem();
        menuKeysExportPrivate = new ToolStripMenuItem();
        menuKeysSep4 = new ToolStripSeparator();
        menuKeysDelete = new ToolStripMenuItem();
        menuOperations = new ToolStripMenuItem();
        menuOperationsEncryptFile = new ToolStripMenuItem();
        menuOperationsDecryptFile = new ToolStripMenuItem();
        menuOperationsSep1 = new ToolStripSeparator();
        menuOperationsEncryptText = new ToolStripMenuItem();
        menuOperationsDecryptText = new ToolStripMenuItem();
        menuOperationsSignText = new ToolStripMenuItem();
        menuOperationsVerifyText = new ToolStripMenuItem();
        menuView = new ToolStripMenuItem();
        menuViewFind = new ToolStripMenuItem();
        menuViewRefresh = new ToolStripMenuItem();
        menuHelp = new ToolStripMenuItem();
        menuHelpAbout = new ToolStripMenuItem();
        toolStripMain = new ToolStrip();
        toolStripNew = new ToolStripDropDownButton();
        toolStripNewPgp = new ToolStripMenuItem();
        toolStripNewSsh = new ToolStripMenuItem();
        toolStripNewX509 = new ToolStripMenuItem();
        toolStripNewSecret = new ToolStripMenuItem();
        toolStripImport = new ToolStripButton();
        toolStripSep1 = new ToolStripSeparator();
        toolStripEncrypt = new ToolStripDropDownButton();
        toolStripEncryptFile = new ToolStripMenuItem();
        toolStripEncryptText = new ToolStripMenuItem();
        toolStripDecrypt = new ToolStripDropDownButton();
        toolStripDecryptFile = new ToolStripMenuItem();
        toolStripDecryptText = new ToolStripMenuItem();
        toolStripSignText = new ToolStripButton();
        toolStripVerifyText = new ToolStripButton();
        toolStripSettings = new ToolStripButton();
        toolStripLock = new ToolStripButton();
        splitContainerMain = new SplitContainer();
        panelList = new Panel();
        labelNoResults = new Label();
        listViewKeys = new ListView();
        columnHeaderKey = new ColumnHeader();
        columnHeaderType = new ColumnHeader();
        columnHeaderAlgorithm = new ColumnHeader();
        columnHeaderCreated = new ColumnHeader();
        columnHeaderExpires = new ColumnHeader();
        columnHeaderPrivate = new ColumnHeader();
        contextMenuKeys = new ContextMenuStrip(components);
        contextCopyPublic = new ToolStripMenuItem();
        contextCopyFingerprint = new ToolStripMenuItem();
        contextSep1 = new ToolStripSeparator();
        contextEdit = new ToolStripMenuItem();
        contextFavorite = new ToolStripMenuItem();
        contextSep2 = new ToolStripSeparator();
        contextExportPublic = new ToolStripMenuItem();
        contextExportPrivate = new ToolStripMenuItem();
        contextSep3 = new ToolStripSeparator();
        contextDelete = new ToolStripMenuItem();
        panelSearch = new Panel();
        textBoxSearch = new TextBox();
        panelDetails = new Panel();
        panelContent = new Panel();
        panelMaterial = new Panel();
        textBoxDetails = new TextBox();
        panelMaterialHeader = new Panel();
        labelMaterial = new Label();
        buttonReveal = new Button();
        tableProps = new TableLayoutPanel();
        flowActions = new FlowLayoutPanel();
        buttonCopyPublic = new Button();
        buttonExportPublic = new Button();
        buttonExportPrivate = new Button();
        panelHeader = new Panel();
        labelSubtitle = new Label();
        labelTitle = new Label();
        buttonDelete = new Button();
        buttonEdit = new Button();
        buttonStar = new Button();
        pictureBoxBadge = new PictureBox();
        panelEmpty = new Panel();
        flowEmptyButtons = new FlowLayoutPanel();
        buttonEmptyNew = new Button();
        buttonEmptyImport = new Button();
        labelEmptyText = new Label();
        labelEmptyTitle = new Label();
        pictureBoxEmpty = new PictureBox();
        panelNav = new Panel();
        listBoxNav = new ListBox();
        labelNavTitle = new Label();
        statusStripMain = new StatusStrip();
        toolStripStatusLabelStatus = new ToolStripStatusLabel();
        toolStripStatusLabelSpring = new ToolStripStatusLabel();
        toolStripStatusLabelExpiry = new ToolStripStatusLabel();
        toolStripStatusLabelCount = new ToolStripStatusLabel();
        toolStripStatusLabelVault = new ToolStripStatusLabel();
        timerIdle = new System.Windows.Forms.Timer(components);
        toolTipMain = new ToolTip(components);
        menuStripMain.SuspendLayout();
        toolStripMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainerMain).BeginInit();
        splitContainerMain.Panel1.SuspendLayout();
        splitContainerMain.Panel2.SuspendLayout();
        splitContainerMain.SuspendLayout();
        panelList.SuspendLayout();
        contextMenuKeys.SuspendLayout();
        panelSearch.SuspendLayout();
        panelDetails.SuspendLayout();
        panelContent.SuspendLayout();
        panelMaterial.SuspendLayout();
        panelMaterialHeader.SuspendLayout();
        flowActions.SuspendLayout();
        panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxBadge).BeginInit();
        panelEmpty.SuspendLayout();
        flowEmptyButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxEmpty).BeginInit();
        panelNav.SuspendLayout();
        statusStripMain.SuspendLayout();
        SuspendLayout();
        // 
        // menuStripMain
        // 
        menuStripMain.Items.AddRange(new ToolStripItem[] { menuFile, menuKeys, menuOperations, menuView, menuHelp });
        menuStripMain.Location = new Point(0, 0);
        menuStripMain.Name = "menuStripMain";
        menuStripMain.Padding = new Padding(6, 3, 6, 3);
        menuStripMain.Size = new Size(1240, 25);
        menuStripMain.TabIndex = 0;
        // 
        // menuFile
        // 
        menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileNewVault, menuFileOpenVault, menuFileRecent, menuFileSep1, menuFileBackup, menuFileLock, menuFileChangePassword, menuFileSep2, menuFileSettings, menuFileSep3, menuFileExit });
        menuFile.Name = "menuFile";
        menuFile.Size = new Size(37, 19);
        menuFile.Text = "&File";
        // 
        // menuFileNewVault
        // 
        menuFileNewVault.Name = "menuFileNewVault";
        menuFileNewVault.ShortcutKeys = Keys.Control | Keys.Shift | Keys.N;
        menuFileNewVault.Size = new Size(226, 22);
        menuFileNewVault.Text = "New Vault…";
        menuFileNewVault.Click += OnNewVault;
        // 
        // menuFileOpenVault
        // 
        menuFileOpenVault.Name = "menuFileOpenVault";
        menuFileOpenVault.ShortcutKeys = Keys.Control | Keys.O;
        menuFileOpenVault.Size = new Size(226, 22);
        menuFileOpenVault.Text = "Open Vault…";
        menuFileOpenVault.Click += OnOpenVault;
        // 
        // menuFileRecent
        // 
        menuFileRecent.Name = "menuFileRecent";
        menuFileRecent.Size = new Size(226, 22);
        menuFileRecent.Text = "Recent Vaults";
        // 
        // menuFileSep1
        // 
        menuFileSep1.Name = "menuFileSep1";
        menuFileSep1.Size = new Size(223, 6);
        // 
        // menuFileBackup
        // 
        menuFileBackup.Name = "menuFileBackup";
        menuFileBackup.Size = new Size(226, 22);
        menuFileBackup.Text = "Back Up Vault…";
        menuFileBackup.Click += OnBackupVault;
        // 
        // menuFileLock
        // 
        menuFileLock.Name = "menuFileLock";
        menuFileLock.ShortcutKeys = Keys.Control | Keys.L;
        menuFileLock.Size = new Size(226, 22);
        menuFileLock.Text = "Lock Vault";
        menuFileLock.Click += OnLockVault;
        // 
        // menuFileChangePassword
        // 
        menuFileChangePassword.Name = "menuFileChangePassword";
        menuFileChangePassword.Size = new Size(226, 22);
        menuFileChangePassword.Text = "Change Master Password…";
        menuFileChangePassword.Click += OnChangePassword;
        // 
        // menuFileSep2
        // 
        menuFileSep2.Name = "menuFileSep2";
        menuFileSep2.Size = new Size(223, 6);
        // 
        // menuFileSettings
        // 
        menuFileSettings.Name = "menuFileSettings";
        menuFileSettings.ShortcutKeys = Keys.Control | Keys.Oemcomma;
        menuFileSettings.Size = new Size(226, 22);
        menuFileSettings.Text = "Settings…";
        menuFileSettings.Click += OnSettings;
        // 
        // menuFileSep3
        // 
        menuFileSep3.Name = "menuFileSep3";
        menuFileSep3.Size = new Size(223, 6);
        // 
        // menuFileExit
        // 
        menuFileExit.Name = "menuFileExit";
        menuFileExit.Size = new Size(226, 22);
        menuFileExit.Text = "Exit";
        menuFileExit.Click += OnExit;
        // 
        // menuKeys
        // 
        menuKeys.DropDownItems.AddRange(new ToolStripItem[] { menuKeysNewPgp, menuKeysNewSsh, menuKeysNewX509, menuKeysNewSecret, menuKeysSep1, menuKeysImport, menuKeysSep2, menuKeysEdit, menuKeysFavorite, menuKeysSep3, menuKeysCopy, menuKeysCopyFingerprint, menuKeysExportPublic, menuKeysExportPrivate, menuKeysSep4, menuKeysDelete });
        menuKeys.Name = "menuKeys";
        menuKeys.Size = new Size(43, 19);
        menuKeys.Text = "&Keys";
        // 
        // menuKeysNewPgp
        // 
        menuKeysNewPgp.Name = "menuKeysNewPgp";
        menuKeysNewPgp.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;
        menuKeysNewPgp.Size = new Size(268, 22);
        menuKeysNewPgp.Text = "New PGP Key…";
        menuKeysNewPgp.Click += OnNewPgpKey;
        // 
        // menuKeysNewSsh
        // 
        menuKeysNewSsh.Name = "menuKeysNewSsh";
        menuKeysNewSsh.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
        menuKeysNewSsh.Size = new Size(268, 22);
        menuKeysNewSsh.Text = "New SSH Key…";
        menuKeysNewSsh.Click += OnNewSshKey;
        // 
        // menuKeysNewX509
        // 
        menuKeysNewX509.Name = "menuKeysNewX509";
        menuKeysNewX509.ShortcutKeys = Keys.Control | Keys.Shift | Keys.X;
        menuKeysNewX509.Size = new Size(268, 22);
        menuKeysNewX509.Text = "New X.509 Certificate…";
        menuKeysNewX509.Click += OnNewX509Cert;
        // 
        // menuKeysNewSecret
        // 
        menuKeysNewSecret.Name = "menuKeysNewSecret";
        menuKeysNewSecret.ShortcutKeys = Keys.Control | Keys.Shift | Keys.G;
        menuKeysNewSecret.Size = new Size(268, 22);
        menuKeysNewSecret.Text = "One-off Secret…";
        menuKeysNewSecret.Click += OnNewSecret;
        // 
        // menuKeysSep1
        // 
        menuKeysSep1.Name = "menuKeysSep1";
        menuKeysSep1.Size = new Size(265, 6);
        // 
        // menuKeysImport
        // 
        menuKeysImport.Name = "menuKeysImport";
        menuKeysImport.ShortcutKeys = Keys.Control | Keys.I;
        menuKeysImport.Size = new Size(268, 22);
        menuKeysImport.Text = "Import…";
        menuKeysImport.Click += OnImportKey;
        // 
        // menuKeysSep2
        // 
        menuKeysSep2.Name = "menuKeysSep2";
        menuKeysSep2.Size = new Size(265, 6);
        // 
        // menuKeysEdit
        // 
        menuKeysEdit.Name = "menuKeysEdit";
        menuKeysEdit.ShortcutKeys = Keys.F2;
        menuKeysEdit.Size = new Size(268, 22);
        menuKeysEdit.Text = "Edit Properties…";
        menuKeysEdit.Click += OnEditEntry;
        // 
        // menuKeysFavorite
        // 
        menuKeysFavorite.Name = "menuKeysFavorite";
        menuKeysFavorite.ShortcutKeys = Keys.Control | Keys.D;
        menuKeysFavorite.Size = new Size(268, 22);
        menuKeysFavorite.Text = "Toggle Favorite";
        menuKeysFavorite.Click += OnToggleFavorite;
        // 
        // menuKeysSep3
        // 
        menuKeysSep3.Name = "menuKeysSep3";
        menuKeysSep3.Size = new Size(265, 6);
        // 
        // menuKeysCopy
        // 
        menuKeysCopy.Name = "menuKeysCopy";
        menuKeysCopy.Size = new Size(268, 22);
        menuKeysCopy.Text = "Copy Public Key / Value";
        menuKeysCopy.Click += OnCopySelectedField;
        // 
        // menuKeysCopyFingerprint
        // 
        menuKeysCopyFingerprint.Name = "menuKeysCopyFingerprint";
        menuKeysCopyFingerprint.Size = new Size(268, 22);
        menuKeysCopyFingerprint.Text = "Copy Fingerprint";
        menuKeysCopyFingerprint.Click += OnCopyFingerprint;
        // 
        // menuKeysExportPublic
        // 
        menuKeysExportPublic.Name = "menuKeysExportPublic";
        menuKeysExportPublic.ShortcutKeys = Keys.Control | Keys.E;
        menuKeysExportPublic.Size = new Size(268, 22);
        menuKeysExportPublic.Text = "Export Public…";
        menuKeysExportPublic.Click += OnExportPublic;
        // 
        // menuKeysExportPrivate
        // 
        menuKeysExportPrivate.Name = "menuKeysExportPrivate";
        menuKeysExportPrivate.ShortcutKeys = Keys.Control | Keys.Shift | Keys.E;
        menuKeysExportPrivate.Size = new Size(268, 22);
        menuKeysExportPrivate.Text = "Export Private…";
        menuKeysExportPrivate.Click += OnExportPrivate;
        // 
        // menuKeysSep4
        // 
        menuKeysSep4.Name = "menuKeysSep4";
        menuKeysSep4.Size = new Size(265, 6);
        // 
        // menuKeysDelete
        // 
        menuKeysDelete.Name = "menuKeysDelete";
        menuKeysDelete.Size = new Size(268, 22);
        menuKeysDelete.Text = "Delete Selected…";
        menuKeysDelete.Click += OnDeleteSelected;
        // 
        // menuOperations
        // 
        menuOperations.DropDownItems.AddRange(new ToolStripItem[] { menuOperationsEncryptFile, menuOperationsDecryptFile, menuOperationsSep1, menuOperationsEncryptText, menuOperationsDecryptText, menuOperationsSignText, menuOperationsVerifyText });
        menuOperations.Name = "menuOperations";
        menuOperations.Size = new Size(77, 19);
        menuOperations.Text = "&Operations";
        // 
        // menuOperationsEncryptFile
        // 
        menuOperationsEncryptFile.Name = "menuOperationsEncryptFile";
        menuOperationsEncryptFile.Size = new Size(148, 22);
        menuOperationsEncryptFile.Text = "Encrypt File…";
        menuOperationsEncryptFile.Click += OnEncryptFile;
        // 
        // menuOperationsDecryptFile
        // 
        menuOperationsDecryptFile.Name = "menuOperationsDecryptFile";
        menuOperationsDecryptFile.Size = new Size(148, 22);
        menuOperationsDecryptFile.Text = "Decrypt File…";
        menuOperationsDecryptFile.Click += OnDecryptFile;
        // 
        // menuOperationsSep1
        // 
        menuOperationsSep1.Name = "menuOperationsSep1";
        menuOperationsSep1.Size = new Size(145, 6);
        // 
        // menuOperationsEncryptText
        // 
        menuOperationsEncryptText.Name = "menuOperationsEncryptText";
        menuOperationsEncryptText.Size = new Size(148, 22);
        menuOperationsEncryptText.Text = "Encrypt Text…";
        menuOperationsEncryptText.Click += OnEncryptText;
        // 
        // menuOperationsDecryptText
        // 
        menuOperationsDecryptText.Name = "menuOperationsDecryptText";
        menuOperationsDecryptText.Size = new Size(148, 22);
        menuOperationsDecryptText.Text = "Decrypt Text…";
        menuOperationsDecryptText.Click += OnDecryptText;
        // 
        // menuOperationsSignText
        // 
        menuOperationsSignText.Name = "menuOperationsSignText";
        menuOperationsSignText.Size = new Size(148, 22);
        menuOperationsSignText.Text = "Sign Text…";
        menuOperationsSignText.Click += OnSignText;
        // 
        // menuOperationsVerifyText
        // 
        menuOperationsVerifyText.Name = "menuOperationsVerifyText";
        menuOperationsVerifyText.Size = new Size(148, 22);
        menuOperationsVerifyText.Text = "Verify Text…";
        menuOperationsVerifyText.Click += OnVerifyText;
        // 
        // menuView
        // 
        menuView.DropDownItems.AddRange(new ToolStripItem[] { menuViewFind, menuViewRefresh });
        menuView.Name = "menuView";
        menuView.Size = new Size(44, 19);
        menuView.Text = "&View";
        // 
        // menuViewFind
        // 
        menuViewFind.Name = "menuViewFind";
        menuViewFind.ShortcutKeys = Keys.Control | Keys.F;
        menuViewFind.Size = new Size(137, 22);
        menuViewFind.Text = "Find";
        menuViewFind.Click += OnFocusSearch;
        // 
        // menuViewRefresh
        // 
        menuViewRefresh.Name = "menuViewRefresh";
        menuViewRefresh.ShortcutKeys = Keys.F5;
        menuViewRefresh.Size = new Size(137, 22);
        menuViewRefresh.Text = "Refresh";
        menuViewRefresh.Click += OnRefresh;
        // 
        // menuHelp
        // 
        menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpAbout });
        menuHelp.Name = "menuHelp";
        menuHelp.Size = new Size(44, 19);
        menuHelp.Text = "&Help";
        // 
        // menuHelpAbout
        // 
        menuHelpAbout.Name = "menuHelpAbout";
        menuHelpAbout.Size = new Size(185, 22);
        menuHelpAbout.Text = "About KeyManager…";
        menuHelpAbout.Click += OnAbout;
        // 
        // toolStripMain
        // 
        toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
        toolStripMain.ImageScalingSize = new Size(18, 18);
        toolStripMain.Items.AddRange(new ToolStripItem[] { toolStripNew, toolStripImport, toolStripSep1, toolStripEncrypt, toolStripDecrypt, toolStripSignText, toolStripVerifyText, toolStripSettings, toolStripLock });
        toolStripMain.Location = new Point(0, 25);
        toolStripMain.Name = "toolStripMain";
        toolStripMain.Padding = new Padding(10, 5, 10, 5);
        toolStripMain.Size = new Size(1240, 33);
        toolStripMain.TabIndex = 1;
        // 
        // toolStripNew
        // 
        toolStripNew.DropDownItems.AddRange(new ToolStripItem[] { toolStripNewPgp, toolStripNewSsh, toolStripNewX509, toolStripNewSecret });
        toolStripNew.Name = "toolStripNew";
        toolStripNew.Padding = new Padding(4, 0, 4, 0);
        toolStripNew.Size = new Size(73, 20);
        toolStripNew.Text = "New key";
        toolStripNew.ToolTipText = "Create a new key, certificate or secret";
        // 
        // toolStripNewPgp
        // 
        toolStripNewPgp.Name = "toolStripNewPgp";
        toolStripNewPgp.Size = new Size(166, 22);
        toolStripNewPgp.Text = "PGP key…";
        toolStripNewPgp.Click += OnNewPgpKey;
        // 
        // toolStripNewSsh
        // 
        toolStripNewSsh.Name = "toolStripNewSsh";
        toolStripNewSsh.Size = new Size(166, 22);
        toolStripNewSsh.Text = "SSH key…";
        toolStripNewSsh.Click += OnNewSshKey;
        // 
        // toolStripNewX509
        // 
        toolStripNewX509.Name = "toolStripNewX509";
        toolStripNewX509.Size = new Size(166, 22);
        toolStripNewX509.Text = "X.509 certificate…";
        toolStripNewX509.Click += OnNewX509Cert;
        // 
        // toolStripNewSecret
        // 
        toolStripNewSecret.Name = "toolStripNewSecret";
        toolStripNewSecret.Size = new Size(166, 22);
        toolStripNewSecret.Text = "One-off secret…";
        toolStripNewSecret.Click += OnNewSecret;
        // 
        // toolStripImport
        // 
        toolStripImport.Name = "toolStripImport";
        toolStripImport.Padding = new Padding(4, 0, 4, 0);
        toolStripImport.Size = new Size(55, 20);
        toolStripImport.Text = "Import";
        toolStripImport.ToolTipText = "Import PGP keys, OpenSSH/PEM keys, public key lines or certificates (Ctrl+I)";
        toolStripImport.Click += OnImportKey;
        // 
        // toolStripSep1
        // 
        toolStripSep1.Name = "toolStripSep1";
        toolStripSep1.Size = new Size(6, 23);
        // 
        // toolStripEncrypt
        // 
        toolStripEncrypt.DropDownItems.AddRange(new ToolStripItem[] { toolStripEncryptFile, toolStripEncryptText });
        toolStripEncrypt.Name = "toolStripEncrypt";
        toolStripEncrypt.Padding = new Padding(4, 0, 4, 0);
        toolStripEncrypt.Size = new Size(68, 20);
        toolStripEncrypt.Text = "Encrypt";
        toolStripEncrypt.ToolTipText = "Encrypt a file or text to one or more vault PGP keys";
        // 
        // toolStripEncryptFile
        // 
        toolStripEncryptFile.Name = "toolStripEncryptFile";
        toolStripEncryptFile.Size = new Size(104, 22);
        toolStripEncryptFile.Text = "File…";
        toolStripEncryptFile.Click += OnEncryptFile;
        // 
        // toolStripEncryptText
        // 
        toolStripEncryptText.Name = "toolStripEncryptText";
        toolStripEncryptText.Size = new Size(104, 22);
        toolStripEncryptText.Text = "Text…";
        toolStripEncryptText.Click += OnEncryptText;
        // 
        // toolStripDecrypt
        // 
        toolStripDecrypt.DropDownItems.AddRange(new ToolStripItem[] { toolStripDecryptFile, toolStripDecryptText });
        toolStripDecrypt.Name = "toolStripDecrypt";
        toolStripDecrypt.Padding = new Padding(4, 0, 4, 0);
        toolStripDecrypt.Size = new Size(69, 20);
        toolStripDecrypt.Text = "Decrypt";
        toolStripDecrypt.ToolTipText = "Decrypt a file or armored message with a vault private key";
        // 
        // toolStripDecryptFile
        // 
        toolStripDecryptFile.Name = "toolStripDecryptFile";
        toolStripDecryptFile.Size = new Size(104, 22);
        toolStripDecryptFile.Text = "File…";
        toolStripDecryptFile.Click += OnDecryptFile;
        // 
        // toolStripDecryptText
        // 
        toolStripDecryptText.Name = "toolStripDecryptText";
        toolStripDecryptText.Size = new Size(104, 22);
        toolStripDecryptText.Text = "Text…";
        toolStripDecryptText.Click += OnDecryptText;
        // 
        // toolStripSignText
        // 
        toolStripSignText.Name = "toolStripSignText";
        toolStripSignText.Padding = new Padding(4, 0, 4, 0);
        toolStripSignText.Size = new Size(42, 20);
        toolStripSignText.Text = "Sign";
        toolStripSignText.ToolTipText = "Clear-sign text with a vault PGP key";
        toolStripSignText.Click += OnSignText;
        // 
        // toolStripVerifyText
        // 
        toolStripVerifyText.Name = "toolStripVerifyText";
        toolStripVerifyText.Padding = new Padding(4, 0, 4, 0);
        toolStripVerifyText.Size = new Size(48, 20);
        toolStripVerifyText.Text = "Verify";
        toolStripVerifyText.ToolTipText = "Verify a clear-signed message against a vault public key";
        toolStripVerifyText.Click += OnVerifyText;
        // 
        // toolStripSettings
        // 
        toolStripSettings.Alignment = ToolStripItemAlignment.Right;
        toolStripSettings.Name = "toolStripSettings";
        toolStripSettings.Padding = new Padding(4, 0, 4, 0);
        toolStripSettings.Size = new Size(61, 20);
        toolStripSettings.Text = "Settings";
        toolStripSettings.ToolTipText = "Auto-lock, clipboard and display preferences (Ctrl+,)";
        toolStripSettings.Click += OnSettings;
        // 
        // toolStripLock
        // 
        toolStripLock.Alignment = ToolStripItemAlignment.Right;
        toolStripLock.Name = "toolStripLock";
        toolStripLock.Padding = new Padding(4, 0, 4, 0);
        toolStripLock.Size = new Size(44, 20);
        toolStripLock.Text = "Lock";
        toolStripLock.ToolTipText = "Lock the vault now (Ctrl+L)";
        toolStripLock.Click += OnLockVault;
        // 
        // splitContainerMain
        // 
        splitContainerMain.Dock = DockStyle.Fill;
        splitContainerMain.Location = new Point(190, 58);
        splitContainerMain.Name = "splitContainerMain";
        // 
        // splitContainerMain.Panel1
        // 
        splitContainerMain.Panel1.Controls.Add(panelList);
        splitContainerMain.Panel1MinSize = 500;
        // 
        // splitContainerMain.Panel2
        // 
        splitContainerMain.Panel2.Controls.Add(panelDetails);
        splitContainerMain.Panel2MinSize = 400;
        splitContainerMain.Size = new Size(1050, 700);
        splitContainerMain.SplitterDistance = 503;
        splitContainerMain.SplitterWidth = 1;
        splitContainerMain.TabIndex = 2;
        // 
        // panelList
        // 
        panelList.Controls.Add(labelNoResults);
        panelList.Controls.Add(listViewKeys);
        panelList.Controls.Add(panelSearch);
        panelList.Dock = DockStyle.Fill;
        panelList.Location = new Point(0, 0);
        panelList.Name = "panelList";
        panelList.Size = new Size(503, 700);
        panelList.TabIndex = 0;
        // 
        // labelNoResults
        // 
        labelNoResults.BackColor = Color.Transparent;
        labelNoResults.Dock = DockStyle.Fill;
        labelNoResults.ForeColor = Color.FromArgb(112, 115, 125);
        labelNoResults.Location = new Point(0, 54);
        labelNoResults.Name = "labelNoResults";
        labelNoResults.Size = new Size(503, 646);
        labelNoResults.TabIndex = 2;
        labelNoResults.Text = "No matching keys";
        labelNoResults.TextAlign = ContentAlignment.MiddleCenter;
        labelNoResults.Visible = false;
        // 
        // listViewKeys
        // 
        listViewKeys.Columns.AddRange(new ColumnHeader[] { columnHeaderKey, columnHeaderType, columnHeaderAlgorithm, columnHeaderCreated, columnHeaderExpires, columnHeaderPrivate });
        listViewKeys.ContextMenuStrip = contextMenuKeys;
        listViewKeys.Dock = DockStyle.Fill;
        listViewKeys.FullRowSelect = true;
        listViewKeys.Location = new Point(0, 54);
        listViewKeys.MultiSelect = false;
        listViewKeys.Name = "listViewKeys";
        listViewKeys.ShowGroups = false;
        listViewKeys.Size = new Size(503, 646);
        listViewKeys.TabIndex = 1;
        listViewKeys.Tag = "custom";
        listViewKeys.UseCompatibleStateImageBehavior = false;
        listViewKeys.View = View.Details;
        listViewKeys.ColumnClick += OnColumnClick;
        listViewKeys.SelectedIndexChanged += OnSelectedKeyChanged;
        listViewKeys.DoubleClick += OnCopySelectedField;
        listViewKeys.KeyDown += OnListKeyDown;
        // 
        // columnHeaderKey
        // 
        columnHeaderKey.Text = "Key";
        columnHeaderKey.Width = 280;
        // 
        // columnHeaderType
        // 
        columnHeaderType.Text = "Type";
        columnHeaderType.Width = 56;
        // 
        // columnHeaderAlgorithm
        // 
        columnHeaderAlgorithm.Text = "Algorithm";
        columnHeaderAlgorithm.Width = 92;
        // 
        // columnHeaderCreated
        // 
        columnHeaderCreated.Text = "Created";
        columnHeaderCreated.Width = 84;
        // 
        // columnHeaderExpires
        // 
        columnHeaderExpires.Text = "Expires";
        columnHeaderExpires.Width = 80;
        // 
        // columnHeaderPrivate
        // 
        columnHeaderPrivate.Text = "Access";
        columnHeaderPrivate.Width = 80;
        // 
        // contextMenuKeys
        // 
        contextMenuKeys.Items.AddRange(new ToolStripItem[] { contextCopyPublic, contextCopyFingerprint, contextSep1, contextEdit, contextFavorite, contextSep2, contextExportPublic, contextExportPrivate, contextSep3, contextDelete });
        contextMenuKeys.Name = "contextMenuKeys";
        contextMenuKeys.Size = new Size(199, 176);
        contextMenuKeys.Opening += OnContextMenuOpening;
        // 
        // contextCopyPublic
        // 
        contextCopyPublic.Name = "contextCopyPublic";
        contextCopyPublic.Size = new Size(198, 22);
        contextCopyPublic.Text = "Copy public key / value";
        contextCopyPublic.Click += OnCopySelectedField;
        // 
        // contextCopyFingerprint
        // 
        contextCopyFingerprint.Name = "contextCopyFingerprint";
        contextCopyFingerprint.Size = new Size(198, 22);
        contextCopyFingerprint.Text = "Copy fingerprint";
        contextCopyFingerprint.Click += OnCopyFingerprint;
        // 
        // contextSep1
        // 
        contextSep1.Name = "contextSep1";
        contextSep1.Size = new Size(195, 6);
        // 
        // contextEdit
        // 
        contextEdit.Name = "contextEdit";
        contextEdit.Size = new Size(198, 22);
        contextEdit.Text = "Edit properties…";
        contextEdit.Click += OnEditEntry;
        // 
        // contextFavorite
        // 
        contextFavorite.Name = "contextFavorite";
        contextFavorite.Size = new Size(198, 22);
        contextFavorite.Text = "Toggle favorite";
        contextFavorite.Click += OnToggleFavorite;
        // 
        // contextSep2
        // 
        contextSep2.Name = "contextSep2";
        contextSep2.Size = new Size(195, 6);
        // 
        // contextExportPublic
        // 
        contextExportPublic.Name = "contextExportPublic";
        contextExportPublic.Size = new Size(198, 22);
        contextExportPublic.Text = "Export public…";
        contextExportPublic.Click += OnExportPublic;
        // 
        // contextExportPrivate
        // 
        contextExportPrivate.Name = "contextExportPrivate";
        contextExportPrivate.Size = new Size(198, 22);
        contextExportPrivate.Text = "Export private…";
        contextExportPrivate.Click += OnExportPrivate;
        // 
        // contextSep3
        // 
        contextSep3.Name = "contextSep3";
        contextSep3.Size = new Size(195, 6);
        // 
        // contextDelete
        // 
        contextDelete.Name = "contextDelete";
        contextDelete.Size = new Size(198, 22);
        contextDelete.Text = "Delete…";
        contextDelete.Click += OnDeleteSelected;
        // 
        // panelSearch
        // 
        panelSearch.Controls.Add(textBoxSearch);
        panelSearch.Dock = DockStyle.Top;
        panelSearch.Location = new Point(0, 0);
        panelSearch.Name = "panelSearch";
        panelSearch.Padding = new Padding(14, 12, 14, 8);
        panelSearch.Size = new Size(503, 54);
        panelSearch.TabIndex = 0;
        // 
        // textBoxSearch
        // 
        textBoxSearch.Dock = DockStyle.Fill;
        textBoxSearch.Font = new Font("Segoe UI", 10F);
        textBoxSearch.Location = new Point(14, 12);
        textBoxSearch.Name = "textBoxSearch";
        textBoxSearch.PlaceholderText = "Search keys…   (Ctrl+F)";
        textBoxSearch.Size = new Size(475, 25);
        textBoxSearch.TabIndex = 0;
        textBoxSearch.TextChanged += OnSearchChanged;
        textBoxSearch.KeyDown += OnSearchKeyDown;
        // 
        // panelDetails
        // 
        panelDetails.Controls.Add(panelContent);
        panelDetails.Controls.Add(panelEmpty);
        panelDetails.Dock = DockStyle.Fill;
        panelDetails.Location = new Point(0, 0);
        panelDetails.Name = "panelDetails";
        panelDetails.Size = new Size(546, 700);
        panelDetails.TabIndex = 0;
        // 
        // panelContent
        // 
        panelContent.Controls.Add(panelMaterial);
        panelContent.Controls.Add(panelMaterialHeader);
        panelContent.Controls.Add(tableProps);
        panelContent.Controls.Add(flowActions);
        panelContent.Controls.Add(panelHeader);
        panelContent.Dock = DockStyle.Fill;
        panelContent.Location = new Point(0, 0);
        panelContent.Name = "panelContent";
        panelContent.Padding = new Padding(28, 22, 28, 18);
        panelContent.Size = new Size(546, 700);
        panelContent.TabIndex = 0;
        panelContent.Visible = false;
        // 
        // panelMaterial
        // 
        panelMaterial.Controls.Add(textBoxDetails);
        panelMaterial.Dock = DockStyle.Fill;
        panelMaterial.Location = new Point(28, 190);
        panelMaterial.Name = "panelMaterial";
        panelMaterial.Padding = new Padding(0, 6, 0, 0);
        panelMaterial.Size = new Size(490, 492);
        panelMaterial.TabIndex = 0;
        // 
        // textBoxDetails
        // 
        textBoxDetails.AcceptsReturn = true;
        textBoxDetails.BackColor = Color.FromArgb(43, 45, 50);
        textBoxDetails.BorderStyle = BorderStyle.FixedSingle;
        textBoxDetails.Dock = DockStyle.Fill;
        textBoxDetails.Font = new Font("Consolas", 9.5F);
        textBoxDetails.ForeColor = Color.FromArgb(230, 231, 235);
        textBoxDetails.Location = new Point(0, 6);
        textBoxDetails.Multiline = true;
        textBoxDetails.Name = "textBoxDetails";
        textBoxDetails.ReadOnly = true;
        textBoxDetails.ScrollBars = ScrollBars.Both;
        textBoxDetails.Size = new Size(490, 486);
        textBoxDetails.TabIndex = 0;
        textBoxDetails.WordWrap = false;
        // 
        // panelMaterialHeader
        // 
        panelMaterialHeader.Controls.Add(labelMaterial);
        panelMaterialHeader.Controls.Add(buttonReveal);
        panelMaterialHeader.Dock = DockStyle.Top;
        panelMaterialHeader.Location = new Point(28, 152);
        panelMaterialHeader.Name = "panelMaterialHeader";
        panelMaterialHeader.Size = new Size(490, 38);
        panelMaterialHeader.TabIndex = 1;
        // 
        // labelMaterial
        // 
        labelMaterial.Dock = DockStyle.Fill;
        labelMaterial.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        labelMaterial.ForeColor = Color.FromArgb(112, 115, 125);
        labelMaterial.Location = new Point(0, 0);
        labelMaterial.Name = "labelMaterial";
        labelMaterial.Size = new Size(394, 38);
        labelMaterial.TabIndex = 0;
        labelMaterial.Text = "PUBLIC KEY";
        labelMaterial.TextAlign = ContentAlignment.BottomLeft;
        // 
        // buttonReveal
        // 
        buttonReveal.Dock = DockStyle.Right;
        buttonReveal.Location = new Point(394, 0);
        buttonReveal.Name = "buttonReveal";
        buttonReveal.Size = new Size(96, 38);
        buttonReveal.TabIndex = 1;
        buttonReveal.Text = "Reveal";
        buttonReveal.UseVisualStyleBackColor = true;
        buttonReveal.Visible = false;
        buttonReveal.Click += OnToggleReveal;
        // 
        // tableProps
        // 
        tableProps.AutoSize = true;
        tableProps.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tableProps.ColumnCount = 2;
        tableProps.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        tableProps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableProps.Dock = DockStyle.Top;
        tableProps.Location = new Point(28, 136);
        tableProps.Name = "tableProps";
        tableProps.Padding = new Padding(0, 8, 0, 8);
        tableProps.Size = new Size(490, 16);
        tableProps.TabIndex = 2;
        // 
        // flowActions
        // 
        flowActions.AutoSize = true;
        flowActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flowActions.Controls.Add(buttonCopyPublic);
        flowActions.Controls.Add(buttonExportPublic);
        flowActions.Controls.Add(buttonExportPrivate);
        flowActions.Dock = DockStyle.Top;
        flowActions.Location = new Point(28, 90);
        flowActions.Name = "flowActions";
        flowActions.Padding = new Padding(0, 4, 0, 4);
        flowActions.Size = new Size(490, 46);
        flowActions.TabIndex = 3;
        // 
        // buttonCopyPublic
        // 
        buttonCopyPublic.Location = new Point(0, 4);
        buttonCopyPublic.Margin = new Padding(0, 0, 8, 4);
        buttonCopyPublic.Name = "buttonCopyPublic";
        buttonCopyPublic.Size = new Size(116, 34);
        buttonCopyPublic.TabIndex = 0;
        buttonCopyPublic.Text = "Copy public";
        buttonCopyPublic.UseVisualStyleBackColor = true;
        buttonCopyPublic.Click += OnCopySelectedField;
        // 
        // buttonExportPublic
        // 
        buttonExportPublic.Location = new Point(124, 4);
        buttonExportPublic.Margin = new Padding(0, 0, 8, 4);
        buttonExportPublic.Name = "buttonExportPublic";
        buttonExportPublic.Size = new Size(124, 34);
        buttonExportPublic.TabIndex = 1;
        buttonExportPublic.Text = "Export public";
        buttonExportPublic.UseVisualStyleBackColor = true;
        buttonExportPublic.Click += OnExportPublic;
        // 
        // buttonExportPrivate
        // 
        buttonExportPrivate.Location = new Point(256, 4);
        buttonExportPrivate.Margin = new Padding(0, 0, 8, 4);
        buttonExportPrivate.Name = "buttonExportPrivate";
        buttonExportPrivate.Size = new Size(132, 34);
        buttonExportPrivate.TabIndex = 2;
        buttonExportPrivate.Text = "Export private";
        buttonExportPrivate.UseVisualStyleBackColor = true;
        buttonExportPrivate.Click += OnExportPrivate;
        // 
        // panelHeader
        // 
        panelHeader.Controls.Add(labelSubtitle);
        panelHeader.Controls.Add(labelTitle);
        panelHeader.Controls.Add(buttonDelete);
        panelHeader.Controls.Add(buttonEdit);
        panelHeader.Controls.Add(buttonStar);
        panelHeader.Controls.Add(pictureBoxBadge);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(28, 22);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(490, 68);
        panelHeader.TabIndex = 4;
        // 
        // labelSubtitle
        // 
        labelSubtitle.AutoEllipsis = true;
        labelSubtitle.ForeColor = Color.FromArgb(152, 155, 164);
        labelSubtitle.Location = new Point(71, 36);
        labelSubtitle.Name = "labelSubtitle";
        labelSubtitle.Size = new Size(350, 22);
        labelSubtitle.TabIndex = 2;
        labelSubtitle.Text = "Subtitle";
        // 
        // labelTitle
        // 
        labelTitle.AutoEllipsis = true;
        labelTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
        labelTitle.Location = new Point(70, 4);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(350, 30);
        labelTitle.TabIndex = 1;
        labelTitle.Text = "Title";
        labelTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // buttonDelete
        // 
        buttonDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonDelete.Location = new Point(450, 10);
        buttonDelete.Name = "buttonDelete";
        buttonDelete.Size = new Size(36, 36);
        buttonDelete.TabIndex = 4;
        buttonDelete.UseVisualStyleBackColor = true;
        buttonDelete.Click += OnDeleteSelected;
        // 
        // buttonEdit
        // 
        buttonEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonEdit.Location = new Point(406, 10);
        buttonEdit.Name = "buttonEdit";
        buttonEdit.Size = new Size(36, 36);
        buttonEdit.TabIndex = 3;
        buttonEdit.UseVisualStyleBackColor = true;
        buttonEdit.Click += OnEditEntry;
        // 
        // buttonStar
        // 
        buttonStar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonStar.Location = new Point(362, 10);
        buttonStar.Name = "buttonStar";
        buttonStar.Size = new Size(36, 36);
        buttonStar.TabIndex = 3;
        buttonStar.UseVisualStyleBackColor = true;
        buttonStar.Click += OnToggleFavorite;
        // 
        // pictureBoxBadge
        // 
        pictureBoxBadge.Location = new Point(0, 4);
        pictureBoxBadge.Name = "pictureBoxBadge";
        pictureBoxBadge.Size = new Size(56, 56);
        pictureBoxBadge.SizeMode = PictureBoxSizeMode.CenterImage;
        pictureBoxBadge.TabIndex = 0;
        pictureBoxBadge.TabStop = false;
        // 
        // panelEmpty
        // 
        panelEmpty.Controls.Add(flowEmptyButtons);
        panelEmpty.Controls.Add(labelEmptyText);
        panelEmpty.Controls.Add(labelEmptyTitle);
        panelEmpty.Controls.Add(pictureBoxEmpty);
        panelEmpty.Dock = DockStyle.Fill;
        panelEmpty.Location = new Point(0, 0);
        panelEmpty.Name = "panelEmpty";
        panelEmpty.Size = new Size(546, 700);
        panelEmpty.TabIndex = 1;
        // 
        // flowEmptyButtons
        // 
        flowEmptyButtons.Controls.Add(buttonEmptyNew);
        flowEmptyButtons.Controls.Add(buttonEmptyImport);
        flowEmptyButtons.Location = new Point(0, 0);
        flowEmptyButtons.Name = "flowEmptyButtons";
        flowEmptyButtons.Size = new Size(300, 42);
        flowEmptyButtons.TabIndex = 3;
        flowEmptyButtons.WrapContents = false;
        // 
        // buttonEmptyNew
        // 
        buttonEmptyNew.Location = new Point(3, 3);
        buttonEmptyNew.Name = "buttonEmptyNew";
        buttonEmptyNew.Size = new Size(140, 34);
        buttonEmptyNew.TabIndex = 0;
        buttonEmptyNew.Text = "New SSH key";
        buttonEmptyNew.UseVisualStyleBackColor = true;
        buttonEmptyNew.Click += OnNewSshKey;
        // 
        // buttonEmptyImport
        // 
        buttonEmptyImport.Location = new Point(149, 3);
        buttonEmptyImport.Name = "buttonEmptyImport";
        buttonEmptyImport.Size = new Size(140, 34);
        buttonEmptyImport.TabIndex = 1;
        buttonEmptyImport.Text = "Import…";
        buttonEmptyImport.UseVisualStyleBackColor = true;
        buttonEmptyImport.Click += OnImportKey;
        // 
        // labelEmptyText
        // 
        labelEmptyText.ForeColor = Color.FromArgb(152, 155, 164);
        labelEmptyText.Location = new Point(0, 0);
        labelEmptyText.Name = "labelEmptyText";
        labelEmptyText.Size = new Size(360, 44);
        labelEmptyText.TabIndex = 2;
        labelEmptyText.Text = "Select a key on the left to see its details.";
        labelEmptyText.TextAlign = ContentAlignment.TopCenter;
        // 
        // labelEmptyTitle
        // 
        labelEmptyTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
        labelEmptyTitle.Location = new Point(0, 0);
        labelEmptyTitle.Name = "labelEmptyTitle";
        labelEmptyTitle.Size = new Size(360, 30);
        labelEmptyTitle.TabIndex = 1;
        labelEmptyTitle.Text = "No key selected";
        labelEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pictureBoxEmpty
        // 
        pictureBoxEmpty.Location = new Point(0, 0);
        pictureBoxEmpty.Name = "pictureBoxEmpty";
        pictureBoxEmpty.Size = new Size(72, 72);
        pictureBoxEmpty.SizeMode = PictureBoxSizeMode.CenterImage;
        pictureBoxEmpty.TabIndex = 0;
        pictureBoxEmpty.TabStop = false;
        // 
        // panelNav
        // 
        panelNav.BackColor = Color.FromArgb(24, 25, 28);
        panelNav.Controls.Add(listBoxNav);
        panelNav.Controls.Add(labelNavTitle);
        panelNav.Dock = DockStyle.Left;
        panelNav.Location = new Point(0, 58);
        panelNav.Name = "panelNav";
        panelNav.Size = new Size(190, 700);
        panelNav.TabIndex = 3;
        // 
        // listBoxNav
        // 
        listBoxNav.BackColor = Color.FromArgb(24, 25, 28);
        listBoxNav.BorderStyle = BorderStyle.None;
        listBoxNav.Dock = DockStyle.Fill;
        listBoxNav.DrawMode = DrawMode.OwnerDrawFixed;
        listBoxNav.FormattingEnabled = true;
        listBoxNav.IntegralHeight = false;
        listBoxNav.ItemHeight = 38;
        listBoxNav.Location = new Point(0, 40);
        listBoxNav.Name = "listBoxNav";
        listBoxNav.Size = new Size(190, 660);
        listBoxNav.TabIndex = 1;
        listBoxNav.DrawItem += OnDrawNavItem;
        listBoxNav.SelectedIndexChanged += OnNavChanged;
        // 
        // labelNavTitle
        // 
        labelNavTitle.Dock = DockStyle.Top;
        labelNavTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        labelNavTitle.ForeColor = Color.FromArgb(112, 115, 125);
        labelNavTitle.Location = new Point(0, 0);
        labelNavTitle.Name = "labelNavTitle";
        labelNavTitle.Padding = new Padding(20, 0, 0, 0);
        labelNavTitle.Size = new Size(190, 40);
        labelNavTitle.TabIndex = 0;
        labelNavTitle.Text = "LIBRARY";
        labelNavTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // statusStripMain
        // 
        statusStripMain.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelStatus, toolStripStatusLabelSpring, toolStripStatusLabelExpiry, toolStripStatusLabelCount, toolStripStatusLabelVault });
        statusStripMain.Location = new Point(0, 758);
        statusStripMain.Name = "statusStripMain";
        statusStripMain.Padding = new Padding(8, 0, 8, 0);
        statusStripMain.Size = new Size(1240, 22);
        statusStripMain.SizingGrip = false;
        statusStripMain.TabIndex = 3;
        // 
        // toolStripStatusLabelStatus
        // 
        toolStripStatusLabelStatus.Name = "toolStripStatusLabelStatus";
        toolStripStatusLabelStatus.Size = new Size(42, 17);
        toolStripStatusLabelStatus.Text = "Ready.";
        // 
        // toolStripStatusLabelSpring
        // 
        toolStripStatusLabelSpring.Name = "toolStripStatusLabelSpring";
        toolStripStatusLabelSpring.Size = new Size(808, 17);
        toolStripStatusLabelSpring.Spring = true;
        // 
        // toolStripStatusLabelExpiry
        // 
        toolStripStatusLabelExpiry.Margin = new Padding(0, 3, 14, 2);
        toolStripStatusLabelExpiry.Name = "toolStripStatusLabelExpiry";
        toolStripStatusLabelExpiry.Size = new Size(0, 17);
        toolStripStatusLabelExpiry.Visible = false;
        // 
        // toolStripStatusLabelCount
        // 
        toolStripStatusLabelCount.Margin = new Padding(0, 3, 14, 2);
        toolStripStatusLabelCount.Name = "toolStripStatusLabelCount";
        toolStripStatusLabelCount.Size = new Size(0, 17);
        // 
        // toolStripStatusLabelVault
        // 
        toolStripStatusLabelVault.AutoSize = false;
        toolStripStatusLabelVault.Name = "toolStripStatusLabelVault";
        toolStripStatusLabelVault.Size = new Size(360, 17);
        toolStripStatusLabelVault.TextAlign = ContentAlignment.MiddleRight;
        // 
        // timerIdle
        // 
        timerIdle.Interval = 5000;
        timerIdle.Tick += OnIdleTick;
        // 
        // MainForm
        // 
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 780);
        Controls.Add(splitContainerMain);
        Controls.Add(panelNav);
        Controls.Add(toolStripMain);
        Controls.Add(menuStripMain);
        Controls.Add(statusStripMain);
        KeyPreview = true;
        MainMenuStrip = menuStripMain;
        MinimumSize = new Size(1110, 660);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "KeyManager";
        DragDrop += OnFormDragDrop;
        DragEnter += OnFormDragEnter;
        menuStripMain.ResumeLayout(false);
        menuStripMain.PerformLayout();
        toolStripMain.ResumeLayout(false);
        toolStripMain.PerformLayout();
        splitContainerMain.Panel1.ResumeLayout(false);
        splitContainerMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainerMain).EndInit();
        splitContainerMain.ResumeLayout(false);
        panelList.ResumeLayout(false);
        contextMenuKeys.ResumeLayout(false);
        panelSearch.ResumeLayout(false);
        panelSearch.PerformLayout();
        panelDetails.ResumeLayout(false);
        panelContent.ResumeLayout(false);
        panelContent.PerformLayout();
        panelMaterial.ResumeLayout(false);
        panelMaterial.PerformLayout();
        panelMaterialHeader.ResumeLayout(false);
        flowActions.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBoxBadge).EndInit();
        panelEmpty.ResumeLayout(false);
        flowEmptyButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBoxEmpty).EndInit();
        panelNav.ResumeLayout(false);
        statusStripMain.ResumeLayout(false);
        statusStripMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStripMain;
    private System.Windows.Forms.ToolStripMenuItem menuFile;
    private System.Windows.Forms.ToolStripMenuItem menuKeys;
    private System.Windows.Forms.ToolStripMenuItem menuOperations;
    private System.Windows.Forms.ToolStripMenuItem menuView;
    private System.Windows.Forms.ToolStripMenuItem menuHelp;
    private System.Windows.Forms.ToolStripMenuItem menuFileNewVault;
    private System.Windows.Forms.ToolStripMenuItem menuFileOpenVault;
    private System.Windows.Forms.ToolStripMenuItem menuFileRecent;
    private System.Windows.Forms.ToolStripSeparator menuFileSep1;
    private System.Windows.Forms.ToolStripMenuItem menuFileBackup;
    private System.Windows.Forms.ToolStripMenuItem menuFileLock;
    private System.Windows.Forms.ToolStripMenuItem menuFileChangePassword;
    private System.Windows.Forms.ToolStripSeparator menuFileSep2;
    private System.Windows.Forms.ToolStripMenuItem menuFileSettings;
    private System.Windows.Forms.ToolStripSeparator menuFileSep3;
    private System.Windows.Forms.ToolStripMenuItem menuFileExit;
    private System.Windows.Forms.ToolStripMenuItem menuKeysNewPgp;
    private System.Windows.Forms.ToolStripMenuItem menuKeysNewSsh;
    private System.Windows.Forms.ToolStripMenuItem menuKeysNewX509;
    private System.Windows.Forms.ToolStripMenuItem menuKeysNewSecret;
    private System.Windows.Forms.ToolStripSeparator menuKeysSep1;
    private System.Windows.Forms.ToolStripMenuItem menuKeysImport;
    private System.Windows.Forms.ToolStripSeparator menuKeysSep2;
    private System.Windows.Forms.ToolStripMenuItem menuKeysEdit;
    private System.Windows.Forms.ToolStripMenuItem menuKeysFavorite;
    private System.Windows.Forms.ToolStripSeparator menuKeysSep3;
    private System.Windows.Forms.ToolStripMenuItem menuKeysCopy;
    private System.Windows.Forms.ToolStripMenuItem menuKeysCopyFingerprint;
    private System.Windows.Forms.ToolStripMenuItem menuKeysExportPublic;
    private System.Windows.Forms.ToolStripMenuItem menuKeysExportPrivate;
    private System.Windows.Forms.ToolStripSeparator menuKeysSep4;
    private System.Windows.Forms.ToolStripMenuItem menuKeysDelete;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsEncryptFile;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsDecryptFile;
    private System.Windows.Forms.ToolStripSeparator menuOperationsSep1;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsEncryptText;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsDecryptText;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsSignText;
    private System.Windows.Forms.ToolStripMenuItem menuOperationsVerifyText;
    private System.Windows.Forms.ToolStripMenuItem menuViewFind;
    private System.Windows.Forms.ToolStripMenuItem menuViewRefresh;
    private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
    private System.Windows.Forms.ToolStrip toolStripMain;
    private System.Windows.Forms.ToolStripDropDownButton toolStripNew;
    private System.Windows.Forms.ToolStripMenuItem toolStripNewPgp;
    private System.Windows.Forms.ToolStripMenuItem toolStripNewSsh;
    private System.Windows.Forms.ToolStripMenuItem toolStripNewX509;
    private System.Windows.Forms.ToolStripMenuItem toolStripNewSecret;
    private System.Windows.Forms.ToolStripButton toolStripImport;
    private System.Windows.Forms.ToolStripSeparator toolStripSep1;
    private System.Windows.Forms.ToolStripDropDownButton toolStripEncrypt;
    private System.Windows.Forms.ToolStripMenuItem toolStripEncryptFile;
    private System.Windows.Forms.ToolStripMenuItem toolStripEncryptText;
    private System.Windows.Forms.ToolStripDropDownButton toolStripDecrypt;
    private System.Windows.Forms.ToolStripMenuItem toolStripDecryptFile;
    private System.Windows.Forms.ToolStripMenuItem toolStripDecryptText;
    private System.Windows.Forms.ToolStripButton toolStripSignText;
    private System.Windows.Forms.ToolStripButton toolStripVerifyText;
    private System.Windows.Forms.ToolStripButton toolStripSettings;
    private System.Windows.Forms.ToolStripButton toolStripLock;
    private System.Windows.Forms.SplitContainer splitContainerMain;
    private System.Windows.Forms.Panel panelNav;
    private System.Windows.Forms.Label labelNavTitle;
    private System.Windows.Forms.ListBox listBoxNav;
    private System.Windows.Forms.Panel panelList;
    private System.Windows.Forms.Panel panelSearch;
    private System.Windows.Forms.TextBox textBoxSearch;
    private System.Windows.Forms.ListView listViewKeys;
    private System.Windows.Forms.ColumnHeader columnHeaderKey;
    private System.Windows.Forms.ColumnHeader columnHeaderType;
    private System.Windows.Forms.ColumnHeader columnHeaderAlgorithm;
    private System.Windows.Forms.ColumnHeader columnHeaderCreated;
    private System.Windows.Forms.ColumnHeader columnHeaderExpires;
    private System.Windows.Forms.ColumnHeader columnHeaderPrivate;
    private System.Windows.Forms.Label labelNoResults;
    private System.Windows.Forms.Panel panelDetails;
    private System.Windows.Forms.Panel panelEmpty;
    private System.Windows.Forms.PictureBox pictureBoxEmpty;
    private System.Windows.Forms.Label labelEmptyTitle;
    private System.Windows.Forms.Label labelEmptyText;
    private System.Windows.Forms.FlowLayoutPanel flowEmptyButtons;
    private System.Windows.Forms.Button buttonEmptyNew;
    private System.Windows.Forms.Button buttonEmptyImport;
    private System.Windows.Forms.Panel panelContent;
    private System.Windows.Forms.Panel panelMaterial;
    private System.Windows.Forms.TextBox textBoxDetails;
    private System.Windows.Forms.Panel panelMaterialHeader;
    private System.Windows.Forms.Label labelMaterial;
    private System.Windows.Forms.Button buttonReveal;
    private System.Windows.Forms.TableLayoutPanel tableProps;
    private System.Windows.Forms.FlowLayoutPanel flowActions;
    private System.Windows.Forms.Button buttonCopyPublic;
    private System.Windows.Forms.Button buttonExportPublic;
    private System.Windows.Forms.Button buttonExportPrivate;
    private System.Windows.Forms.Button buttonEdit;
    private System.Windows.Forms.Button buttonDelete;
    private System.Windows.Forms.Panel panelHeader;
    private System.Windows.Forms.PictureBox pictureBoxBadge;
    private System.Windows.Forms.Label labelTitle;
    private System.Windows.Forms.Label labelSubtitle;
    private System.Windows.Forms.Button buttonStar;
    private System.Windows.Forms.StatusStrip statusStripMain;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelStatus;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelSpring;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelExpiry;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelCount;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelVault;
    private System.Windows.Forms.ContextMenuStrip contextMenuKeys;
    private System.Windows.Forms.ToolStripMenuItem contextCopyPublic;
    private System.Windows.Forms.ToolStripMenuItem contextCopyFingerprint;
    private System.Windows.Forms.ToolStripSeparator contextSep1;
    private System.Windows.Forms.ToolStripMenuItem contextEdit;
    private System.Windows.Forms.ToolStripMenuItem contextFavorite;
    private System.Windows.Forms.ToolStripSeparator contextSep2;
    private System.Windows.Forms.ToolStripMenuItem contextExportPublic;
    private System.Windows.Forms.ToolStripMenuItem contextExportPrivate;
    private System.Windows.Forms.ToolStripSeparator contextSep3;
    private System.Windows.Forms.ToolStripMenuItem contextDelete;
    private System.Windows.Forms.Timer timerIdle;
    private System.Windows.Forms.ToolTip toolTipMain;
}
