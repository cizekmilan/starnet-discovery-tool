namespace CDPSniffer.GUI
{
    partial class PacketDisplayForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PacketDisplayForm));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            pnlTerminating = new Panel();
            lblTerminating = new Label();
            pictureBox = new PictureBox();
            lblInterface = new Label();
            lblIPs = new Label();
            lblSource = new Label();
            lblSWVersion = new Label();
            lblPlatform = new Label();
            lblPortID = new Label();
            tabPage2 = new TabPage();
            objectListView1 = new BrightIdeasSoftware.ObjectListView();
            olvColumn1 = new BrightIdeasSoftware.OLVColumn();
            olvColumn2 = new BrightIdeasSoftware.OLVColumn();
            olvColumn3 = new BrightIdeasSoftware.OLVColumn();
            olvColumn4 = new BrightIdeasSoftware.OLVColumn();
            olvColumn5 = new BrightIdeasSoftware.OLVColumn();
            olvColumn8 = new BrightIdeasSoftware.OLVColumn();
            olvColumn6 = new BrightIdeasSoftware.OLVColumn();
            olvColumn7 = new BrightIdeasSoftware.OLVColumn();
            olvColumn9 = new BrightIdeasSoftware.OLVColumn();
            olvColumn10 = new BrightIdeasSoftware.OLVColumn();
            olvColumn11 = new BrightIdeasSoftware.OLVColumn();
            menuStrip1 = new MenuStrip();
            miSettings = new ToolStripMenuItem();
            miHelp = new ToolStripMenuItem();
            miWiKiLink = new ToolStripMenuItem();
            miRegexLink = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            miAbout = new ToolStripMenuItem();
            miView = new ToolStripMenuItem();
            miAlwaysOnTop = new ToolStripMenuItem();
            lblTotalCDP = new ToolStripStatusLabel();
            lblTotalFilteredCDP = new ToolStripStatusLabel();
            slblSeparator = new ToolStripStatusLabel();
            statusBar = new StatusStrip();
            lblFiltered = new ToolStripStatusLabel();
            lblThreadCount = new ToolStripStatusLabel();
            contextMenuStrip1 = new ContextMenuStrip(components);
            miPacketHex2Clipboard = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            miPacket2PcapFile = new ToolStripMenuItem();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            pnlTerminating.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)objectListView1).BeginInit();
            menuStrip1.SuspendLayout();
            statusBar.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(14, 31);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(720, 409);
            tabControl1.TabIndex = 0;
            tabControl1.Selecting += MainTabControl_Selecting;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(pnlTerminating);
            tabPage1.Controls.Add(pictureBox);
            tabPage1.Controls.Add(lblInterface);
            tabPage1.Controls.Add(lblIPs);
            tabPage1.Controls.Add(lblSource);
            tabPage1.Controls.Add(lblSWVersion);
            tabPage1.Controls.Add(lblPlatform);
            tabPage1.Controls.Add(lblPortID);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(712, 381);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Standardní zobrazení";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // pnlTerminating
            // 
            pnlTerminating.BackColor = SystemColors.ButtonFace;
            pnlTerminating.BorderStyle = BorderStyle.FixedSingle;
            pnlTerminating.Controls.Add(lblTerminating);
            pnlTerminating.Location = new Point(473, 84);
            pnlTerminating.Margin = new Padding(4, 3, 4, 3);
            pnlTerminating.Name = "pnlTerminating";
            pnlTerminating.Size = new Size(200, 60);
            pnlTerminating.TabIndex = 9;
            pnlTerminating.Visible = false;
            // 
            // lblTerminating
            // 
            lblTerminating.AutoSize = true;
            lblTerminating.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTerminating.Location = new Point(12, 18);
            lblTerminating.Margin = new Padding(4, 0, 4, 0);
            lblTerminating.Name = "lblTerminating";
            lblTerminating.Size = new Size(173, 21);
            lblTerminating.TabIndex = 0;
            lblTerminating.Text = "Ukončování vláken ...";
            // 
            // pictureBox
            // 
            pictureBox.Image = (Image)resources.GetObject("pictureBox.Image");
            pictureBox.Location = new Point(14, 84);
            pictureBox.Margin = new Padding(4, 3, 4, 3);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(201, 201);
            pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox.TabIndex = 8;
            pictureBox.TabStop = false;
            // 
            // lblInterface
            // 
            lblInterface.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblInterface.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblInterface.ForeColor = Color.Silver;
            lblInterface.Location = new Point(12, 327);
            lblInterface.Margin = new Padding(4, 0, 4, 0);
            lblInterface.Name = "lblInterface";
            lblInterface.Size = new Size(690, 27);
            lblInterface.TabIndex = 7;
            lblInterface.Text = "{Interface}";
            lblInterface.TextAlign = ContentAlignment.MiddleCenter;
            lblInterface.Visible = false;
            // 
            // lblIPs
            // 
            lblIPs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblIPs.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblIPs.ForeColor = Color.Blue;
            lblIPs.Location = new Point(12, 271);
            lblIPs.Margin = new Padding(4, 0, 4, 0);
            lblIPs.Name = "lblIPs";
            lblIPs.Size = new Size(690, 27);
            lblIPs.TabIndex = 4;
            lblIPs.Text = "{IP addresses}";
            lblIPs.TextAlign = ContentAlignment.MiddleCenter;
            lblIPs.Visible = false;
            // 
            // lblSource
            // 
            lblSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSource.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblSource.Location = new Point(12, 103);
            lblSource.Margin = new Padding(4, 0, 4, 0);
            lblSource.Name = "lblSource";
            lblSource.Size = new Size(690, 27);
            lblSource.TabIndex = 3;
            lblSource.Text = "{Source}";
            lblSource.TextAlign = ContentAlignment.MiddleCenter;
            lblSource.Visible = false;
            // 
            // lblSWVersion
            // 
            lblSWVersion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSWVersion.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSWVersion.ForeColor = Color.Green;
            lblSWVersion.Location = new Point(12, 218);
            lblSWVersion.Margin = new Padding(4, 0, 4, 0);
            lblSWVersion.Name = "lblSWVersion";
            lblSWVersion.Size = new Size(690, 27);
            lblSWVersion.TabIndex = 2;
            lblSWVersion.Text = "{SW Version}";
            lblSWVersion.TextAlign = ContentAlignment.MiddleCenter;
            lblSWVersion.Visible = false;
            // 
            // lblPlatform
            // 
            lblPlatform.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPlatform.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPlatform.Location = new Point(12, 157);
            lblPlatform.Margin = new Padding(4, 0, 4, 0);
            lblPlatform.Name = "lblPlatform";
            lblPlatform.Size = new Size(690, 27);
            lblPlatform.TabIndex = 1;
            lblPlatform.Text = "{Platform}";
            lblPlatform.TextAlign = ContentAlignment.MiddleCenter;
            lblPlatform.Visible = false;
            // 
            // lblPortID
            // 
            lblPortID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPortID.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblPortID.ForeColor = Color.Maroon;
            lblPortID.Location = new Point(12, 39);
            lblPortID.Margin = new Padding(4, 0, 4, 0);
            lblPortID.Name = "lblPortID";
            lblPortID.Size = new Size(690, 42);
            lblPortID.TabIndex = 0;
            lblPortID.Text = "{Port ID}";
            lblPortID.TextAlign = ContentAlignment.MiddleCenter;
            lblPortID.Visible = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(objectListView1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(832, 444);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Technické zobrazení";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // objectListView1
            // 
            objectListView1.AllColumns.Add(olvColumn1);
            objectListView1.AllColumns.Add(olvColumn2);
            objectListView1.AllColumns.Add(olvColumn3);
            objectListView1.AllColumns.Add(olvColumn4);
            objectListView1.AllColumns.Add(olvColumn5);
            objectListView1.AllColumns.Add(olvColumn8);
            objectListView1.AllColumns.Add(olvColumn6);
            objectListView1.AllColumns.Add(olvColumn7);
            objectListView1.AllColumns.Add(olvColumn9);
            objectListView1.AllColumns.Add(olvColumn10);
            objectListView1.AllColumns.Add(olvColumn11);
            objectListView1.BorderStyle = BorderStyle.None;
            objectListView1.CellEditUseWholeCell = false;
            objectListView1.Columns.AddRange(new ColumnHeader[] { olvColumn1, olvColumn2, olvColumn3, olvColumn4, olvColumn5, olvColumn8, olvColumn6, olvColumn7, olvColumn9, olvColumn10, olvColumn11 });
            objectListView1.Dock = DockStyle.Fill;
            objectListView1.FullRowSelect = true;
            objectListView1.Location = new Point(4, 3);
            objectListView1.Margin = new Padding(4, 3, 4, 3);
            objectListView1.Name = "objectListView1";
            objectListView1.Size = new Size(824, 438);
            objectListView1.TabIndex = 1;
            objectListView1.UseCompatibleStateImageBehavior = false;
            objectListView1.View = View.Details;
            objectListView1.AboutToCreateGroups += PacketListView_AboutToCreateGroups;
            objectListView1.CellRightClick += PacketListView_CellRightClick;
            objectListView1.FormatRow += PacketListView_FormatRow;
            // 
            // olvColumn1
            // 
            olvColumn1.AspectName = "Timestamp";
            olvColumn1.Hideable = false;
            olvColumn1.Text = "Čas";
            olvColumn1.Width = 110;
            // 
            // olvColumn2
            // 
            olvColumn2.AspectName = "Addresses.FormattedAddresses";
            olvColumn2.Hideable = false;
            olvColumn2.Text = "IP addresses";
            olvColumn2.Width = 200;
            // 
            // olvColumn3
            // 
            olvColumn3.AspectName = "PortId.PortId";
            olvColumn3.Hideable = false;
            olvColumn3.Text = "Port params";
            olvColumn3.Width = 100;
            // 
            // olvColumn4
            // 
            olvColumn4.AspectName = "SoftwareVersion.SoftwareVersion";
            olvColumn4.Hideable = false;
            olvColumn4.Text = "SW version";
            olvColumn4.Width = 200;
            // 
            // olvColumn5
            // 
            olvColumn5.AspectName = "Platform.Platform";
            olvColumn5.Hideable = false;
            olvColumn5.Text = "Platform params";
            olvColumn5.Width = 100;
            // 
            // olvColumn8
            // 
            olvColumn8.AspectName = "IpPrefix.HexValue";
            olvColumn8.Text = "Prefix params";
            olvColumn8.Width = 150;
            // 
            // olvColumn6
            // 
            olvColumn6.AspectName = "VtpManagementDomain.HexValue";
            olvColumn6.Text = "MGMT_DOMAIN params";
            olvColumn6.Width = 100;
            // 
            // olvColumn7
            // 
            olvColumn7.AspectName = "NativeVlan.HexValue";
            olvColumn7.Text = "NATIVE_VLAN params";
            olvColumn7.Width = 100;
            // 
            // olvColumn9
            // 
            olvColumn9.AspectName = "Duplex.HexValue";
            olvColumn9.Text = "DUPLEX params";
            olvColumn9.Width = 100;
            // 
            // olvColumn10
            // 
            olvColumn10.AspectName = "UnknownTlv.HexValue";
            olvColumn10.Text = "Other params";
            olvColumn10.Width = 100;
            // 
            // olvColumn11
            // 
            olvColumn11.AspectName = "CaptureInterfaceDescription";
            olvColumn11.Text = "Interface";
            olvColumn11.Width = 150;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { miSettings, miHelp, miView });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(744, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // miSettings
            // 
            miSettings.Name = "miSettings";
            miSettings.Size = new Size(83, 20);
            miSettings.Text = "Nastavení ...";
            miSettings.Click += SettingsMenuItem_Click;
            // 
            // miHelp
            // 
            miHelp.Alignment = ToolStripItemAlignment.Right;
            miHelp.DropDownItems.AddRange(new ToolStripItem[] { miWiKiLink, miRegexLink, toolStripSeparator1, miAbout });
            miHelp.Margin = new Padding(0, 0, 6, 0);
            miHelp.Name = "miHelp";
            miHelp.Size = new Size(73, 20);
            miHelp.Text = "Nápověda";
            // 
            // miWiKiLink
            // 
            miWiKiLink.Enabled = true;
            miWiKiLink.Name = "miWiKiLink";
            miWiKiLink.Size = new Size(201, 22);
            miWiKiLink.Text = "SDT na GitHubu";
            miWiKiLink.Click += RepositoryMenuItem_Click;
            // 
            // miRegexLink
            // 
            miRegexLink.Name = "miRegexLink";
            miRegexLink.Size = new Size(201, 22);
            miRegexLink.Text = "Jazyk regulárních výrazů";
            miRegexLink.Click += RegexHelpMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(198, 6);
            // 
            // miAbout
            // 
            miAbout.Name = "miAbout";
            miAbout.Size = new Size(201, 22);
            miAbout.Text = "O aplikaci SDT ...";
            miAbout.Click += AboutMenuItem_Click;
            // 
            // miView
            // 
            miView.DropDownItems.AddRange(new ToolStripItem[] { miAlwaysOnTop });
            miView.Name = "miView";
            miView.Size = new Size(71, 20);
            miView.Text = "Zobrazení";
            // 
            // miAlwaysOnTop
            // 
            miAlwaysOnTop.CheckOnClick = true;
            miAlwaysOnTop.Name = "miAlwaysOnTop";
            miAlwaysOnTop.Size = new Size(176, 22);
            miAlwaysOnTop.Text = "Okno vždy navrchu";
            miAlwaysOnTop.CheckedChanged += AlwaysOnTopMenuItem_CheckedChanged;
            // 
            // lblTotalCDP
            // 
            lblTotalCDP.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            lblTotalCDP.BorderStyle = Border3DStyle.SunkenOuter;
            lblTotalCDP.DisplayStyle = ToolStripItemDisplayStyle.Text;
            lblTotalCDP.Margin = new Padding(2, 3, 2, 2);
            lblTotalCDP.Name = "lblTotalCDP";
            lblTotalCDP.Size = new Size(126, 19);
            lblTotalCDP.Text = "Celkem CDP rámců: 0";
            // 
            // lblTotalFilteredCDP
            // 
            lblTotalFilteredCDP.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            lblTotalFilteredCDP.BorderStyle = Border3DStyle.SunkenOuter;
            lblTotalFilteredCDP.DisplayStyle = ToolStripItemDisplayStyle.Text;
            lblTotalFilteredCDP.Font = new Font("Segoe UI", 9F);
            lblTotalFilteredCDP.ForeColor = SystemColors.ControlText;
            lblTotalFilteredCDP.Margin = new Padding(2, 3, 2, 2);
            lblTotalFilteredCDP.Name = "lblTotalFilteredCDP";
            lblTotalFilteredCDP.Size = new Size(151, 19);
            lblTotalFilteredCDP.Text = "Filtrovaných CDP rámců: 0";
            // 
            // slblSeparator
            // 
            slblSeparator.AutoSize = false;
            slblSeparator.BorderStyle = Border3DStyle.Adjust;
            slblSeparator.Name = "slblSeparator";
            slblSeparator.Size = new Size(20, 19);
            // 
            // statusBar
            // 
            statusBar.Items.AddRange(new ToolStripItem[] { lblTotalCDP, lblTotalFilteredCDP, lblFiltered, lblThreadCount, slblSeparator });
            statusBar.Location = new Point(0, 437);
            statusBar.Margin = new Padding(4, 3, 4, 3);
            statusBar.Name = "statusBar";
            statusBar.Padding = new Padding(1, 0, 16, 0);
            statusBar.Size = new Size(744, 24);
            statusBar.Stretch = false;
            statusBar.TabIndex = 2;
            statusBar.Text = "statusStrip1";
            // 
            // lblFiltered
            // 
            lblFiltered.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            lblFiltered.BorderStyle = Border3DStyle.SunkenOuter;
            lblFiltered.DisplayStyle = ToolStripItemDisplayStyle.Text;
            lblFiltered.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFiltered.ForeColor = Color.Green;
            lblFiltered.Margin = new Padding(2, 3, 2, 2);
            lblFiltered.Name = "lblFiltered";
            lblFiltered.Size = new Size(83, 19);
            lblFiltered.Text = "FILTROVÁNO";
            // 
            // lblThreadCount
            // 
            lblThreadCount.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            lblThreadCount.BorderStyle = Border3DStyle.SunkenOuter;
            lblThreadCount.DisplayStyle = ToolStripItemDisplayStyle.Text;
            lblThreadCount.Name = "lblThreadCount";
            lblThreadCount.Size = new Size(110, 19);
            lblThreadCount.Text = "Aktivních vláken: 0";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { miPacketHex2Clipboard, toolStripSeparator2, miPacket2PcapFile });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(241, 54);
            // 
            // miPacketHex2Clipboard
            // 
            miPacketHex2Clipboard.Image = (Image)resources.GetObject("miPacketHex2Clipboard.Image");
            miPacketHex2Clipboard.Name = "miPacketHex2Clipboard";
            miPacketHex2Clipboard.Size = new Size(240, 22);
            miPacketHex2Clipboard.Text = "Kopírovat jako hex. proud bajtů";
            miPacketHex2Clipboard.Click += CopyPacketHexMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(237, 6);
            // 
            // miPacket2PcapFile
            // 
            miPacket2PcapFile.Image = (Image)resources.GetObject("miPacket2PcapFile.Image");
            miPacket2PcapFile.Name = "miPacket2PcapFile";
            miPacket2PcapFile.Size = new Size(240, 22);
            miPacket2PcapFile.Text = "Exportovat do souboru (.pcap)";
            miPacket2PcapFile.Click += ExportPacketMenuItem_Click;
            // 
            // PacketDisplayForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 461);
            Controls.Add(statusBar);
            Controls.Add(menuStrip1);
            Controls.Add(tabControl1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(704, 425);
            Name = "PacketDisplayForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "STARNET Discovery Tool";
            FormClosing += PacketDisplayForm_FormClosing;
            FormClosed += PacketDisplayForm_FormClosed;
            Load += PacketDisplayForm_Load;
            Shown += PacketDisplayForm_Shown;
            Resize += PacketDisplayForm_Resize;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            pnlTerminating.ResumeLayout(false);
            pnlTerminating.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)objectListView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusBar.ResumeLayout(false);
            statusBar.PerformLayout();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label lblPlatform;
        private System.Windows.Forms.Label lblPortID;
        private System.Windows.Forms.Label lblSWVersion;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblIPs;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miSettings;
        public System.Windows.Forms.ToolStripStatusLabel lblTotalCDP;
        public System.Windows.Forms.ToolStripStatusLabel lblTotalFilteredCDP;
        private System.Windows.Forms.ToolStripStatusLabel slblSeparator;
        private System.Windows.Forms.StatusStrip statusBar;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripStatusLabel lblFiltered;
        private System.Windows.Forms.Label lblInterface;
        private System.Windows.Forms.ToolStripStatusLabel lblThreadCount;
        private System.Windows.Forms.ToolStripMenuItem miWiKiLink;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.TabPage tabPage2;
        private BrightIdeasSoftware.ObjectListView objectListView1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem miPacketHex2Clipboard;
        private System.Windows.Forms.ToolStripMenuItem miPacket2PcapFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private BrightIdeasSoftware.OLVColumn olvColumn2;
        private BrightIdeasSoftware.OLVColumn olvColumn3;
        private BrightIdeasSoftware.OLVColumn olvColumn4;
        private BrightIdeasSoftware.OLVColumn olvColumn5;
        private BrightIdeasSoftware.OLVColumn olvColumn8;
        private BrightIdeasSoftware.OLVColumn olvColumn6;
        private BrightIdeasSoftware.OLVColumn olvColumn7;
        private BrightIdeasSoftware.OLVColumn olvColumn9;
        private BrightIdeasSoftware.OLVColumn olvColumn10;
        private BrightIdeasSoftware.OLVColumn olvColumn1;
        private System.Windows.Forms.ToolStripMenuItem miView;
        private System.Windows.Forms.ToolStripMenuItem miAlwaysOnTop;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Panel pnlTerminating;
        private System.Windows.Forms.Label lblTerminating;
        private System.Windows.Forms.ToolStripMenuItem miRegexLink;
        private BrightIdeasSoftware.OLVColumn olvColumn11;
    }
}
