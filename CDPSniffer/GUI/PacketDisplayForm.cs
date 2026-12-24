namespace CDPSniffer.GUI
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Drawing;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Windows.Forms;
    using BrightIdeasSoftware;
    using SharpPcap;
    using SharpPcap.LibPcap;

    /// <summary>
    /// Coordinates packet capture, filtering, and display in the main window.
    /// </summary>
    public partial class PacketDisplayForm : Form
    {
        private const string RepositoryUrl = "https://github.com/cizekmilan/starnet-discovery-tool";

        private const string RegexReferenceUrl =
            "https://docs.microsoft.com/cs-cz/dotnet/standard/base-types/regular-expression-language-quick-reference";

        // Maximum number of packets retained for display; oldest entries are removed first.
        private const int MaxDisplayedCdpPacketCount = 500;

        private sealed record TechnicalColumnOption(string Key, string Text, OLVColumn Column, bool DefaultVisible);

        public SettingsForm Settings { get; }

        private readonly List<PacketCaptureWorker> _captureWorkers = new List<PacketCaptureWorker>();

        private LinkLabel? _newVersionLink;

        private readonly BoundedList<CdpPacket> _receivedPackets = new BoundedList<CdpPacket>(MaxDisplayedCdpPacketCount);

        private static int _totalFilteredCdpPacketCount;

        private static int _totalCdpPacketCount;

        private readonly Updater _updater;

        private readonly ToolStripMenuItem _resetTechnicalColumnsMenuItem = new ToolStripMenuItem("Obnovit výchozí sloupce");

        private readonly ContextMenuStrip _technicalHeaderContextMenu;

        private readonly Dictionary<string, ToolStripMenuItem> _technicalColumnMenuItems = new Dictionary<string, ToolStripMenuItem>(StringComparer.OrdinalIgnoreCase);

        private IReadOnlyList<TechnicalColumnOption> _technicalColumnOptions = Array.Empty<TechnicalColumnOption>();

        private bool _isApplyingTechnicalColumnPreferences;

        public static int TotalFilteredCdpPacketCount => Volatile.Read(ref _totalFilteredCdpPacketCount);

        public static int TotalCdpPacketCount => Volatile.Read(ref _totalCdpPacketCount);

        internal static void IncrementFilteredCdpPacketCount() => Interlocked.Increment(ref _totalFilteredCdpPacketCount);

        internal static void IncrementCdpPacketCount() => Interlocked.Increment(ref _totalCdpPacketCount);

        public PacketDisplayForm()
        {
            InitializeComponent();
            ConfigureTechnicalColumnAccessors();
            _technicalHeaderContextMenu = new ContextMenuStrip(components!);
            InitializeTechnicalColumnMenu();

            Settings = new SettingsForm();
            Settings.FilterChanged += Settings_FilterChanged;
            AddCaptureInterfaces();
            this.TopMost = miAlwaysOnTop.Checked;

            if (objectListView1.EmptyListMsgOverlay is TextOverlay textOverlay)
            {
                textOverlay.TextColor = Color.LightGray;
                textOverlay.BackColor = Color.WhiteSmoke;
                textOverlay.BorderColor = Color.LightGray;
                textOverlay.Font = new Font("Tahoma", 24);
            }
            this.objectListView1.EmptyListMsg = "Zatím žádné zachycené rámce";

            // Group by the selected model property instead of adding a hidden column.
            // https://stackoverflow.com/questions/38550039/how-to-group-items-in-objectlistview
            objectListView1.GetColumn(0).GroupKeyGetter = item =>
                ((CdpPacket)item).DeviceId?.DeviceId ?? string.Empty;

            _updater = new Updater();
            CenterControlInParent(pictureBox);
            StartCaptureWorkers();
        }

        private void ConfigureTechnicalColumnAccessors()
        {
            olvColumn2.AspectGetter = item => ((CdpPacket)item).Addresses?.FormattedAddresses ?? string.Empty;
            olvColumn3.AspectGetter = item => ((CdpPacket)item).PortId?.PortId ?? string.Empty;
            olvColumn4.AspectGetter = item => ((CdpPacket)item).SoftwareVersion?.SoftwareVersion ?? string.Empty;
            olvColumn5.AspectGetter = item => ((CdpPacket)item).Platform?.Platform ?? string.Empty;
            olvColumn8.AspectGetter = item => ((CdpPacket)item).IpPrefix?.HexValue ?? string.Empty;
            olvColumn6.AspectGetter = item => ((CdpPacket)item).VtpManagementDomain?.HexValue ?? string.Empty;
            olvColumn7.AspectGetter = item => ((CdpPacket)item).NativeVlan?.HexValue ?? string.Empty;
            olvColumn9.AspectGetter = item => ((CdpPacket)item).Duplex?.HexValue ?? string.Empty;
            olvColumn10.AspectGetter = item => ((CdpPacket)item).UnknownTlv?.HexValue ?? string.Empty;
            olvColumn11.AspectGetter = item => ((CdpPacket)item).CaptureInterfaceDescription ?? string.Empty;
        }

        private void InitializeTechnicalColumnMenu()
        {
            _technicalColumnOptions = new[]
            {
                new TechnicalColumnOption("timestamp", olvColumn1.Text, olvColumn1, true),
                new TechnicalColumnOption("addresses", olvColumn2.Text, olvColumn2, true),
                new TechnicalColumnOption("port", olvColumn3.Text, olvColumn3, true),
                new TechnicalColumnOption("software-version", olvColumn4.Text, olvColumn4, true),
                new TechnicalColumnOption("platform", olvColumn5.Text, olvColumn5, true),
                new TechnicalColumnOption("ip-prefix", olvColumn8.Text, olvColumn8, false),
                new TechnicalColumnOption("mgmt-domain", olvColumn6.Text, olvColumn6, false),
                new TechnicalColumnOption("native-vlan", olvColumn7.Text, olvColumn7, false),
                new TechnicalColumnOption("duplex", olvColumn9.Text, olvColumn9, false),
                new TechnicalColumnOption("other", olvColumn10.Text, olvColumn10, false),
                new TechnicalColumnOption("interface", olvColumn11.Text, olvColumn11, true)
            };

            foreach (TechnicalColumnOption option in _technicalColumnOptions)
            {
                ToolStripMenuItem menuItem = new ToolStripMenuItem(option.Text)
                {
                    Name = $"miColumn_{option.Key}",
                    CheckOnClick = option.Column.Hideable,
                    Enabled = option.Column.Hideable,
                    Checked = option.DefaultVisible,
                    Tag = option
                };
                menuItem.CheckedChanged += TechnicalColumnMenuItem_CheckedChanged;
                _technicalHeaderContextMenu.Items.Add(menuItem);
                _technicalColumnMenuItems.Add(option.Key, menuItem);
            }

            _resetTechnicalColumnsMenuItem.Name = "miResetTechnicalColumns";
            _resetTechnicalColumnsMenuItem.Click += ResetTechnicalColumnsMenuItem_Click;

            _technicalHeaderContextMenu.Items.AddRange(new ToolStripItem[]
            {
                new ToolStripSeparator(),
                _resetTechnicalColumnsMenuItem
            });

            objectListView1.SelectColumnsOnRightClick = false;
            objectListView1.ColumnRightClick += PacketListView_ColumnRightClick;

            ApplyTechnicalColumnPreferences(Properties.Settings.Default.TechnicalVisibleColumns);
        }

        private void ApplyTechnicalColumnPreferences(string visibleColumns)
        {
            HashSet<string> visibleKeys = new HashSet<string>(
                visibleColumns.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
                StringComparer.OrdinalIgnoreCase);

            SetTechnicalColumnVisibility(visibleKeys);
        }

        private void SetTechnicalColumnVisibility(IReadOnlySet<string>? visibleKeys)
        {
            _isApplyingTechnicalColumnPreferences = true;
            try
            {
                foreach (TechnicalColumnOption option in _technicalColumnOptions)
                {
                    bool isVisible = option.Column.Hideable && visibleKeys is not null
                        ? visibleKeys.Contains(option.Key)
                        : option.DefaultVisible;
                    option.Column.IsVisible = isVisible;
                    _technicalColumnMenuItems[option.Key].Checked = isVisible;
                }
            }
            finally
            {
                _isApplyingTechnicalColumnPreferences = false;
            }

            objectListView1.RebuildColumns();
        }

        private void TechnicalColumnMenuItem_CheckedChanged(object? sender, EventArgs e)
        {
            if (_isApplyingTechnicalColumnPreferences ||
                sender is not ToolStripMenuItem menuItem ||
                menuItem.Tag is not TechnicalColumnOption option ||
                !option.Column.Hideable)
            {
                return;
            }

            option.Column.IsVisible = menuItem.Checked;
            objectListView1.RebuildColumns();
            SaveTechnicalColumnPreferences();
        }

        private void ResetTechnicalColumnsMenuItem_Click(object? sender, EventArgs e)
        {
            SetTechnicalColumnVisibility(visibleKeys: null);
            SaveTechnicalColumnPreferences();
        }

        private void SaveTechnicalColumnPreferences()
        {
            Properties.Settings.Default.TechnicalVisibleColumns = string.Join(
                ";",
                _technicalColumnOptions
                    .Where(option => option.Column.Hideable && option.Column.IsVisible)
                    .Select(option => option.Key));
            Properties.Settings.Default.Save();
        }

        private void PacketListView_ColumnRightClick(object sender, ColumnClickEventArgs e)
        {
            _technicalHeaderContextMenu.Show(Cursor.Position);
        }

        private void Settings_FilterChanged(Regex regex)
        {
            foreach (CdpPacket packet in _receivedPackets)
            {
                packet.IsFilteredOut = !regex.IsMatch(packet.DeviceId?.DeviceId ?? string.Empty);
            }

            this.objectListView1.UpdateObjects(_receivedPackets);
        }

        private void Updater_NewVersionAvailable(string fileUrl)
        {
            _newVersionLink = new LinkLabel();
            _newVersionLink.Name = "llNewVersionLink";
            _newVersionLink.AutoSize = true;
            _newVersionLink.Font = new Font(Font, FontStyle.Bold);
            _newVersionLink.TextAlign = ContentAlignment.MiddleCenter;
            _newVersionLink.VisitedLinkColor = Color.Red;
            _newVersionLink.LinkColor = Color.Red;
            _newVersionLink.LinkBehavior = LinkBehavior.HoverUnderline;
            _newVersionLink.Text = "Je k dispozici nová verze aplikace!";
            _newVersionLink.LinkClicked += NewVersionLink_LinkClicked;

            statusBar.Items.Add(new ToolStripControlHost(_newVersionLink));
            slblSeparator.Spring = true;

            _newVersionLink.Tag = fileUrl;
            _newVersionLink.Links.Add(0, fileUrl.Length, fileUrl);
        }

        public void OpenUpdateLink()
        {
            if (_newVersionLink?.Tag is string downloadUrl)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = downloadUrl,
                    UseShellExecute = true
                });
            }
        }

        private void NewVersionLink_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenUpdateLink();
        }

        private void Settings_CaptureInterfaceCheckedChanged(ICaptureDevice device, bool isChecked)
        {
            PacketCaptureWorker? captureWorker = _captureWorkers.Find(worker => worker.Device.Equals(device));
            if (captureWorker is null)
            {
                return;
            }
            captureWorker.IsPaused = !isChecked;
            Debug.Print(string.Format("Capture worker {0} state changed -> {1}", captureWorker.Device.Description, isChecked));

            lblThreadCount.Text = string.Format("Aktivních vláken: {0}", GetActiveCaptureCount());
        }

        private int GetActiveCaptureCount()
        {
            return _captureWorkers.Count(worker => !worker.IsPaused);
        }

        private CdpPacket ParsePacket(RawCapture rawCapture)
        {
            CdpPacket cdpPacket = new CdpPacket(rawCapture);
            cdpPacket.Parse();
            return cdpPacket;
        }

        private void StartCaptureWorkers()
        {
            List<KeyValuePair<ICaptureDevice, bool>> enabledDevices = Settings.InterfaceList.GetEnabledInterfaces();

            if (enabledDevices.Count == 0) // This should not happen, but handle it defensively.
                MessageBox.Show(
                    "Musí být vybráno alespoň jedno síťové rozhraní.",
                    "Varování",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
            else
            {
                // Create a worker for each interface, including unchecked interfaces.
                foreach (KeyValuePair<ICaptureDevice, bool> entry in enabledDevices)
                {
                    PacketCaptureWorker captureWorker = new PacketCaptureWorker(
                        entry.Key,
                        "ether multicast and ether dst 01:00:0c:cc:cc:cc",
                        ParsePacket,
                        this,
                        Settings);

                    _captureWorkers.Add(captureWorker);

                    // Keep unchecked interfaces available without starting their worker.
                    if (!entry.Value) captureWorker.IsPaused = true;

                    if (!captureWorker.IsReady)
                    {
                        MessageBox.Show(captureWorker.ErrorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        captureWorker.Start();
                    }
                }

                lblThreadCount.Text = string.Format("Aktivních vláken: {0}", GetActiveCaptureCount());
            }

            Settings.CaptureInterfaceCheckedChanged += Settings_CaptureInterfaceCheckedChanged;
        }


        /// <summary>
        /// Populates the interface list in the settings window.
        /// </summary>
        private void AddCaptureInterfaces()
        {
            CaptureDeviceList allDevices = CaptureDeviceList.Instance;
            if (allDevices.Count == 0)
            {
                MessageBox.Show(
                    "No interfaces found! Make sure Npcap/WinPcap is installed.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            foreach (ICaptureDevice device in allDevices)
            {
                Settings.InterfaceList.AddInterface(device);
            }

            // Sort alphabetically, with enabled interfaces before disabled ones.
            Settings.InterfaceList.Sorted = true;
        }

        public void AddCapturedPacket(CdpPacket packet)
        {
            // Update the standard view.
            if (!packet.IsFilteredOut)
            {
                lblPortID.Text = packet.PortId?.PortId ?? string.Empty;
                lblPlatform.Text = packet.Platform?.Platform ?? string.Empty;
                lblSWVersion.Text = packet.SoftwareVersion?.SoftwareVersion ?? string.Empty;
                lblSource.Text = packet.DeviceId?.DeviceId ?? string.Empty;
                lblIPs.Text = packet.Addresses?.FormattedAddresses ?? string.Empty;
                lblInterface.Text = packet.CaptureInterfaceDescription ?? string.Empty;
                pictureBox.Hide();
                lblPortID.Show();
                lblPlatform.Show();
                lblSWVersion.Show();
                lblSource.Show();
                lblIPs.Show();
                lblInterface.Show();
            }

            CdpPacket? evictedPacket = _receivedPackets.Count == MaxDisplayedCdpPacketCount
                ? _receivedPackets[0]
                : null;
            _receivedPackets.Add(packet);

            // Keep the technical view in sync with the bounded packet history.
            if (evictedPacket is not null)
            {
                objectListView1.RemoveObject(evictedPacket);
            }

            objectListView1.AddObject(packet);
        }

        private void SettingsMenuItem_Click(object sender, EventArgs e)
        {
            Settings.ShowDialog(this);

            if (Settings.cbFilter.Checked)
            {
                lblFiltered.Text = "FILTROVÁNO";
                lblFiltered.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblFiltered.Text = "NEFILTROVÁNO";
                lblFiltered.ForeColor = Color.Red;
            }
        }

        private void AlwaysOnTopMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = miAlwaysOnTop.Checked;
        }

        private void CenterControlInParent(Control control)
        {
            int xPosition = (tabPage1.Width / 2) - (control.Width / 2);
            int yPosition = (tabPage1.Height / 2) - (control.Height / 2);
            control.Location = new Point(xPosition, yPosition);
            control.Anchor = AnchorStyles.None;
        }

        private void PacketDisplayForm_Resize(object sender, EventArgs e)
        {
            CenterControlInParent(pictureBox);
        }

        // Show the closing panel above the active tab.
        private void MainTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            pnlTerminating.Parent = e.TabPage;
            pnlTerminating.BringToFront();
        }

        private void PacketDisplayForm_Load(object sender, EventArgs e)
        {
            // Load user settings.
            miAlwaysOnTop.Checked = Properties.Settings.Default.AlwaysOnTop;
            Settings.cbFilter.Checked = Properties.Settings.Default.cbFilter;
            Settings.txtFilter.Text = Properties.Settings.Default.Filter;
        }

        private void PacketDisplayForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            foreach (PacketCaptureWorker captureWorker in _captureWorkers)
            {
                captureWorker.Stop();
            }
        }

        private void PacketDisplayForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CenterControlInParent(pnlTerminating);
            pnlTerminating.Visible = true;
            Refresh();

            // Save user settings.
            Properties.Settings.Default.AlwaysOnTop = miAlwaysOnTop.Checked;
            Properties.Settings.Default.cbFilter = Settings.cbFilter.Checked;
            Properties.Settings.Default.Filter = Settings.txtFilter.Text;
            Properties.Settings.Default.Save();
        }


        private void RepositoryMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = RepositoryUrl, UseShellExecute = true });
        }

        private void RegexHelpMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = RegexReferenceUrl, UseShellExecute = true });
        }

        private void AboutMenuItem_Click(object sender, EventArgs e)
        {
            _updater.NewVersionAvailable -= Updater_NewVersionAvailable;
            new AboutForm(_updater, this).ShowDialog(this);
        }


        private async void PacketDisplayForm_Shown(object sender, EventArgs e)
        {
            _updater.NewVersionAvailable += Updater_NewVersionAvailable;
            await _updater.DownloadVersionInfoAsync();
        }


        private void PacketListView_CellRightClick(object sender, CellRightClickEventArgs e)
        {
            if (e.Model != null)
            {
                CdpPacket packet = (CdpPacket)e.Model;
                miPacketHex2Clipboard.Tag = packet;
                miPacket2PcapFile.Tag = packet;

                // Attach the context menu to the corresponding ObjectListView cell.
                e.MenuStrip = this.contextMenuStrip1;
            }
        }

        private void CopyPacketHexMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem { Tag: CdpPacket packet })
            {
                return;
            }

            Clipboard.SetText(packet.ToHexString(addSpaces: false));
        }

        private void ExportPacketMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is not ToolStripMenuItem { Tag: CdpPacket packet })
            {
                return;
            }

            using SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Wireshark/tcpdump (*.pcap)|*.pcap";
            saveFileDialog.Title = "Uložit rámec jako";
            saveFileDialog.FileName = string.Format(
                "{0} {1}.pcap",
                packet.DeviceId?.DeviceId ?? "cdp-frame",
                packet.Capture.Timeval.Date.ToString("yyyy-MM-dd HH-mm-ss"));
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            CaptureFileWriterDevice pcapFile = new CaptureFileWriterDevice(saveFileDialog.FileName);
            pcapFile.Open();
            try
            {
                pcapFile.Write(HexConverter.ToBytes(packet.ToHexString(addSpaces: false)));
            }
            finally
            {
                pcapFile.Close();
            }
        }


        private void PacketListView_FormatRow(object sender, FormatRowEventArgs e)
        {
            CdpPacket packet = (CdpPacket)e.Model;

            // Highlight newly added rows that match the current filter.
            // Changing the filter reevaluates the packets already captured.
            if (Settings.cbFilter.Checked && !packet.IsFilteredOut)
            {
                e.Item.BackColor = SystemColors.Info;
            }
        }

        private void PacketListView_AboutToCreateGroups(object sender, CreateGroupsEventArgs e)
        {
            foreach (OLVGroup group in e.Groups)
            {
                group.Header = string.Format("{0} ({1})", group.Header, group.Items.Count);
            }
        }

    }
}
