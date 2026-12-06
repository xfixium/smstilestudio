namespace SMSTileStudio.Controls
{
    partial class AssetMetaSpriteControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AssetMetaSpriteControl));
            this.tpnlMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.grpSprites = new System.Windows.Forms.GroupBox();
            this.tpnlMetaSprites = new System.Windows.Forms.TableLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.nudOffset = new System.Windows.Forms.NumericUpDown();
            this.lstMetaSprites = new SMSTileStudio.Controls.ListBoxControl();
            this.btnImport = new System.Windows.Forms.Button();
            this.lblOffset = new System.Windows.Forms.Label();
            this.btnRemove = new System.Windows.Forms.Button();
            this.nudTileMinimum = new System.Windows.Forms.NumericUpDown();
            this.btnMirror = new System.Windows.Forms.Button();
            this.pnlFrames = new System.Windows.Forms.Panel();
            this.pnlSpriteListTools = new System.Windows.Forms.Panel();
            this.lblSpriteFrame = new System.Windows.Forms.Label();
            this.btnPreviousFrame = new System.Windows.Forms.Button();
            this.btnNextFrame = new System.Windows.Forms.Button();
            this.btnDuplicate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.lblMetaSpriteType = new System.Windows.Forms.Label();
            this.lblTileMinimum = new System.Windows.Forms.Label();
            this.lblSpriteType = new System.Windows.Forms.Label();
            this.tpnlCurrentFrame = new System.Windows.Forms.TableLayoutPanel();
            this.lblCurrentFrame = new System.Windows.Forms.Label();
            this.lblCurrentFrameValue = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabSpriteEdit = new System.Windows.Forms.TabPage();
            this.tpnlSprite = new System.Windows.Forms.TableLayoutPanel();
            this.pnlMetaSpriteProperties = new System.Windows.Forms.Panel();
            this.tpnlMetaSpriteOptions = new System.Windows.Forms.TableLayoutPanel();
            this.btnFrameOptions = new System.Windows.Forms.Button();
            this.tabSpritesRects = new System.Windows.Forms.TabControl();
            this.tabSprites = new System.Windows.Forms.TabPage();
            this.lstSprites = new SMSTileStudio.Controls.ListBoxControl();
            this.pnlSpriteProperties = new System.Windows.Forms.Panel();
            this.lblAdjustSelected = new System.Windows.Forms.Label();
            this.btnSpritePaste = new System.Windows.Forms.Button();
            this.lblSpriteTileID = new System.Windows.Forms.Label();
            this.btnUp = new System.Windows.Forms.Button();
            this.nudSpriteTileID = new System.Windows.Forms.NumericUpDown();
            this.btnSpriteCopy = new System.Windows.Forms.Button();
            this.nudSpriteY = new System.Windows.Forms.NumericUpDown();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.lblSpriteY = new System.Windows.Forms.Label();
            this.btnLeft = new System.Windows.Forms.Button();
            this.nudSpriteX = new System.Windows.Forms.NumericUpDown();
            this.btnRemoveSelection = new System.Windows.Forms.Button();
            this.lblSpriteX = new System.Windows.Forms.Label();
            this.btnSelectionMoveUpList = new System.Windows.Forms.Button();
            this.btnSelectionMoveDownList = new System.Windows.Forms.Button();
            this.tabTiles = new System.Windows.Forms.TabPage();
            this.pnlTiles = new SMSTileStudio.Controls.TilesControl();
            this.tabCollisions = new System.Windows.Forms.TabPage();
            this.lstCollisions = new SMSTileStudio.Controls.ListBoxControl();
            this.pnlCollisionProperties = new System.Windows.Forms.Panel();
            this.nudCollisionType = new System.Windows.Forms.NumericUpDown();
            this.lblCollisionHeight = new System.Windows.Forms.Label();
            this.lblCollisionType = new System.Windows.Forms.Label();
            this.nudCollisionY = new System.Windows.Forms.NumericUpDown();
            this.nudCollisionHeight = new System.Windows.Forms.NumericUpDown();
            this.lblCollisionWidth = new System.Windows.Forms.Label();
            this.lblCollisionY = new System.Windows.Forms.Label();
            this.nudCollisionWidth = new System.Windows.Forms.NumericUpDown();
            this.nudCollisionX = new System.Windows.Forms.NumericUpDown();
            this.lblCollisionX = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.pnlSpriteEditorContainer = new System.Windows.Forms.Panel();
            this.pnlMetaSpriteEdit = new SMSTileStudio.Controls.MetaSpriteControl();
            this.pnlPosition = new System.Windows.Forms.Panel();
            this.lblPosition = new System.Windows.Forms.Label();
            this.pnlTools = new System.Windows.Forms.FlowLayoutPanel();
            this.chkSprites = new System.Windows.Forms.CheckBox();
            this.chkCollisions = new System.Windows.Forms.CheckBox();
            this.chkShowOrigin = new System.Windows.Forms.CheckBox();
            this.chkTransparent = new System.Windows.Forms.CheckBox();
            this.chkGrid = new System.Windows.Forms.CheckBox();
            this.chkGridSnap = new System.Windows.Forms.CheckBox();
            this.chkMetaSpriteInvertGrids = new System.Windows.Forms.CheckBox();
            this.pnlInfo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.tabTilesetEdit = new System.Windows.Forms.TabPage();
            this.tpnlTileset = new System.Windows.Forms.TableLayoutPanel();
            this.tpnlTilesetOptions = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSelectedTile = new SMSTileStudio.Controls.TileControl();
            this.btnTilesetOptions = new System.Windows.Forms.Button();
            this.btnSwapSelectedPixel = new System.Windows.Forms.Button();
            this.pnlSprPalette = new SMSTileStudio.Controls.PaletteControl();
            this.lblTilesetCompression = new System.Windows.Forms.Label();
            this.lblSelectedTile = new System.Windows.Forms.Label();
            this.cbTilesetCompression = new System.Windows.Forms.ComboBox();
            this.cbSprPalette = new System.Windows.Forms.ComboBox();
            this.lblSprPalette = new System.Windows.Forms.Label();
            this.pnlTilesetEditContainer = new System.Windows.Forms.Panel();
            this.pnlTilesetEdit = new SMSTileStudio.Controls.TilesetImageControl();
            this.flpnlTilesetTools = new System.Windows.Forms.FlowLayoutPanel();
            this.chkTilesetGrid = new System.Windows.Forms.CheckBox();
            this.chkTilesetShowTileIds = new System.Windows.Forms.CheckBox();
            this.lblDefault = new System.Windows.Forms.Label();
            this.mnuExport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuExportTileset = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTilesetExportImage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTilesetExportBinary = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTilesetExportBinaries = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportMetaSprite = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMetaSpriteExportBinary = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMetaSpriteExportDKSMSBinary = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMetaSpriteExportDKSMSText = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportMetaSpriteCollisionDataOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExportMetaSpriteSpriteDataOnly = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImport = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuImportTilesetSprite = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImportStreamed = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuUpdateTileset = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFrameOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAddFrame = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDuplicateFrame = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuMoveFrameLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMoveFrameRight = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDeleteFrame = new System.Windows.Forms.ToolStripMenuItem();
            this.tipMain = new System.Windows.Forms.ToolTip(this.components);
            this.mnuTilesetOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuAddTile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTilesetCopyTile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTilesetPasteTile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDeselectTile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRemoveTile = new System.Windows.Forms.ToolStripMenuItem();
            this.tpnlMain.SuspendLayout();
            this.grpSprites.SuspendLayout();
            this.tpnlMetaSprites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTileMinimum)).BeginInit();
            this.pnlFrames.SuspendLayout();
            this.pnlSpriteListTools.SuspendLayout();
            this.tpnlCurrentFrame.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabSpriteEdit.SuspendLayout();
            this.tpnlSprite.SuspendLayout();
            this.pnlMetaSpriteProperties.SuspendLayout();
            this.tpnlMetaSpriteOptions.SuspendLayout();
            this.tabSpritesRects.SuspendLayout();
            this.tabSprites.SuspendLayout();
            this.pnlSpriteProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteTileID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteX)).BeginInit();
            this.tabTiles.SuspendLayout();
            this.tabCollisions.SuspendLayout();
            this.pnlCollisionProperties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionType)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionX)).BeginInit();
            this.pnlSpriteEditorContainer.SuspendLayout();
            this.pnlPosition.SuspendLayout();
            this.pnlTools.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.tabTilesetEdit.SuspendLayout();
            this.tpnlTileset.SuspendLayout();
            this.tpnlTilesetOptions.SuspendLayout();
            this.pnlTilesetEditContainer.SuspendLayout();
            this.flpnlTilesetTools.SuspendLayout();
            this.mnuExport.SuspendLayout();
            this.mnuImport.SuspendLayout();
            this.mnuFrameOptions.SuspendLayout();
            this.mnuTilesetOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tpnlMain
            // 
            this.tpnlMain.ColumnCount = 2;
            this.tpnlMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tpnlMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlMain.Controls.Add(this.lblEmpty, 0, 1);
            this.tpnlMain.Controls.Add(this.grpSprites, 0, 0);
            this.tpnlMain.Controls.Add(this.pnlContent, 1, 0);
            this.tpnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlMain.Location = new System.Drawing.Point(0, 0);
            this.tpnlMain.Name = "tpnlMain";
            this.tpnlMain.RowCount = 2;
            this.tpnlMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tpnlMain.Size = new System.Drawing.Size(770, 505);
            this.tpnlMain.TabIndex = 4;
            // 
            // lblEmpty
            // 
            this.tpnlMain.SetColumnSpan(this.lblEmpty, 2);
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.Location = new System.Drawing.Point(3, 479);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(764, 26);
            this.lblEmpty.TabIndex = 3;
            this.lblEmpty.Text = "No Meta Sprite information";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpSprites
            // 
            this.grpSprites.Controls.Add(this.tpnlMetaSprites);
            this.grpSprites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSprites.Location = new System.Drawing.Point(0, 0);
            this.grpSprites.Margin = new System.Windows.Forms.Padding(0);
            this.grpSprites.Name = "grpSprites";
            this.grpSprites.Padding = new System.Windows.Forms.Padding(12, 4, 12, 12);
            this.grpSprites.Size = new System.Drawing.Size(196, 479);
            this.grpSprites.TabIndex = 0;
            this.grpSprites.TabStop = false;
            this.grpSprites.Text = "Meta Sprites";
            // 
            // tpnlMetaSprites
            // 
            this.tpnlMetaSprites.ColumnCount = 2;
            this.tpnlMetaSprites.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tpnlMetaSprites.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tpnlMetaSprites.Controls.Add(this.btnExport, 0, 11);
            this.tpnlMetaSprites.Controls.Add(this.nudOffset, 1, 5);
            this.tpnlMetaSprites.Controls.Add(this.lstMetaSprites, 0, 12);
            this.tpnlMetaSprites.Controls.Add(this.btnImport, 0, 10);
            this.tpnlMetaSprites.Controls.Add(this.lblOffset, 1, 4);
            this.tpnlMetaSprites.Controls.Add(this.btnRemove, 0, 9);
            this.tpnlMetaSprites.Controls.Add(this.nudTileMinimum, 0, 5);
            this.tpnlMetaSprites.Controls.Add(this.btnMirror, 0, 8);
            this.tpnlMetaSprites.Controls.Add(this.pnlFrames, 0, 0);
            this.tpnlMetaSprites.Controls.Add(this.btnDuplicate, 0, 7);
            this.tpnlMetaSprites.Controls.Add(this.btnNew, 0, 6);
            this.tpnlMetaSprites.Controls.Add(this.lblMetaSpriteType, 0, 3);
            this.tpnlMetaSprites.Controls.Add(this.lblTileMinimum, 0, 4);
            this.tpnlMetaSprites.Controls.Add(this.lblSpriteType, 0, 2);
            this.tpnlMetaSprites.Controls.Add(this.tpnlCurrentFrame, 0, 1);
            this.tpnlMetaSprites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlMetaSprites.Location = new System.Drawing.Point(12, 19);
            this.tpnlMetaSprites.Name = "tpnlMetaSprites";
            this.tpnlMetaSprites.RowCount = 13;
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSprites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlMetaSprites.Size = new System.Drawing.Size(172, 448);
            this.tpnlMetaSprites.TabIndex = 2;
            // 
            // btnExport
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnExport, 2);
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExport.Location = new System.Drawing.Point(2, 241);
            this.btnExport.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(168, 24);
            this.btnExport.TabIndex = 8;
            this.btnExport.Text = "Export Options";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // nudOffset
            // 
            this.nudOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudOffset.Location = new System.Drawing.Point(88, 98);
            this.nudOffset.Margin = new System.Windows.Forms.Padding(2);
            this.nudOffset.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudOffset.Name = "nudOffset";
            this.nudOffset.Size = new System.Drawing.Size(82, 22);
            this.nudOffset.TabIndex = 23;
            this.nudOffset.ValueChanged += new System.EventHandler(this.nudMetaSprite_ValueChanged);
            // 
            // lstMetaSprites
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.lstMetaSprites, 2);
            this.lstMetaSprites.DisableHighlighting = false;
            this.lstMetaSprites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMetaSprites.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstMetaSprites.FormattingEnabled = true;
            this.lstMetaSprites.HorizontalExtent = 162;
            this.lstMetaSprites.IntegralHeight = false;
            this.lstMetaSprites.Location = new System.Drawing.Point(3, 268);
            this.lstMetaSprites.Name = "lstMetaSprites";
            this.lstMetaSprites.Size = new System.Drawing.Size(166, 177);
            this.lstMetaSprites.TabIndex = 1;
            this.lstMetaSprites.TextOffsetX = 2;
            this.lstMetaSprites.TextOffsetY = 0;
            this.lstMetaSprites.SelectedIndexChanged += new System.EventHandler(this.lstMetaSprites_SelectedIndexChanged);
            // 
            // btnImport
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnImport, 2);
            this.btnImport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnImport.Location = new System.Drawing.Point(2, 217);
            this.btnImport.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(168, 24);
            this.btnImport.TabIndex = 3;
            this.btnImport.Text = "Import Graphics";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // lblOffset
            // 
            this.lblOffset.AutoSize = true;
            this.lblOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOffset.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOffset.Location = new System.Drawing.Point(86, 78);
            this.lblOffset.Margin = new System.Windows.Forms.Padding(0);
            this.lblOffset.Name = "lblOffset";
            this.lblOffset.Size = new System.Drawing.Size(86, 18);
            this.lblOffset.TabIndex = 22;
            this.lblOffset.Text = "Tile Offset:";
            this.lblOffset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRemove
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnRemove, 2);
            this.btnRemove.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRemove.Location = new System.Drawing.Point(2, 193);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(168, 24);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "Remove Meta Sprite";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // nudTileMinimum
            // 
            this.nudTileMinimum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudTileMinimum.Location = new System.Drawing.Point(2, 98);
            this.nudTileMinimum.Margin = new System.Windows.Forms.Padding(2);
            this.nudTileMinimum.Maximum = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.nudTileMinimum.Name = "nudTileMinimum";
            this.nudTileMinimum.Size = new System.Drawing.Size(82, 22);
            this.nudTileMinimum.TabIndex = 25;
            this.nudTileMinimum.ValueChanged += new System.EventHandler(this.nudMetaSprite_ValueChanged);
            // 
            // btnMirror
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnMirror, 2);
            this.btnMirror.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMirror.Location = new System.Drawing.Point(2, 169);
            this.btnMirror.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnMirror.Name = "btnMirror";
            this.btnMirror.Size = new System.Drawing.Size(168, 24);
            this.btnMirror.TabIndex = 35;
            this.btnMirror.Text = "Mirror Meta Sprite";
            this.btnMirror.UseVisualStyleBackColor = true;
            this.btnMirror.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // pnlFrames
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.pnlFrames, 2);
            this.pnlFrames.Controls.Add(this.pnlSpriteListTools);
            this.pnlFrames.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFrames.Location = new System.Drawing.Point(0, 0);
            this.pnlFrames.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFrames.Name = "pnlFrames";
            this.pnlFrames.Size = new System.Drawing.Size(172, 20);
            this.pnlFrames.TabIndex = 33;
            // 
            // pnlSpriteListTools
            // 
            this.pnlSpriteListTools.Controls.Add(this.lblSpriteFrame);
            this.pnlSpriteListTools.Controls.Add(this.btnPreviousFrame);
            this.pnlSpriteListTools.Controls.Add(this.btnNextFrame);
            this.pnlSpriteListTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpriteListTools.Location = new System.Drawing.Point(0, 0);
            this.pnlSpriteListTools.Name = "pnlSpriteListTools";
            this.pnlSpriteListTools.Size = new System.Drawing.Size(172, 21);
            this.pnlSpriteListTools.TabIndex = 0;
            // 
            // lblSpriteFrame
            // 
            this.lblSpriteFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSpriteFrame.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpriteFrame.Location = new System.Drawing.Point(21, 0);
            this.lblSpriteFrame.Name = "lblSpriteFrame";
            this.lblSpriteFrame.Size = new System.Drawing.Size(130, 21);
            this.lblSpriteFrame.TabIndex = 1;
            this.lblSpriteFrame.Text = "Meta Sprite Frame";
            this.lblSpriteFrame.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPreviousFrame
            // 
            this.btnPreviousFrame.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnPreviousFrame.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviousFrame.Location = new System.Drawing.Point(0, 0);
            this.btnPreviousFrame.Name = "btnPreviousFrame";
            this.btnPreviousFrame.Size = new System.Drawing.Size(21, 21);
            this.btnPreviousFrame.TabIndex = 0;
            this.btnPreviousFrame.Text = "<<";
            this.btnPreviousFrame.UseVisualStyleBackColor = true;
            this.btnPreviousFrame.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnNextFrame
            // 
            this.btnNextFrame.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnNextFrame.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextFrame.Location = new System.Drawing.Point(151, 0);
            this.btnNextFrame.Name = "btnNextFrame";
            this.btnNextFrame.Size = new System.Drawing.Size(21, 21);
            this.btnNextFrame.TabIndex = 2;
            this.btnNextFrame.Text = ">>";
            this.btnNextFrame.UseVisualStyleBackColor = true;
            this.btnNextFrame.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnDuplicate
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnDuplicate, 2);
            this.btnDuplicate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDuplicate.Location = new System.Drawing.Point(2, 145);
            this.btnDuplicate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnDuplicate.Name = "btnDuplicate";
            this.btnDuplicate.Size = new System.Drawing.Size(168, 24);
            this.btnDuplicate.TabIndex = 7;
            this.btnDuplicate.Text = "Duplicate Meta Sprite";
            this.btnDuplicate.UseVisualStyleBackColor = true;
            this.btnDuplicate.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnNew
            // 
            this.tpnlMetaSprites.SetColumnSpan(this.btnNew, 2);
            this.btnNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNew.Location = new System.Drawing.Point(2, 121);
            this.btnNew.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(168, 24);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "New Meta Sprite";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // lblMetaSpriteType
            // 
            this.lblMetaSpriteType.AutoSize = true;
            this.tpnlMetaSprites.SetColumnSpan(this.lblMetaSpriteType, 2);
            this.lblMetaSpriteType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMetaSpriteType.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetaSpriteType.ForeColor = System.Drawing.Color.SlateBlue;
            this.lblMetaSpriteType.Location = new System.Drawing.Point(0, 60);
            this.lblMetaSpriteType.Margin = new System.Windows.Forms.Padding(0, 2, 2, 2);
            this.lblMetaSpriteType.Name = "lblMetaSpriteType";
            this.lblMetaSpriteType.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.lblMetaSpriteType.Size = new System.Drawing.Size(170, 16);
            this.lblMetaSpriteType.TabIndex = 28;
            this.lblMetaSpriteType.Text = "Sprite Type: N/A";
            // 
            // lblTileMinimum
            // 
            this.lblTileMinimum.AutoSize = true;
            this.lblTileMinimum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTileMinimum.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTileMinimum.Location = new System.Drawing.Point(0, 78);
            this.lblTileMinimum.Margin = new System.Windows.Forms.Padding(0);
            this.lblTileMinimum.Name = "lblTileMinimum";
            this.lblTileMinimum.Size = new System.Drawing.Size(86, 18);
            this.lblTileMinimum.TabIndex = 24;
            this.lblTileMinimum.Text = "Tile Minimum:";
            this.lblTileMinimum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSpriteType
            // 
            this.lblSpriteType.AutoSize = true;
            this.tpnlMetaSprites.SetColumnSpan(this.lblSpriteType, 2);
            this.lblSpriteType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSpriteType.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpriteType.ForeColor = System.Drawing.Color.DeepPink;
            this.lblSpriteType.Location = new System.Drawing.Point(0, 40);
            this.lblSpriteType.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.lblSpriteType.Name = "lblSpriteType";
            this.lblSpriteType.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.lblSpriteType.Size = new System.Drawing.Size(170, 18);
            this.lblSpriteType.TabIndex = 27;
            this.lblSpriteType.Text = "Sprite Size: N/A";
            // 
            // tpnlCurrentFrame
            // 
            this.tpnlCurrentFrame.ColumnCount = 2;
            this.tpnlMetaSprites.SetColumnSpan(this.tpnlCurrentFrame, 2);
            this.tpnlCurrentFrame.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.18182F));
            this.tpnlCurrentFrame.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.81818F));
            this.tpnlCurrentFrame.Controls.Add(this.lblCurrentFrame, 0, 0);
            this.tpnlCurrentFrame.Controls.Add(this.lblCurrentFrameValue, 1, 0);
            this.tpnlCurrentFrame.Location = new System.Drawing.Point(0, 20);
            this.tpnlCurrentFrame.Margin = new System.Windows.Forms.Padding(0);
            this.tpnlCurrentFrame.Name = "tpnlCurrentFrame";
            this.tpnlCurrentFrame.RowCount = 1;
            this.tpnlCurrentFrame.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlCurrentFrame.Size = new System.Drawing.Size(172, 18);
            this.tpnlCurrentFrame.TabIndex = 36;
            // 
            // lblCurrentFrame
            // 
            this.lblCurrentFrame.AutoSize = true;
            this.lblCurrentFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentFrame.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentFrame.Location = new System.Drawing.Point(2, 2);
            this.lblCurrentFrame.Margin = new System.Windows.Forms.Padding(2);
            this.lblCurrentFrame.Name = "lblCurrentFrame";
            this.lblCurrentFrame.Size = new System.Drawing.Size(113, 14);
            this.lblCurrentFrame.TabIndex = 25;
            this.lblCurrentFrame.Text = "Current Frame:";
            this.lblCurrentFrame.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrentFrameValue
            // 
            this.lblCurrentFrameValue.AutoSize = true;
            this.lblCurrentFrameValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentFrameValue.Location = new System.Drawing.Point(117, 0);
            this.lblCurrentFrameValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentFrameValue.Name = "lblCurrentFrameValue";
            this.lblCurrentFrameValue.Size = new System.Drawing.Size(55, 18);
            this.lblCurrentFrameValue.TabIndex = 26;
            this.lblCurrentFrameValue.Text = "0 / 0";
            this.lblCurrentFrameValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.tabMain);
            this.pnlContent.Controls.Add(this.lblDefault);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(199, 3);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(568, 473);
            this.pnlContent.TabIndex = 1;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabSpriteEdit);
            this.tabMain.Controls.Add(this.tabTilesetEdit);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Margin = new System.Windows.Forms.Padding(0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(568, 473);
            this.tabMain.TabIndex = 0;
            this.tabMain.Visible = false;
            // 
            // tabSpriteEdit
            // 
            this.tabSpriteEdit.BackColor = System.Drawing.SystemColors.Control;
            this.tabSpriteEdit.Controls.Add(this.tpnlSprite);
            this.tabSpriteEdit.Location = new System.Drawing.Point(4, 22);
            this.tabSpriteEdit.Name = "tabSpriteEdit";
            this.tabSpriteEdit.Padding = new System.Windows.Forms.Padding(3);
            this.tabSpriteEdit.Size = new System.Drawing.Size(560, 447);
            this.tabSpriteEdit.TabIndex = 0;
            this.tabSpriteEdit.Text = "Meta Sprite Edit";
            // 
            // tpnlSprite
            // 
            this.tpnlSprite.ColumnCount = 2;
            this.tpnlSprite.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlSprite.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.tpnlSprite.Controls.Add(this.pnlMetaSpriteProperties, 1, 0);
            this.tpnlSprite.Controls.Add(this.pnlSpriteEditorContainer, 0, 0);
            this.tpnlSprite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlSprite.Location = new System.Drawing.Point(3, 3);
            this.tpnlSprite.Name = "tpnlSprite";
            this.tpnlSprite.RowCount = 1;
            this.tpnlSprite.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlSprite.Size = new System.Drawing.Size(554, 441);
            this.tpnlSprite.TabIndex = 0;
            // 
            // pnlMetaSpriteProperties
            // 
            this.pnlMetaSpriteProperties.BackColor = System.Drawing.SystemColors.Control;
            this.pnlMetaSpriteProperties.Controls.Add(this.tpnlMetaSpriteOptions);
            this.pnlMetaSpriteProperties.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMetaSpriteProperties.Location = new System.Drawing.Point(356, 0);
            this.pnlMetaSpriteProperties.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMetaSpriteProperties.Name = "pnlMetaSpriteProperties";
            this.pnlMetaSpriteProperties.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlMetaSpriteProperties.Size = new System.Drawing.Size(198, 441);
            this.pnlMetaSpriteProperties.TabIndex = 4;
            // 
            // tpnlMetaSpriteOptions
            // 
            this.tpnlMetaSpriteOptions.ColumnCount = 1;
            this.tpnlMetaSpriteOptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlMetaSpriteOptions.Controls.Add(this.btnFrameOptions, 0, 0);
            this.tpnlMetaSpriteOptions.Controls.Add(this.tabSpritesRects, 0, 3);
            this.tpnlMetaSpriteOptions.Controls.Add(this.lblName, 0, 1);
            this.tpnlMetaSpriteOptions.Controls.Add(this.txtName, 0, 2);
            this.tpnlMetaSpriteOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlMetaSpriteOptions.Location = new System.Drawing.Point(8, 0);
            this.tpnlMetaSpriteOptions.Name = "tpnlMetaSpriteOptions";
            this.tpnlMetaSpriteOptions.RowCount = 4;
            this.tpnlMetaSpriteOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSpriteOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tpnlMetaSpriteOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlMetaSpriteOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlMetaSpriteOptions.Size = new System.Drawing.Size(190, 441);
            this.tpnlMetaSpriteOptions.TabIndex = 22;
            // 
            // btnFrameOptions
            // 
            this.btnFrameOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFrameOptions.Location = new System.Drawing.Point(2, 0);
            this.btnFrameOptions.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnFrameOptions.Name = "btnFrameOptions";
            this.btnFrameOptions.Size = new System.Drawing.Size(186, 24);
            this.btnFrameOptions.TabIndex = 2;
            this.btnFrameOptions.Text = "Frame Options";
            this.btnFrameOptions.UseVisualStyleBackColor = true;
            this.btnFrameOptions.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // tabSpritesRects
            // 
            this.tabSpritesRects.Controls.Add(this.tabSprites);
            this.tabSpritesRects.Controls.Add(this.tabTiles);
            this.tabSpritesRects.Controls.Add(this.tabCollisions);
            this.tabSpritesRects.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSpritesRects.Location = new System.Drawing.Point(3, 69);
            this.tabSpritesRects.Name = "tabSpritesRects";
            this.tabSpritesRects.SelectedIndex = 0;
            this.tabSpritesRects.Size = new System.Drawing.Size(184, 369);
            this.tabSpritesRects.TabIndex = 21;
            // 
            // tabSprites
            // 
            this.tabSprites.BackColor = System.Drawing.SystemColors.Control;
            this.tabSprites.Controls.Add(this.lstSprites);
            this.tabSprites.Controls.Add(this.pnlSpriteProperties);
            this.tabSprites.Location = new System.Drawing.Point(4, 22);
            this.tabSprites.Name = "tabSprites";
            this.tabSprites.Padding = new System.Windows.Forms.Padding(3);
            this.tabSprites.Size = new System.Drawing.Size(176, 343);
            this.tabSprites.TabIndex = 0;
            this.tabSprites.Text = "Sprites";
            // 
            // lstSprites
            // 
            this.lstSprites.DisableHighlighting = false;
            this.lstSprites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSprites.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstSprites.FormattingEnabled = true;
            this.lstSprites.HorizontalExtent = 166;
            this.lstSprites.IntegralHeight = false;
            this.lstSprites.Location = new System.Drawing.Point(3, 160);
            this.lstSprites.Name = "lstSprites";
            this.lstSprites.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstSprites.Size = new System.Drawing.Size(170, 180);
            this.lstSprites.TabIndex = 19;
            this.lstSprites.TextOffsetX = 2;
            this.lstSprites.TextOffsetY = 0;
            this.lstSprites.SelectedIndexChanged += new System.EventHandler(this.lstSprites_SelectedIndexChanged);
            // 
            // pnlSpriteProperties
            // 
            this.pnlSpriteProperties.Controls.Add(this.lblAdjustSelected);
            this.pnlSpriteProperties.Controls.Add(this.btnSpritePaste);
            this.pnlSpriteProperties.Controls.Add(this.lblSpriteTileID);
            this.pnlSpriteProperties.Controls.Add(this.btnUp);
            this.pnlSpriteProperties.Controls.Add(this.nudSpriteTileID);
            this.pnlSpriteProperties.Controls.Add(this.btnSpriteCopy);
            this.pnlSpriteProperties.Controls.Add(this.nudSpriteY);
            this.pnlSpriteProperties.Controls.Add(this.btnRight);
            this.pnlSpriteProperties.Controls.Add(this.btnDown);
            this.pnlSpriteProperties.Controls.Add(this.lblSpriteY);
            this.pnlSpriteProperties.Controls.Add(this.btnLeft);
            this.pnlSpriteProperties.Controls.Add(this.nudSpriteX);
            this.pnlSpriteProperties.Controls.Add(this.btnRemoveSelection);
            this.pnlSpriteProperties.Controls.Add(this.lblSpriteX);
            this.pnlSpriteProperties.Controls.Add(this.btnSelectionMoveUpList);
            this.pnlSpriteProperties.Controls.Add(this.btnSelectionMoveDownList);
            this.pnlSpriteProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSpriteProperties.Location = new System.Drawing.Point(3, 3);
            this.pnlSpriteProperties.Name = "pnlSpriteProperties";
            this.pnlSpriteProperties.Size = new System.Drawing.Size(170, 157);
            this.pnlSpriteProperties.TabIndex = 24;
            // 
            // lblAdjustSelected
            // 
            this.lblAdjustSelected.AutoSize = true;
            this.lblAdjustSelected.Location = new System.Drawing.Point(8, 41);
            this.lblAdjustSelected.Margin = new System.Windows.Forms.Padding(0);
            this.lblAdjustSelected.Name = "lblAdjustSelected";
            this.lblAdjustSelected.Size = new System.Drawing.Size(89, 13);
            this.lblAdjustSelected.TabIndex = 31;
            this.lblAdjustSelected.Text = "Adjust Selected:";
            this.lblAdjustSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSpritePaste
            // 
            this.btnSpritePaste.Location = new System.Drawing.Point(87, 104);
            this.btnSpritePaste.Margin = new System.Windows.Forms.Padding(0);
            this.btnSpritePaste.Name = "btnSpritePaste";
            this.btnSpritePaste.Size = new System.Drawing.Size(80, 23);
            this.btnSpritePaste.TabIndex = 30;
            this.btnSpritePaste.Text = "Paste";
            this.tipMain.SetToolTip(this.btnSpritePaste, "Paste Selected");
            this.btnSpritePaste.UseVisualStyleBackColor = true;
            this.btnSpritePaste.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // lblSpriteTileID
            // 
            this.lblSpriteTileID.AutoSize = true;
            this.lblSpriteTileID.Location = new System.Drawing.Point(120, 0);
            this.lblSpriteTileID.Margin = new System.Windows.Forms.Padding(0);
            this.lblSpriteTileID.Name = "lblSpriteTileID";
            this.lblSpriteTileID.Size = new System.Drawing.Size(41, 13);
            this.lblSpriteTileID.TabIndex = 28;
            this.lblSpriteTileID.Text = "Tile ID:";
            this.lblSpriteTileID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnUp
            // 
            this.btnUp.Location = new System.Drawing.Point(47, 56);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(40, 23);
            this.btnUp.TabIndex = 28;
            this.btnUp.Text = "U";
            this.tipMain.SetToolTip(this.btnUp, "Move A Pixel Up");
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // nudSpriteTileID
            // 
            this.nudSpriteTileID.Location = new System.Drawing.Point(120, 16);
            this.nudSpriteTileID.Maximum = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.nudSpriteTileID.Name = "nudSpriteTileID";
            this.nudSpriteTileID.Size = new System.Drawing.Size(48, 22);
            this.nudSpriteTileID.TabIndex = 27;
            this.nudSpriteTileID.ValueChanged += new System.EventHandler(this.nudMetaSprite_ValueChanged);
            // 
            // btnSpriteCopy
            // 
            this.btnSpriteCopy.Location = new System.Drawing.Point(7, 104);
            this.btnSpriteCopy.Margin = new System.Windows.Forms.Padding(0);
            this.btnSpriteCopy.Name = "btnSpriteCopy";
            this.btnSpriteCopy.Size = new System.Drawing.Size(80, 23);
            this.btnSpriteCopy.TabIndex = 29;
            this.btnSpriteCopy.Text = "Copy";
            this.tipMain.SetToolTip(this.btnSpriteCopy, "Copy Selected");
            this.btnSpriteCopy.UseVisualStyleBackColor = true;
            this.btnSpriteCopy.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // nudSpriteY
            // 
            this.nudSpriteY.Location = new System.Drawing.Point(64, 16);
            this.nudSpriteY.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudSpriteY.Minimum = new decimal(new int[] {
            128,
            0,
            0,
            -2147483648});
            this.nudSpriteY.Name = "nudSpriteY";
            this.nudSpriteY.Size = new System.Drawing.Size(48, 22);
            this.nudSpriteY.TabIndex = 23;
            this.nudSpriteY.ValueChanged += new System.EventHandler(this.nudMetaSprite_ValueChanged);
            // 
            // btnRight
            // 
            this.btnRight.Location = new System.Drawing.Point(127, 56);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(40, 23);
            this.btnRight.TabIndex = 30;
            this.btnRight.Text = "R";
            this.tipMain.SetToolTip(this.btnRight, "Move A Pixel Right");
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnDown
            // 
            this.btnDown.Location = new System.Drawing.Point(87, 56);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(40, 23);
            this.btnDown.TabIndex = 29;
            this.btnDown.Text = "D";
            this.tipMain.SetToolTip(this.btnDown, "Move A Pixel Down");
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // lblSpriteY
            // 
            this.lblSpriteY.AutoSize = true;
            this.lblSpriteY.Location = new System.Drawing.Point(64, 0);
            this.lblSpriteY.Margin = new System.Windows.Forms.Padding(0);
            this.lblSpriteY.Name = "lblSpriteY";
            this.lblSpriteY.Size = new System.Drawing.Size(15, 13);
            this.lblSpriteY.TabIndex = 22;
            this.lblSpriteY.Text = "Y:";
            this.lblSpriteY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLeft
            // 
            this.btnLeft.Location = new System.Drawing.Point(7, 56);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(40, 23);
            this.btnLeft.TabIndex = 27;
            this.btnLeft.Text = "L";
            this.tipMain.SetToolTip(this.btnLeft, "Move A Pixel Left");
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // nudSpriteX
            // 
            this.nudSpriteX.Location = new System.Drawing.Point(8, 16);
            this.nudSpriteX.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudSpriteX.Minimum = new decimal(new int[] {
            128,
            0,
            0,
            -2147483648});
            this.nudSpriteX.Name = "nudSpriteX";
            this.nudSpriteX.Size = new System.Drawing.Size(48, 22);
            this.nudSpriteX.TabIndex = 21;
            this.nudSpriteX.ValueChanged += new System.EventHandler(this.nudMetaSprite_ValueChanged);
            // 
            // btnRemoveSelection
            // 
            this.btnRemoveSelection.Location = new System.Drawing.Point(7, 128);
            this.btnRemoveSelection.Margin = new System.Windows.Forms.Padding(0);
            this.btnRemoveSelection.Name = "btnRemoveSelection";
            this.btnRemoveSelection.Size = new System.Drawing.Size(160, 23);
            this.btnRemoveSelection.TabIndex = 26;
            this.btnRemoveSelection.Text = "Remove Selected";
            this.btnRemoveSelection.UseVisualStyleBackColor = true;
            this.btnRemoveSelection.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // lblSpriteX
            // 
            this.lblSpriteX.AutoSize = true;
            this.lblSpriteX.Location = new System.Drawing.Point(8, 0);
            this.lblSpriteX.Margin = new System.Windows.Forms.Padding(0);
            this.lblSpriteX.Name = "lblSpriteX";
            this.lblSpriteX.Size = new System.Drawing.Size(16, 13);
            this.lblSpriteX.TabIndex = 20;
            this.lblSpriteX.Text = "X:";
            this.lblSpriteX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSelectionMoveUpList
            // 
            this.btnSelectionMoveUpList.Location = new System.Drawing.Point(7, 80);
            this.btnSelectionMoveUpList.Margin = new System.Windows.Forms.Padding(0);
            this.btnSelectionMoveUpList.Name = "btnSelectionMoveUpList";
            this.btnSelectionMoveUpList.Size = new System.Drawing.Size(80, 23);
            this.btnSelectionMoveUpList.TabIndex = 24;
            this.btnSelectionMoveUpList.Text = "Up List";
            this.tipMain.SetToolTip(this.btnSelectionMoveUpList, "Move Selected Up The List");
            this.btnSelectionMoveUpList.UseVisualStyleBackColor = true;
            this.btnSelectionMoveUpList.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnSelectionMoveDownList
            // 
            this.btnSelectionMoveDownList.Location = new System.Drawing.Point(87, 80);
            this.btnSelectionMoveDownList.Margin = new System.Windows.Forms.Padding(0);
            this.btnSelectionMoveDownList.Name = "btnSelectionMoveDownList";
            this.btnSelectionMoveDownList.Size = new System.Drawing.Size(80, 23);
            this.btnSelectionMoveDownList.TabIndex = 25;
            this.btnSelectionMoveDownList.Text = "Down List";
            this.tipMain.SetToolTip(this.btnSelectionMoveDownList, "Move Selected Down The List");
            this.btnSelectionMoveDownList.UseVisualStyleBackColor = true;
            this.btnSelectionMoveDownList.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // tabTiles
            // 
            this.tabTiles.BackColor = System.Drawing.SystemColors.Control;
            this.tabTiles.Controls.Add(this.pnlTiles);
            this.tabTiles.Location = new System.Drawing.Point(4, 22);
            this.tabTiles.Name = "tabTiles";
            this.tabTiles.Padding = new System.Windows.Forms.Padding(3);
            this.tabTiles.Size = new System.Drawing.Size(176, 343);
            this.tabTiles.TabIndex = 2;
            this.tabTiles.Text = "Tiles";
            // 
            // pnlTiles
            // 
            this.pnlTiles.AllowSelection = true;
            this.pnlTiles.AutoScroll = true;
            this.pnlTiles.AutoScrollMinSize = new System.Drawing.Size(459, 960);
            this.pnlTiles.Canvas = new System.Drawing.Size(8, 8);
            this.pnlTiles.Centered = false;
            this.pnlTiles.ClearTileId = true;
            this.pnlTiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTiles.HatchBackColor = System.Drawing.Color.DarkGray;
            this.pnlTiles.HatchForeColor = System.Drawing.Color.White;
            this.pnlTiles.HatchStyle = System.Drawing.Drawing2D.HatchStyle.OutlinedDiamond;
            this.pnlTiles.Image = null;
            this.pnlTiles.ImageAlpha = 1F;
            this.pnlTiles.ImageScale = 3;
            this.pnlTiles.Indexed = false;
            this.pnlTiles.InvertGridColor = false;
            this.pnlTiles.Location = new System.Drawing.Point(3, 3);
            this.pnlTiles.MinimumScale = 1;
            this.pnlTiles.MinimumSize = new System.Drawing.Size(158, 168);
            this.pnlTiles.Name = "pnlTiles";
            this.pnlTiles.Offset = 0;
            this.pnlTiles.Size = new System.Drawing.Size(170, 337);
            this.pnlTiles.SnapSize = new System.Drawing.Size(8, 8);
            this.pnlTiles.TabIndex = 33;
            this.pnlTiles.TileCount = 0;
            this.pnlTiles.TileID = 0;
            this.pnlTiles.UseCanvas = false;
            this.pnlTiles.UseGrid = true;
            this.pnlTiles.UseHatch = true;
            this.pnlTiles.UseMouseWheelScaling = false;
            this.pnlTiles.UseOffset = true;
            this.pnlTiles.TileSelectionChanged += new SMSTileStudio.Controls.TilesControl.TileSelectionHandler(this.pnlTiles_TileSelectionChanged);
            // 
            // tabCollisions
            // 
            this.tabCollisions.BackColor = System.Drawing.SystemColors.Control;
            this.tabCollisions.Controls.Add(this.lstCollisions);
            this.tabCollisions.Controls.Add(this.pnlCollisionProperties);
            this.tabCollisions.Location = new System.Drawing.Point(4, 22);
            this.tabCollisions.Name = "tabCollisions";
            this.tabCollisions.Padding = new System.Windows.Forms.Padding(3);
            this.tabCollisions.Size = new System.Drawing.Size(176, 343);
            this.tabCollisions.TabIndex = 1;
            this.tabCollisions.Text = "Collisions";
            // 
            // lstCollisions
            // 
            this.lstCollisions.DisableHighlighting = false;
            this.lstCollisions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstCollisions.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstCollisions.FormattingEnabled = true;
            this.lstCollisions.HorizontalExtent = 166;
            this.lstCollisions.IntegralHeight = false;
            this.lstCollisions.Location = new System.Drawing.Point(3, 88);
            this.lstCollisions.Name = "lstCollisions";
            this.lstCollisions.Size = new System.Drawing.Size(170, 252);
            this.lstCollisions.TabIndex = 20;
            this.lstCollisions.TextOffsetX = 2;
            this.lstCollisions.TextOffsetY = 0;
            this.lstCollisions.SelectedIndexChanged += new System.EventHandler(this.lstCollisions_SelectedIndexChanged);
            // 
            // pnlCollisionProperties
            // 
            this.pnlCollisionProperties.Controls.Add(this.nudCollisionType);
            this.pnlCollisionProperties.Controls.Add(this.lblCollisionHeight);
            this.pnlCollisionProperties.Controls.Add(this.lblCollisionType);
            this.pnlCollisionProperties.Controls.Add(this.nudCollisionY);
            this.pnlCollisionProperties.Controls.Add(this.nudCollisionHeight);
            this.pnlCollisionProperties.Controls.Add(this.lblCollisionWidth);
            this.pnlCollisionProperties.Controls.Add(this.lblCollisionY);
            this.pnlCollisionProperties.Controls.Add(this.nudCollisionWidth);
            this.pnlCollisionProperties.Controls.Add(this.nudCollisionX);
            this.pnlCollisionProperties.Controls.Add(this.lblCollisionX);
            this.pnlCollisionProperties.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCollisionProperties.Location = new System.Drawing.Point(3, 3);
            this.pnlCollisionProperties.Name = "pnlCollisionProperties";
            this.pnlCollisionProperties.Size = new System.Drawing.Size(170, 85);
            this.pnlCollisionProperties.TabIndex = 25;
            // 
            // nudCollisionType
            // 
            this.nudCollisionType.Location = new System.Drawing.Point(32, 8);
            this.nudCollisionType.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCollisionType.Name = "nudCollisionType";
            this.nudCollisionType.Size = new System.Drawing.Size(136, 22);
            this.nudCollisionType.TabIndex = 27;
            // 
            // lblCollisionHeight
            // 
            this.lblCollisionHeight.AutoSize = true;
            this.lblCollisionHeight.Location = new System.Drawing.Point(99, 61);
            this.lblCollisionHeight.Margin = new System.Windows.Forms.Padding(0);
            this.lblCollisionHeight.Name = "lblCollisionHeight";
            this.lblCollisionHeight.Size = new System.Drawing.Size(18, 13);
            this.lblCollisionHeight.TabIndex = 11;
            this.lblCollisionHeight.Text = "H:";
            this.lblCollisionHeight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCollisionType
            // 
            this.lblCollisionType.AutoSize = true;
            this.lblCollisionType.Location = new System.Drawing.Point(0, 10);
            this.lblCollisionType.Margin = new System.Windows.Forms.Padding(0);
            this.lblCollisionType.Name = "lblCollisionType";
            this.lblCollisionType.Size = new System.Drawing.Size(32, 13);
            this.lblCollisionType.TabIndex = 24;
            this.lblCollisionType.Text = "Type:";
            this.lblCollisionType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudCollisionY
            // 
            this.nudCollisionY.Location = new System.Drawing.Point(120, 32);
            this.nudCollisionY.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCollisionY.Minimum = new decimal(new int[] {
            128,
            0,
            0,
            -2147483648});
            this.nudCollisionY.Name = "nudCollisionY";
            this.nudCollisionY.Size = new System.Drawing.Size(48, 22);
            this.nudCollisionY.TabIndex = 23;
            // 
            // nudCollisionHeight
            // 
            this.nudCollisionHeight.Location = new System.Drawing.Point(120, 56);
            this.nudCollisionHeight.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCollisionHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCollisionHeight.Name = "nudCollisionHeight";
            this.nudCollisionHeight.Size = new System.Drawing.Size(48, 22);
            this.nudCollisionHeight.TabIndex = 12;
            this.nudCollisionHeight.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // lblCollisionWidth
            // 
            this.lblCollisionWidth.AutoSize = true;
            this.lblCollisionWidth.Location = new System.Drawing.Point(0, 61);
            this.lblCollisionWidth.Margin = new System.Windows.Forms.Padding(0);
            this.lblCollisionWidth.Name = "lblCollisionWidth";
            this.lblCollisionWidth.Size = new System.Drawing.Size(21, 13);
            this.lblCollisionWidth.TabIndex = 9;
            this.lblCollisionWidth.Text = "W:";
            this.lblCollisionWidth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCollisionY
            // 
            this.lblCollisionY.AutoSize = true;
            this.lblCollisionY.Location = new System.Drawing.Point(99, 35);
            this.lblCollisionY.Margin = new System.Windows.Forms.Padding(0);
            this.lblCollisionY.Name = "lblCollisionY";
            this.lblCollisionY.Size = new System.Drawing.Size(15, 13);
            this.lblCollisionY.TabIndex = 22;
            this.lblCollisionY.Text = "Y:";
            this.lblCollisionY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudCollisionWidth
            // 
            this.nudCollisionWidth.Location = new System.Drawing.Point(32, 56);
            this.nudCollisionWidth.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCollisionWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCollisionWidth.Name = "nudCollisionWidth";
            this.nudCollisionWidth.Size = new System.Drawing.Size(48, 22);
            this.nudCollisionWidth.TabIndex = 10;
            this.nudCollisionWidth.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // nudCollisionX
            // 
            this.nudCollisionX.Location = new System.Drawing.Point(32, 32);
            this.nudCollisionX.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudCollisionX.Name = "nudCollisionX";
            this.nudCollisionX.Size = new System.Drawing.Size(48, 22);
            this.nudCollisionX.TabIndex = 21;
            // 
            // lblCollisionX
            // 
            this.lblCollisionX.AutoSize = true;
            this.lblCollisionX.Location = new System.Drawing.Point(0, 35);
            this.lblCollisionX.Margin = new System.Windows.Forms.Padding(0);
            this.lblCollisionX.Name = "lblCollisionX";
            this.lblCollisionX.Size = new System.Drawing.Size(16, 13);
            this.lblCollisionX.TabIndex = 20;
            this.lblCollisionX.Text = "X:";
            this.lblCollisionX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(2, 26);
            this.lblName.Margin = new System.Windows.Forms.Padding(2);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(186, 14);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Meta Sprite Name:";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtName
            // 
            this.txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtName.Location = new System.Drawing.Point(2, 44);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.MaxLength = 50;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(186, 22);
            this.txtName.TabIndex = 1;
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            this.txtName.Leave += new System.EventHandler(this.txtName_Leave);
            // 
            // pnlSpriteEditorContainer
            // 
            this.pnlSpriteEditorContainer.Controls.Add(this.pnlMetaSpriteEdit);
            this.pnlSpriteEditorContainer.Controls.Add(this.pnlPosition);
            this.pnlSpriteEditorContainer.Controls.Add(this.pnlTools);
            this.pnlSpriteEditorContainer.Controls.Add(this.pnlInfo);
            this.pnlSpriteEditorContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSpriteEditorContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlSpriteEditorContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSpriteEditorContainer.Name = "pnlSpriteEditorContainer";
            this.pnlSpriteEditorContainer.Size = new System.Drawing.Size(356, 441);
            this.pnlSpriteEditorContainer.TabIndex = 5;
            // 
            // pnlMetaSpriteEdit
            // 
            this.pnlMetaSpriteEdit.AutoScroll = true;
            this.pnlMetaSpriteEdit.AutoScrollMinSize = new System.Drawing.Size(356, 326);
            this.pnlMetaSpriteEdit.BackColor = System.Drawing.Color.Gray;
            this.pnlMetaSpriteEdit.Canvas = new System.Drawing.Size(8, 8);
            this.pnlMetaSpriteEdit.Centered = true;
            this.pnlMetaSpriteEdit.CtrlHeld = false;
            this.pnlMetaSpriteEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMetaSpriteEdit.EditMode = SMSTileStudio.Data.MetaSpriteEditType.Sprites;
            this.pnlMetaSpriteEdit.HatchBackColor = System.Drawing.Color.DarkGray;
            this.pnlMetaSpriteEdit.HatchForeColor = System.Drawing.Color.White;
            this.pnlMetaSpriteEdit.HatchStyle = System.Drawing.Drawing2D.HatchStyle.OutlinedDiamond;
            this.pnlMetaSpriteEdit.Image = null;
            this.pnlMetaSpriteEdit.ImageAlpha = 1F;
            this.pnlMetaSpriteEdit.ImageScale = 1;
            this.pnlMetaSpriteEdit.InvertGridColor = false;
            this.pnlMetaSpriteEdit.Location = new System.Drawing.Point(0, 46);
            this.pnlMetaSpriteEdit.MinimumScale = 1;
            this.pnlMetaSpriteEdit.Name = "pnlMetaSpriteEdit";
            this.pnlMetaSpriteEdit.SelectedSprites = null;
            this.pnlMetaSpriteEdit.ShowCollisions = true;
            this.pnlMetaSpriteEdit.ShowOrigin = true;
            this.pnlMetaSpriteEdit.ShowSprites = true;
            this.pnlMetaSpriteEdit.ShowTransparent = true;
            this.pnlMetaSpriteEdit.Size = new System.Drawing.Size(356, 326);
            this.pnlMetaSpriteEdit.SnapSize = new System.Drawing.Size(8, 8);
            this.pnlMetaSpriteEdit.SnapToGrid = true;
            this.pnlMetaSpriteEdit.TabIndex = 7;
            this.pnlMetaSpriteEdit.TileID = 0;
            this.pnlMetaSpriteEdit.UseCanvas = false;
            this.pnlMetaSpriteEdit.UseGrid = true;
            this.pnlMetaSpriteEdit.UseHatch = false;
            this.pnlMetaSpriteEdit.UseMouseWheelScaling = true;
            this.pnlMetaSpriteEdit.SpritesChanged += new SMSTileStudio.Controls.MetaSpriteControl.SpritesChangedHandler(this.pnlMetaSpriteEdit_MetaSpriteChanged);
            this.pnlMetaSpriteEdit.SpriteAdded += new SMSTileStudio.Controls.MetaSpriteControl.SpriteAddedHandler(this.pnlMetaSpriteEdit_MetaSpriteAdded);
            this.pnlMetaSpriteEdit.SpriteRemoved += new SMSTileStudio.Controls.MetaSpriteControl.SpriteRemovedHandler(this.pnlMetaSpriteEdit_SpriteRemoved);
            this.pnlMetaSpriteEdit.PositionChanged += new SMSTileStudio.Controls.MetaSpriteControl.PositionChangedHandler(this.pnlMetaSpriteEdit_PositionChanged);
            // 
            // pnlPosition
            // 
            this.pnlPosition.Controls.Add(this.lblPosition);
            this.pnlPosition.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPosition.Location = new System.Drawing.Point(0, 372);
            this.pnlPosition.Name = "pnlPosition";
            this.pnlPosition.Size = new System.Drawing.Size(356, 17);
            this.pnlPosition.TabIndex = 8;
            // 
            // lblPosition
            // 
            this.lblPosition.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblPosition.Location = new System.Drawing.Point(0, 0);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(356, 17);
            this.lblPosition.TabIndex = 4;
            this.lblPosition.Text = "Position:";
            this.lblPosition.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTools
            // 
            this.pnlTools.AutoSize = true;
            this.pnlTools.Controls.Add(this.chkSprites);
            this.pnlTools.Controls.Add(this.chkCollisions);
            this.pnlTools.Controls.Add(this.chkShowOrigin);
            this.pnlTools.Controls.Add(this.chkTransparent);
            this.pnlTools.Controls.Add(this.chkGrid);
            this.pnlTools.Controls.Add(this.chkGridSnap);
            this.pnlTools.Controls.Add(this.chkMetaSpriteInvertGrids);
            this.pnlTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTools.Location = new System.Drawing.Point(0, 0);
            this.pnlTools.Name = "pnlTools";
            this.pnlTools.Size = new System.Drawing.Size(356, 46);
            this.pnlTools.TabIndex = 6;
            // 
            // chkSprites
            // 
            this.chkSprites.AutoSize = true;
            this.chkSprites.Checked = true;
            this.chkSprites.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSprites.Location = new System.Drawing.Point(3, 3);
            this.chkSprites.Name = "chkSprites";
            this.chkSprites.Size = new System.Drawing.Size(61, 17);
            this.chkSprites.TabIndex = 2;
            this.chkSprites.Text = "Sprites";
            this.tipMain.SetToolTip(this.chkSprites, "Show Selected Sprites (S)");
            this.chkSprites.UseVisualStyleBackColor = true;
            this.chkSprites.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkCollisions
            // 
            this.chkCollisions.AutoSize = true;
            this.chkCollisions.Checked = true;
            this.chkCollisions.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCollisions.Location = new System.Drawing.Point(70, 3);
            this.chkCollisions.Name = "chkCollisions";
            this.chkCollisions.Size = new System.Drawing.Size(76, 17);
            this.chkCollisions.TabIndex = 3;
            this.chkCollisions.Text = "Collisions";
            this.tipMain.SetToolTip(this.chkCollisions, "Show Selected Collisions (R)");
            this.chkCollisions.UseVisualStyleBackColor = true;
            this.chkCollisions.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkShowOrigin
            // 
            this.chkShowOrigin.AutoSize = true;
            this.chkShowOrigin.Checked = true;
            this.chkShowOrigin.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowOrigin.Location = new System.Drawing.Point(152, 3);
            this.chkShowOrigin.Name = "chkShowOrigin";
            this.chkShowOrigin.Size = new System.Drawing.Size(59, 17);
            this.chkShowOrigin.TabIndex = 4;
            this.chkShowOrigin.Text = "Origin";
            this.tipMain.SetToolTip(this.chkShowOrigin, "Show Origin (O)");
            this.chkShowOrigin.UseVisualStyleBackColor = true;
            this.chkShowOrigin.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkTransparent
            // 
            this.chkTransparent.AutoSize = true;
            this.chkTransparent.Checked = true;
            this.chkTransparent.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTransparent.Location = new System.Drawing.Point(217, 3);
            this.chkTransparent.Name = "chkTransparent";
            this.chkTransparent.Size = new System.Drawing.Size(86, 17);
            this.chkTransparent.TabIndex = 5;
            this.chkTransparent.Text = "Transparent";
            this.tipMain.SetToolTip(this.chkTransparent, "Show Transparent Color (T)");
            this.chkTransparent.UseVisualStyleBackColor = true;
            this.chkTransparent.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkGrid
            // 
            this.chkGrid.AutoSize = true;
            this.chkGrid.Checked = true;
            this.chkGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGrid.Location = new System.Drawing.Point(3, 26);
            this.chkGrid.Name = "chkGrid";
            this.chkGrid.Size = new System.Drawing.Size(48, 17);
            this.chkGrid.TabIndex = 1;
            this.chkGrid.Text = "Grid";
            this.tipMain.SetToolTip(this.chkGrid, "Show Grid (G)");
            this.chkGrid.UseVisualStyleBackColor = true;
            this.chkGrid.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkGridSnap
            // 
            this.chkGridSnap.AutoSize = true;
            this.chkGridSnap.Checked = true;
            this.chkGridSnap.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkGridSnap.Location = new System.Drawing.Point(57, 26);
            this.chkGridSnap.Name = "chkGridSnap";
            this.chkGridSnap.Size = new System.Drawing.Size(77, 17);
            this.chkGridSnap.TabIndex = 0;
            this.chkGridSnap.Text = "Grid Snap";
            this.tipMain.SetToolTip(this.chkGridSnap, "Snap Sprite To Grid (N)");
            this.chkGridSnap.UseVisualStyleBackColor = true;
            this.chkGridSnap.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkMetaSpriteInvertGrids
            // 
            this.chkMetaSpriteInvertGrids.AutoSize = true;
            this.chkMetaSpriteInvertGrids.Location = new System.Drawing.Point(140, 26);
            this.chkMetaSpriteInvertGrids.Name = "chkMetaSpriteInvertGrids";
            this.chkMetaSpriteInvertGrids.Size = new System.Drawing.Size(85, 17);
            this.chkMetaSpriteInvertGrids.TabIndex = 34;
            this.chkMetaSpriteInvertGrids.Text = "Invert Grids";
            this.tipMain.SetToolTip(this.chkMetaSpriteInvertGrids, "Toggle Grid Color (C)");
            this.chkMetaSpriteInvertGrids.UseVisualStyleBackColor = true;
            this.chkMetaSpriteInvertGrids.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // pnlInfo
            // 
            this.pnlInfo.AutoSize = true;
            this.pnlInfo.Controls.Add(this.lblInfo);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInfo.Location = new System.Drawing.Point(0, 389);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(356, 52);
            this.pnlInfo.TabIndex = 10;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfo.Location = new System.Drawing.Point(3, 0);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(350, 52);
            this.lblInfo.TabIndex = 9;
            this.lblInfo.Text = resources.GetString("lblInfo.Text");
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabTilesetEdit
            // 
            this.tabTilesetEdit.BackColor = System.Drawing.SystemColors.Control;
            this.tabTilesetEdit.Controls.Add(this.tpnlTileset);
            this.tabTilesetEdit.Location = new System.Drawing.Point(4, 22);
            this.tabTilesetEdit.Name = "tabTilesetEdit";
            this.tabTilesetEdit.Padding = new System.Windows.Forms.Padding(3);
            this.tabTilesetEdit.Size = new System.Drawing.Size(560, 447);
            this.tabTilesetEdit.TabIndex = 1;
            this.tabTilesetEdit.Text = "Tileset Edit";
            // 
            // tpnlTileset
            // 
            this.tpnlTileset.ColumnCount = 2;
            this.tpnlTileset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlTileset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tpnlTileset.Controls.Add(this.tpnlTilesetOptions, 1, 0);
            this.tpnlTileset.Controls.Add(this.pnlTilesetEditContainer, 0, 0);
            this.tpnlTileset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlTileset.Location = new System.Drawing.Point(3, 3);
            this.tpnlTileset.Name = "tpnlTileset";
            this.tpnlTileset.RowCount = 1;
            this.tpnlTileset.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlTileset.Size = new System.Drawing.Size(554, 441);
            this.tpnlTileset.TabIndex = 0;
            // 
            // tpnlTilesetOptions
            // 
            this.tpnlTilesetOptions.ColumnCount = 1;
            this.tpnlTilesetOptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tpnlTilesetOptions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tpnlTilesetOptions.Controls.Add(this.pnlSelectedTile, 0, 7);
            this.tpnlTilesetOptions.Controls.Add(this.btnTilesetOptions, 0, 0);
            this.tpnlTilesetOptions.Controls.Add(this.btnSwapSelectedPixel, 0, 8);
            this.tpnlTilesetOptions.Controls.Add(this.pnlSprPalette, 0, 5);
            this.tpnlTilesetOptions.Controls.Add(this.lblTilesetCompression, 0, 1);
            this.tpnlTilesetOptions.Controls.Add(this.lblSelectedTile, 0, 6);
            this.tpnlTilesetOptions.Controls.Add(this.cbTilesetCompression, 0, 2);
            this.tpnlTilesetOptions.Controls.Add(this.cbSprPalette, 0, 4);
            this.tpnlTilesetOptions.Controls.Add(this.lblSprPalette, 0, 3);
            this.tpnlTilesetOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnlTilesetOptions.Location = new System.Drawing.Point(377, 3);
            this.tpnlTilesetOptions.Name = "tpnlTilesetOptions";
            this.tpnlTilesetOptions.RowCount = 10;
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlTilesetOptions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnlTilesetOptions.Size = new System.Drawing.Size(174, 435);
            this.tpnlTilesetOptions.TabIndex = 22;
            // 
            // pnlSelectedTile
            // 
            this.pnlSelectedTile.AutoScroll = true;
            this.pnlSelectedTile.AutoScrollMinSize = new System.Drawing.Size(144, 144);
            this.pnlSelectedTile.Canvas = new System.Drawing.Size(8, 8);
            this.pnlSelectedTile.Centered = false;
            this.tpnlTilesetOptions.SetColumnSpan(this.pnlSelectedTile, 2);
            this.pnlSelectedTile.HatchBackColor = System.Drawing.Color.DarkGray;
            this.pnlSelectedTile.HatchForeColor = System.Drawing.Color.White;
            this.pnlSelectedTile.HatchStyle = System.Drawing.Drawing2D.HatchStyle.OutlinedDiamond;
            this.pnlSelectedTile.Image = null;
            this.pnlSelectedTile.ImageAlpha = 1F;
            this.pnlSelectedTile.ImageScale = 1;
            this.pnlSelectedTile.Location = new System.Drawing.Point(16, 166);
            this.pnlSelectedTile.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.pnlSelectedTile.MinimumScale = 1;
            this.pnlSelectedTile.Name = "pnlSelectedTile";
            this.pnlSelectedTile.Palette = ((System.Collections.Generic.List<System.Drawing.Color>)(resources.GetObject("pnlSelectedTile.Palette")));
            this.pnlSelectedTile.Pixels = ((System.Collections.Generic.List<byte>)(resources.GetObject("pnlSelectedTile.Pixels")));
            this.pnlSelectedTile.SelectedColor = ((byte)(255));
            this.pnlSelectedTile.SelectedTileID = 0;
            this.pnlSelectedTile.Size = new System.Drawing.Size(144, 144);
            this.pnlSelectedTile.SnapSize = new System.Drawing.Size(8, 8);
            this.pnlSelectedTile.TabIndex = 13;
            this.pnlSelectedTile.TargetColor = ((byte)(255));
            this.pnlSelectedTile.UseCanvas = false;
            this.pnlSelectedTile.UseHatch = true;
            this.pnlSelectedTile.UseMouseWheelScaling = false;
            this.pnlSelectedTile.PixelChanged += new SMSTileStudio.Controls.TileControl.PixelChangedHandler(this.pnlSelectedTile_PixelChanged);
            // 
            // btnTilesetOptions
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.btnTilesetOptions, 2);
            this.btnTilesetOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTilesetOptions.Location = new System.Drawing.Point(2, 2);
            this.btnTilesetOptions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.btnTilesetOptions.Name = "btnTilesetOptions";
            this.btnTilesetOptions.Size = new System.Drawing.Size(170, 24);
            this.btnTilesetOptions.TabIndex = 20;
            this.btnTilesetOptions.Text = "Tileset Options";
            this.btnTilesetOptions.UseVisualStyleBackColor = true;
            this.btnTilesetOptions.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // btnSwapSelectedPixel
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.btnSwapSelectedPixel, 2);
            this.btnSwapSelectedPixel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSwapSelectedPixel.Location = new System.Drawing.Point(2, 316);
            this.btnSwapSelectedPixel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.btnSwapSelectedPixel.Name = "btnSwapSelectedPixel";
            this.btnSwapSelectedPixel.Size = new System.Drawing.Size(170, 24);
            this.btnSwapSelectedPixel.TabIndex = 17;
            this.btnSwapSelectedPixel.Text = "Swap Selected Pixel";
            this.btnSwapSelectedPixel.UseVisualStyleBackColor = true;
            this.btnSwapSelectedPixel.Click += new System.EventHandler(this.btnMetaSprite_Click);
            // 
            // pnlSprPalette
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.pnlSprPalette, 2);
            this.pnlSprPalette.Location = new System.Drawing.Point(2, 110);
            this.pnlSprPalette.Margin = new System.Windows.Forms.Padding(2);
            this.pnlSprPalette.Name = "pnlSprPalette";
            this.pnlSprPalette.ReadOnly = false;
            this.pnlSprPalette.Size = new System.Drawing.Size(168, 40);
            this.pnlSprPalette.TabIndex = 19;
            this.pnlSprPalette.SelectedColorChanged += new SMSTileStudio.Controls.PaletteControl.SelectedColorChangedHandler(this.pnlSprPalette_SelectedColorChanged);
            // 
            // lblTilesetCompression
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.lblTilesetCompression, 2);
            this.lblTilesetCompression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTilesetCompression.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTilesetCompression.Location = new System.Drawing.Point(2, 28);
            this.lblTilesetCompression.Margin = new System.Windows.Forms.Padding(2);
            this.lblTilesetCompression.Name = "lblTilesetCompression";
            this.lblTilesetCompression.Size = new System.Drawing.Size(170, 14);
            this.lblTilesetCompression.TabIndex = 8;
            this.lblTilesetCompression.Text = "Compression:";
            this.lblTilesetCompression.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSelectedTile
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.lblSelectedTile, 2);
            this.lblSelectedTile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedTile.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedTile.Location = new System.Drawing.Point(2, 152);
            this.lblSelectedTile.Margin = new System.Windows.Forms.Padding(2, 0, 2, 2);
            this.lblSelectedTile.Name = "lblSelectedTile";
            this.lblSelectedTile.Size = new System.Drawing.Size(170, 12);
            this.lblSelectedTile.TabIndex = 12;
            this.lblSelectedTile.Text = "Selected Tile:";
            this.lblSelectedTile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbTilesetCompression
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.cbTilesetCompression, 2);
            this.cbTilesetCompression.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbTilesetCompression.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTilesetCompression.FormattingEnabled = true;
            this.cbTilesetCompression.Location = new System.Drawing.Point(2, 46);
            this.cbTilesetCompression.Margin = new System.Windows.Forms.Padding(2);
            this.cbTilesetCompression.Name = "cbTilesetCompression";
            this.cbTilesetCompression.Size = new System.Drawing.Size(170, 21);
            this.cbTilesetCompression.TabIndex = 9;
            this.cbTilesetCompression.SelectedIndexChanged += new System.EventHandler(this.cbMetaSprite_SelectedIndexChanged);
            // 
            // cbSprPalette
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.cbSprPalette, 2);
            this.cbSprPalette.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSprPalette.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSprPalette.FormattingEnabled = true;
            this.cbSprPalette.Location = new System.Drawing.Point(2, 86);
            this.cbSprPalette.Margin = new System.Windows.Forms.Padding(2);
            this.cbSprPalette.Name = "cbSprPalette";
            this.cbSprPalette.Size = new System.Drawing.Size(170, 21);
            this.cbSprPalette.TabIndex = 7;
            this.cbSprPalette.SelectedIndexChanged += new System.EventHandler(this.cbMetaSprite_SelectedIndexChanged);
            // 
            // lblSprPalette
            // 
            this.tpnlTilesetOptions.SetColumnSpan(this.lblSprPalette, 2);
            this.lblSprPalette.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSprPalette.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSprPalette.Location = new System.Drawing.Point(2, 68);
            this.lblSprPalette.Margin = new System.Windows.Forms.Padding(2, 0, 2, 2);
            this.lblSprPalette.Name = "lblSprPalette";
            this.lblSprPalette.Size = new System.Drawing.Size(170, 14);
            this.lblSprPalette.TabIndex = 6;
            this.lblSprPalette.Text = "Sprite Palette:";
            this.lblSprPalette.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlTilesetEditContainer
            // 
            this.pnlTilesetEditContainer.Controls.Add(this.pnlTilesetEdit);
            this.pnlTilesetEditContainer.Controls.Add(this.flpnlTilesetTools);
            this.pnlTilesetEditContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTilesetEditContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlTilesetEditContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTilesetEditContainer.Name = "pnlTilesetEditContainer";
            this.pnlTilesetEditContainer.Size = new System.Drawing.Size(374, 441);
            this.pnlTilesetEditContainer.TabIndex = 2;
            // 
            // pnlTilesetEdit
            // 
            this.pnlTilesetEdit.Canvas = new System.Drawing.Size(8, 8);
            this.pnlTilesetEdit.Centered = true;
            this.pnlTilesetEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTilesetEdit.EditMode = SMSTileStudio.Data.TilesetEditType.Select;
            this.pnlTilesetEdit.HatchBackColor = System.Drawing.Color.DarkGray;
            this.pnlTilesetEdit.HatchForeColor = System.Drawing.Color.White;
            this.pnlTilesetEdit.HatchStyle = System.Drawing.Drawing2D.HatchStyle.OutlinedDiamond;
            this.pnlTilesetEdit.Image = null;
            this.pnlTilesetEdit.ImageAlpha = 1F;
            this.pnlTilesetEdit.ImageScale = 1;
            this.pnlTilesetEdit.Indexed = false;
            this.pnlTilesetEdit.InvertGridColor = false;
            this.pnlTilesetEdit.Location = new System.Drawing.Point(0, 24);
            this.pnlTilesetEdit.MinimumScale = 1;
            this.pnlTilesetEdit.Name = "pnlTilesetEdit";
            this.pnlTilesetEdit.Size = new System.Drawing.Size(374, 417);
            this.pnlTilesetEdit.SnapSize = new System.Drawing.Size(8, 8);
            this.pnlTilesetEdit.TabIndex = 2;
            this.pnlTilesetEdit.TileID = -1;
            this.pnlTilesetEdit.TypeValue = 0;
            this.pnlTilesetEdit.UseCanvas = false;
            this.pnlTilesetEdit.UseGrid = true;
            this.pnlTilesetEdit.UseHatch = true;
            this.pnlTilesetEdit.UseMouseWheelScaling = true;
            this.pnlTilesetEdit.TileSelectionChanged += new SMSTileStudio.Controls.TilesetImageControl.TileSelectionHandler(this.pnlTilesetEdit_TileSelectionChanged);
            // 
            // flpnlTilesetTools
            // 
            this.flpnlTilesetTools.Controls.Add(this.chkTilesetGrid);
            this.flpnlTilesetTools.Controls.Add(this.chkTilesetShowTileIds);
            this.flpnlTilesetTools.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpnlTilesetTools.Location = new System.Drawing.Point(0, 0);
            this.flpnlTilesetTools.Name = "flpnlTilesetTools";
            this.flpnlTilesetTools.Size = new System.Drawing.Size(374, 24);
            this.flpnlTilesetTools.TabIndex = 1;
            // 
            // chkTilesetGrid
            // 
            this.chkTilesetGrid.AutoSize = true;
            this.chkTilesetGrid.Checked = true;
            this.chkTilesetGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTilesetGrid.Location = new System.Drawing.Point(3, 4);
            this.chkTilesetGrid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            this.chkTilesetGrid.Name = "chkTilesetGrid";
            this.chkTilesetGrid.Size = new System.Drawing.Size(48, 17);
            this.chkTilesetGrid.TabIndex = 10;
            this.chkTilesetGrid.Text = "Grid";
            this.tipMain.SetToolTip(this.chkTilesetGrid, "Toggle Grid (G)");
            this.chkTilesetGrid.UseVisualStyleBackColor = true;
            this.chkTilesetGrid.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // chkTilesetShowTileIds
            // 
            this.chkTilesetShowTileIds.AutoSize = true;
            this.chkTilesetShowTileIds.Location = new System.Drawing.Point(57, 4);
            this.chkTilesetShowTileIds.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            this.chkTilesetShowTileIds.Name = "chkTilesetShowTileIds";
            this.chkTilesetShowTileIds.Size = new System.Drawing.Size(93, 17);
            this.chkTilesetShowTileIds.TabIndex = 11;
            this.chkTilesetShowTileIds.Text = "Show Tile Ids";
            this.tipMain.SetToolTip(this.chkTilesetShowTileIds, "Show Tile Ids (I)");
            this.chkTilesetShowTileIds.UseVisualStyleBackColor = true;
            this.chkTilesetShowTileIds.CheckedChanged += new System.EventHandler(this.chkMetaSprite_CheckedChanged);
            // 
            // lblDefault
            // 
            this.lblDefault.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDefault.Location = new System.Drawing.Point(0, 0);
            this.lblDefault.Name = "lblDefault";
            this.lblDefault.Size = new System.Drawing.Size(568, 473);
            this.lblDefault.TabIndex = 1;
            this.lblDefault.Text = "Create or select a meta sprite to edit";
            this.lblDefault.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mnuExport
            // 
            this.mnuExport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuExportTileset,
            this.mnuExportMetaSprite});
            this.mnuExport.Name = "mnuExport";
            this.mnuExport.Size = new System.Drawing.Size(171, 48);
            // 
            // mnuExportTileset
            // 
            this.mnuExportTileset.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTilesetExportImage,
            this.mnuTilesetExportBinary,
            this.mnuTilesetExportBinaries});
            this.mnuExportTileset.Name = "mnuExportTileset";
            this.mnuExportTileset.Size = new System.Drawing.Size(170, 22);
            this.mnuExportTileset.Text = "Export Tileset";
            // 
            // mnuTilesetExportImage
            // 
            this.mnuTilesetExportImage.Name = "mnuTilesetExportImage";
            this.mnuTilesetExportImage.Size = new System.Drawing.Size(165, 22);
            this.mnuTilesetExportImage.Text = "Export as Image";
            this.mnuTilesetExportImage.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuTilesetExportBinary
            // 
            this.mnuTilesetExportBinary.Name = "mnuTilesetExportBinary";
            this.mnuTilesetExportBinary.Size = new System.Drawing.Size(165, 22);
            this.mnuTilesetExportBinary.Text = "Export as Binary";
            this.mnuTilesetExportBinary.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuTilesetExportBinaries
            // 
            this.mnuTilesetExportBinaries.Name = "mnuTilesetExportBinaries";
            this.mnuTilesetExportBinaries.Size = new System.Drawing.Size(165, 22);
            this.mnuTilesetExportBinaries.Text = "Export as Binaries";
            this.mnuTilesetExportBinaries.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuExportMetaSprite
            // 
            this.mnuExportMetaSprite.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuMetaSpriteExportBinary,
            this.mnuMetaSpriteExportDKSMSBinary,
            this.mnuMetaSpriteExportDKSMSText,
            this.mnuExportMetaSpriteCollisionDataOnly,
            this.mnuExportMetaSpriteSpriteDataOnly});
            this.mnuExportMetaSprite.Name = "mnuExportMetaSprite";
            this.mnuExportMetaSprite.Size = new System.Drawing.Size(170, 22);
            this.mnuExportMetaSprite.Text = "Export Meta Sprite";
            // 
            // mnuMetaSpriteExportBinary
            // 
            this.mnuMetaSpriteExportBinary.Name = "mnuMetaSpriteExportBinary";
            this.mnuMetaSpriteExportBinary.Size = new System.Drawing.Size(254, 22);
            this.mnuMetaSpriteExportBinary.Text = "Export as Binary";
            this.mnuMetaSpriteExportBinary.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuMetaSpriteExportDKSMSBinary
            // 
            this.mnuMetaSpriteExportDKSMSBinary.Name = "mnuMetaSpriteExportDKSMSBinary";
            this.mnuMetaSpriteExportDKSMSBinary.Size = new System.Drawing.Size(254, 22);
            this.mnuMetaSpriteExportDKSMSBinary.Text = "Export for Dev Kit SMS Binary";
            this.mnuMetaSpriteExportDKSMSBinary.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuMetaSpriteExportDKSMSText
            // 
            this.mnuMetaSpriteExportDKSMSText.Name = "mnuMetaSpriteExportDKSMSText";
            this.mnuMetaSpriteExportDKSMSText.Size = new System.Drawing.Size(254, 22);
            this.mnuMetaSpriteExportDKSMSText.Text = "Export for Dev Kit SMS (Clipboard)";
            this.mnuMetaSpriteExportDKSMSText.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuExportMetaSpriteCollisionDataOnly
            // 
            this.mnuExportMetaSpriteCollisionDataOnly.CheckOnClick = true;
            this.mnuExportMetaSpriteCollisionDataOnly.Name = "mnuExportMetaSpriteCollisionDataOnly";
            this.mnuExportMetaSpriteCollisionDataOnly.Size = new System.Drawing.Size(254, 22);
            this.mnuExportMetaSpriteCollisionDataOnly.Text = "Export Collision Data Binary";
            // 
            // mnuExportMetaSpriteSpriteDataOnly
            // 
            this.mnuExportMetaSpriteSpriteDataOnly.CheckOnClick = true;
            this.mnuExportMetaSpriteSpriteDataOnly.Name = "mnuExportMetaSpriteSpriteDataOnly";
            this.mnuExportMetaSpriteSpriteDataOnly.Size = new System.Drawing.Size(254, 22);
            this.mnuExportMetaSpriteSpriteDataOnly.Text = "Export Collision Data (Clipboard)";
            // 
            // mnuImport
            // 
            this.mnuImport.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuImportTilesetSprite,
            this.mnuImportStreamed,
            this.mnuSeparator3,
            this.mnuUpdateTileset});
            this.mnuImport.Name = "mnuImport";
            this.mnuImport.Size = new System.Drawing.Size(188, 76);
            // 
            // mnuImportTilesetSprite
            // 
            this.mnuImportTilesetSprite.Name = "mnuImportTilesetSprite";
            this.mnuImportTilesetSprite.Size = new System.Drawing.Size(187, 22);
            this.mnuImportTilesetSprite.Text = "Tileset Meta Sprite";
            this.mnuImportTilesetSprite.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuImportStreamed
            // 
            this.mnuImportStreamed.Name = "mnuImportStreamed";
            this.mnuImportStreamed.Size = new System.Drawing.Size(187, 22);
            this.mnuImportStreamed.Text = "Streamed Meta Sprite";
            this.mnuImportStreamed.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuSeparator3
            // 
            this.mnuSeparator3.Name = "mnuSeparator3";
            this.mnuSeparator3.Size = new System.Drawing.Size(184, 6);
            // 
            // mnuUpdateTileset
            // 
            this.mnuUpdateTileset.Name = "mnuUpdateTileset";
            this.mnuUpdateTileset.Size = new System.Drawing.Size(187, 22);
            this.mnuUpdateTileset.Text = "Update Tileset";
            this.mnuUpdateTileset.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuFrameOptions
            // 
            this.mnuFrameOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAddFrame,
            this.mnuDuplicateFrame,
            this.toolStripMenuItem1,
            this.mnuMoveFrameLeft,
            this.mnuMoveFrameRight,
            this.toolStripMenuItem2,
            this.mnuDeleteFrame});
            this.mnuFrameOptions.Name = "mnuFrameOptions";
            this.mnuFrameOptions.Size = new System.Drawing.Size(172, 126);
            // 
            // mnuAddFrame
            // 
            this.mnuAddFrame.Name = "mnuAddFrame";
            this.mnuAddFrame.Size = new System.Drawing.Size(171, 22);
            this.mnuAddFrame.Text = "Add New Frame";
            this.mnuAddFrame.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuDuplicateFrame
            // 
            this.mnuDuplicateFrame.Name = "mnuDuplicateFrame";
            this.mnuDuplicateFrame.Size = new System.Drawing.Size(171, 22);
            this.mnuDuplicateFrame.Text = "Duplicate Frame";
            this.mnuDuplicateFrame.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(168, 6);
            // 
            // mnuMoveFrameLeft
            // 
            this.mnuMoveFrameLeft.Name = "mnuMoveFrameLeft";
            this.mnuMoveFrameLeft.Size = new System.Drawing.Size(171, 22);
            this.mnuMoveFrameLeft.Text = "Move Frame Left";
            this.mnuMoveFrameLeft.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuMoveFrameRight
            // 
            this.mnuMoveFrameRight.Name = "mnuMoveFrameRight";
            this.mnuMoveFrameRight.Size = new System.Drawing.Size(171, 22);
            this.mnuMoveFrameRight.Text = "Move Frame Right";
            this.mnuMoveFrameRight.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(168, 6);
            // 
            // mnuDeleteFrame
            // 
            this.mnuDeleteFrame.Name = "mnuDeleteFrame";
            this.mnuDeleteFrame.Size = new System.Drawing.Size(171, 22);
            this.mnuDeleteFrame.Text = "Remove Frame";
            this.mnuDeleteFrame.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuTilesetOptions
            // 
            this.mnuTilesetOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem3,
            this.mnuAddTile,
            this.mnuTilesetCopyTile,
            this.mnuTilesetPasteTile,
            this.mnuDeselectTile,
            this.mnuRemoveTile});
            this.mnuTilesetOptions.Name = "mnuTileOptions";
            this.mnuTilesetOptions.Size = new System.Drawing.Size(164, 120);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(160, 6);
            // 
            // mnuAddTile
            // 
            this.mnuAddTile.Name = "mnuAddTile";
            this.mnuAddTile.Size = new System.Drawing.Size(163, 22);
            this.mnuAddTile.Text = "Add Empty Tile";
            this.mnuAddTile.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuTilesetCopyTile
            // 
            this.mnuTilesetCopyTile.Name = "mnuTilesetCopyTile";
            this.mnuTilesetCopyTile.Size = new System.Drawing.Size(163, 22);
            this.mnuTilesetCopyTile.Text = "Copy Tile";
            this.mnuTilesetCopyTile.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuTilesetPasteTile
            // 
            this.mnuTilesetPasteTile.Name = "mnuTilesetPasteTile";
            this.mnuTilesetPasteTile.Size = new System.Drawing.Size(163, 22);
            this.mnuTilesetPasteTile.Text = "Paste Tile";
            this.mnuTilesetPasteTile.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuDeselectTile
            // 
            this.mnuDeselectTile.Name = "mnuDeselectTile";
            this.mnuDeselectTile.Size = new System.Drawing.Size(163, 22);
            this.mnuDeselectTile.Text = "Deselect Tile";
            this.mnuDeselectTile.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // mnuRemoveTile
            // 
            this.mnuRemoveTile.Name = "mnuRemoveTile";
            this.mnuRemoveTile.ShortcutKeyDisplayString = "Del";
            this.mnuRemoveTile.Size = new System.Drawing.Size(163, 22);
            this.mnuRemoveTile.Text = "Remove Tile";
            this.mnuRemoveTile.Click += new System.EventHandler(this.mnuMetaSprite_Click);
            // 
            // AssetMetaSpriteControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tpnlMain);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "AssetMetaSpriteControl";
            this.Size = new System.Drawing.Size(770, 505);
            this.tpnlMain.ResumeLayout(false);
            this.grpSprites.ResumeLayout(false);
            this.tpnlMetaSprites.ResumeLayout(false);
            this.tpnlMetaSprites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTileMinimum)).EndInit();
            this.pnlFrames.ResumeLayout(false);
            this.pnlSpriteListTools.ResumeLayout(false);
            this.tpnlCurrentFrame.ResumeLayout(false);
            this.tpnlCurrentFrame.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabSpriteEdit.ResumeLayout(false);
            this.tpnlSprite.ResumeLayout(false);
            this.pnlMetaSpriteProperties.ResumeLayout(false);
            this.tpnlMetaSpriteOptions.ResumeLayout(false);
            this.tpnlMetaSpriteOptions.PerformLayout();
            this.tabSpritesRects.ResumeLayout(false);
            this.tabSprites.ResumeLayout(false);
            this.pnlSpriteProperties.ResumeLayout(false);
            this.pnlSpriteProperties.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteTileID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSpriteX)).EndInit();
            this.tabTiles.ResumeLayout(false);
            this.tabCollisions.ResumeLayout(false);
            this.pnlCollisionProperties.ResumeLayout(false);
            this.pnlCollisionProperties.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionType)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCollisionX)).EndInit();
            this.pnlSpriteEditorContainer.ResumeLayout(false);
            this.pnlSpriteEditorContainer.PerformLayout();
            this.pnlPosition.ResumeLayout(false);
            this.pnlTools.ResumeLayout(false);
            this.pnlTools.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            this.tabTilesetEdit.ResumeLayout(false);
            this.tpnlTileset.ResumeLayout(false);
            this.tpnlTilesetOptions.ResumeLayout(false);
            this.pnlTilesetEditContainer.ResumeLayout(false);
            this.flpnlTilesetTools.ResumeLayout(false);
            this.flpnlTilesetTools.PerformLayout();
            this.mnuExport.ResumeLayout(false);
            this.mnuImport.ResumeLayout(false);
            this.mnuFrameOptions.ResumeLayout(false);
            this.mnuTilesetOptions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tpnlMain;
        private System.Windows.Forms.GroupBox grpSprites;
        private ListBoxControl lstMetaSprites;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnDuplicate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSpriteEdit;
        private System.Windows.Forms.TableLayoutPanel tpnlSprite;
        private System.Windows.Forms.Panel pnlMetaSpriteProperties;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel pnlSpriteEditorContainer;
        private System.Windows.Forms.TabPage tabTilesetEdit;
        private System.Windows.Forms.TableLayoutPanel tpnlTileset;
        private System.Windows.Forms.Panel pnlTilesetEditContainer;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblDefault;
        private System.Windows.Forms.CheckBox chkGrid;
        private System.Windows.Forms.CheckBox chkGridSnap;
        private ListBoxControl lstSprites;
        private System.Windows.Forms.Label lblCollisionHeight;
        private System.Windows.Forms.NumericUpDown nudCollisionHeight;
        private System.Windows.Forms.Label lblCollisionWidth;
        private System.Windows.Forms.NumericUpDown nudCollisionWidth;
        private System.Windows.Forms.Label lblEmpty;
        private TilesetImageControl pnlTilesetEdit;
        private System.Windows.Forms.ContextMenuStrip mnuExport;
        private System.Windows.Forms.ToolStripMenuItem mnuExportTileset;
        private System.Windows.Forms.ToolStripMenuItem mnuTilesetExportImage;
        private System.Windows.Forms.ToolStripMenuItem mnuTilesetExportBinary;
        private System.Windows.Forms.ToolStripMenuItem mnuExportMetaSprite;
        private System.Windows.Forms.ToolStripMenuItem mnuMetaSpriteExportBinary;
        private System.Windows.Forms.TabControl tabSpritesRects;
        private System.Windows.Forms.TabPage tabSprites;
        private System.Windows.Forms.TabPage tabCollisions;
        private ListBoxControl lstCollisions;
        private System.Windows.Forms.NumericUpDown nudOffset;
        private System.Windows.Forms.Label lblOffset;
        private System.Windows.Forms.Panel pnlSpriteProperties;
        private System.Windows.Forms.NumericUpDown nudSpriteY;
        private System.Windows.Forms.Label lblSpriteY;
        private System.Windows.Forms.NumericUpDown nudSpriteX;
        private System.Windows.Forms.Label lblSpriteX;
        private System.Windows.Forms.Panel pnlCollisionProperties;
        private System.Windows.Forms.NumericUpDown nudCollisionY;
        private System.Windows.Forms.Label lblCollisionY;
        private System.Windows.Forms.NumericUpDown nudCollisionX;
        private System.Windows.Forms.Label lblCollisionX;
        private System.Windows.Forms.Panel pnlFrames;
        private System.Windows.Forms.Panel pnlSpriteListTools;
        private System.Windows.Forms.Label lblSpriteFrame;
        private System.Windows.Forms.Button btnPreviousFrame;
        private System.Windows.Forms.Button btnNextFrame;
        private System.Windows.Forms.CheckBox chkCollisions;
        private System.Windows.Forms.CheckBox chkSprites;
        private System.Windows.Forms.ToolStripMenuItem mnuExportMetaSpriteSpriteDataOnly;
        private System.Windows.Forms.ToolStripMenuItem mnuExportMetaSpriteCollisionDataOnly;
        private MetaSpriteControl pnlMetaSpriteEdit;
        private System.Windows.Forms.NumericUpDown nudTileMinimum;
        private System.Windows.Forms.Label lblTileMinimum;
        private System.Windows.Forms.Label lblCurrentFrame;
        private System.Windows.Forms.Label lblCurrentFrameValue;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.CheckBox chkShowOrigin;
        private System.Windows.Forms.Panel pnlPosition;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.FlowLayoutPanel pnlTools;
        private System.Windows.Forms.CheckBox chkTransparent;
        private System.Windows.Forms.Button btnMirror;
        private System.Windows.Forms.ToolStripMenuItem mnuMetaSpriteExportDKSMSText;
        private System.Windows.Forms.ToolStripMenuItem mnuTilesetExportBinaries;
        private System.Windows.Forms.ContextMenuStrip mnuImport;
        private System.Windows.Forms.ToolStripMenuItem mnuImportStreamed;
        private System.Windows.Forms.ToolStripMenuItem mnuImportTilesetSprite;
        private System.Windows.Forms.Button btnFrameOptions;
        private System.Windows.Forms.ToolStripSeparator mnuSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mnuUpdateTileset;
        private System.Windows.Forms.ContextMenuStrip mnuFrameOptions;
        private System.Windows.Forms.ToolStripMenuItem mnuAddFrame;
        private System.Windows.Forms.ToolStripMenuItem mnuMoveFrameLeft;
        private System.Windows.Forms.ToolStripMenuItem mnuMoveFrameRight;
        private System.Windows.Forms.ToolStripMenuItem mnuDeleteFrame;
        private System.Windows.Forms.TabPage tabTiles;
        private TilesControl pnlTiles;
        private System.Windows.Forms.Button btnSelectionMoveUpList;
        private System.Windows.Forms.NumericUpDown nudCollisionType;
        private System.Windows.Forms.Label lblCollisionType;
        private System.Windows.Forms.Button btnRemoveSelection;
        private System.Windows.Forms.Button btnSelectionMoveDownList;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.ToolTip tipMain;
        private System.Windows.Forms.FlowLayoutPanel pnlInfo;
        private System.Windows.Forms.Label lblSpriteTileID;
        private System.Windows.Forms.NumericUpDown nudSpriteTileID;
        private System.Windows.Forms.Button btnSpritePaste;
        private System.Windows.Forms.Button btnSpriteCopy;
        private System.Windows.Forms.Label lblAdjustSelected;
        private System.Windows.Forms.Label lblSpriteType;
        private System.Windows.Forms.Label lblMetaSpriteType;
        private System.Windows.Forms.ToolStripMenuItem mnuMetaSpriteExportDKSMSBinary;
        private System.Windows.Forms.TableLayoutPanel tpnlMetaSpriteOptions;
        private System.Windows.Forms.TableLayoutPanel tpnlTilesetOptions;
        private TileControl pnlSelectedTile;
        private System.Windows.Forms.Button btnTilesetOptions;
        private System.Windows.Forms.Button btnSwapSelectedPixel;
        private PaletteControl pnlSprPalette;
        private System.Windows.Forms.Label lblTilesetCompression;
        private System.Windows.Forms.Label lblSelectedTile;
        private System.Windows.Forms.ComboBox cbTilesetCompression;
        private System.Windows.Forms.ComboBox cbSprPalette;
        private System.Windows.Forms.Label lblSprPalette;
        private System.Windows.Forms.ContextMenuStrip mnuTilesetOptions;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem mnuAddTile;
        private System.Windows.Forms.ToolStripMenuItem mnuTilesetCopyTile;
        private System.Windows.Forms.ToolStripMenuItem mnuTilesetPasteTile;
        private System.Windows.Forms.ToolStripMenuItem mnuDeselectTile;
        private System.Windows.Forms.ToolStripMenuItem mnuRemoveTile;
        private System.Windows.Forms.FlowLayoutPanel flpnlTilesetTools;
        private System.Windows.Forms.CheckBox chkTilesetGrid;
        private System.Windows.Forms.CheckBox chkTilesetShowTileIds;
        private System.Windows.Forms.TableLayoutPanel tpnlMetaSprites;
        private System.Windows.Forms.TableLayoutPanel tpnlCurrentFrame;
        private System.Windows.Forms.CheckBox chkMetaSpriteInvertGrids;
        private System.Windows.Forms.ToolStripMenuItem mnuDuplicateFrame;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
    }
}
