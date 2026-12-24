// #define TEST

namespace CDPSniffer
{
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.IO;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Threading.Channels;
    using System.Windows.Forms;
    using CDPSniffer.GUI;
    using SharpPcap;

    delegate CdpPacket PacketProcessor(RawCapture rawCapture);

    /// <summary>
    /// Captures packets from one interface, parses CDP frames, and reports them to the UI.
    /// </summary>
    class PacketCaptureWorker
    {
        private const int CaptureQueueCapacity = 1024;

        private readonly Channel<RawCapture> _capturedPackets = Channel.CreateBounded<RawCapture>(
            new BoundedChannelOptions(CaptureQueueCapacity)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            });

        private BackgroundWorker? _backgroundWorker;
        public event Action<string>? CaptureEnded;

        private readonly ICaptureDevice _device;
        public string? ErrorMessage { get; private set; }
        public bool IsReady { get; private set; }
        private readonly PacketProcessor _packetProcessor;

        public int CdpPacketCount { get; private set; }
        private volatile bool _isPaused;
        public bool IsPaused
        {
            get => _isPaused;
            set => _isPaused = value;
        }

        private readonly PacketDisplayForm _packetDisplay;
        private readonly SettingsForm _settingsForm;

        /// <summary>
        /// Initializes a packet capture worker for one interface.
        /// </summary>
        /// <param name="device">The interface that captures packets.</param>
        /// <param name="captureFilter">The capture filter applied to the interface.</param>
        /// <param name="packetProcessor">Processes each captured packet.</param>
        /// <param name="packetDisplay">The window that displays captured packets.</param>
        /// <param name="settingsForm">The window that contains capture settings.</param>
        public PacketCaptureWorker(ICaptureDevice device, string captureFilter, PacketProcessor packetProcessor, PacketDisplayForm packetDisplay, SettingsForm settingsForm)
        {
            _device = device;
            _packetProcessor = packetProcessor;
            _packetDisplay = packetDisplay;
            _settingsForm = settingsForm;
            IsPaused = false;
            CdpPacketCount = 0;
            IsReady = true;
            device.OnPacketArrival += new PacketArrivalEventHandler(Device_PacketArrival);

            try
            {
                device.Open(DeviceModes.Promiscuous, 1000);
                device.Filter = captureFilter;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                IsReady = false;
                ErrorMessage = e.Message;
            }


            if (IsReady)
            {
                _backgroundWorker = new BackgroundWorker();
                _backgroundWorker.WorkerSupportsCancellation = true;
                _backgroundWorker.WorkerReportsProgress = true;
                _backgroundWorker.RunWorkerCompleted += BackgroundWorker_RunWorkerCompleted;
                // BackgroundWorker raises this event on the UI thread, so UI updates are safe here.
                _backgroundWorker.ProgressChanged += BackgroundWorker_ProgressChanged;
                _backgroundWorker.DoWork += BackgroundWorker_DoWork;
            }
        }

        public ICaptureDevice Device => _device;

        private void Device_PacketArrival(object sender, PacketCapture e)
        {
            RawCapture capturedPacket = e.GetPacket();
            Debug.Print(BitConverter.ToString(capturedPacket.Data).Replace("-", " "));
            if (!IsPaused)
            {
                _capturedPackets.Writer.TryWrite(capturedPacket);
            }
        }

#if TEST
        private static readonly string[] SampleCdpPackets = new string[] {
            "01000CCCCCCC00156DDAA3340066AAAA0300000C20000178D05C0001001441505F322E345F4E616E6F5F766F727300020011000000010101CC00040AC90B270004000800000001000500265853322E6172323331362E76332E332E322E343235372E3039303231342E31343531000600074E5332",
            "01000CCCCCCC085531B5720E006BAAAA0300000C20000178E63E00010015486F74656C5F574946495F726F7574657200020011000000010101CC00040A0B8032000300126574686572312D67617465776179000400080000000100050013362E34372E382028737461626C65290006000C4D696B726F54696B",
            "01000CCCCCCCE48D8C1C54050078AAAA0300000C20000178BC6B0001000F496F542D537461726E657400020011000000010101CC00040A0B8AFE00030025627269646765325F77616E2F6574686572335F6D696C616E5F77616E5F74657374000400080000000100050013362E34382E312028737461626C65290006000C4D696B726F54696B",
            "01000CCCCCCC9C69B46119B80097AAAA0300000C200001B476F1000100146E61742D312E737461726E65742E637A00020011000000010101CC00040AC90B210003000B766C616E3130320004000800000010000500494C696E757820342E31352E302D3132392D67656E6572696320233133322D5562756E747520534D5020546875204465632031302031343A30323A32362055544320323032300006000A7838365F3634",
            "01000CCCCCCC000C42F118DE0055AAAA0300000C200001783DB3000100145056543431325F444843505F4E4154310003000B766C616E313032000400080000000100050016362E34352E3820286C6F6E672D7465726D290006000C4D696B726F54696B",
            "01000CCCCCCCB869F4988A500072AAAA0300000C2000017870A500010014505654683E44766F72616B6F7661313400020011000000010101CC00040AC90B220003001C627269646765312F776C616E36302D73746174696F6E2D31000400080000000100050011362E34382028737461626C65290006000C4D696B726F54696B",
            "01000CCCCCCCC4AD34D8447A0070AAAA0300000C20000178E3AF0001001A53572D44766F72616B6F766131345F7374726563686100020011000000010101CC00040AC90B2500030012627269646765312F657468657231000400080000000100050013362E34362E322028737461626C65290006000C4D696B726F54696B",
            "01000CCCCCCC4C5E0C49E94F006AAAAA0300000C20000178654F0001001C566F72735F6B616E63656C6172655F44766F72616B6F766100020011000000010101CC00040A0B1BFE0003000A657468657231000400080000000100050013362E34342E332028737461626C65290006000C4D696B726F54696B",
            "01000CCCCCCCD4CA6D33B7180064AAAA0300000C2000017842EF0001001553575F44766F72616B6F766131345F377000020011000000010101CC00040AC90B240003000B62726964676531000400080000000100050013362E34312E332028737461626C65290006000C4D696B726F54696B"
        };

        private readonly Random _random = new Random();
#endif

        private void BackgroundWorker_DoWork(object? sender, DoWorkEventArgs e)
        {
            if (sender is not BackgroundWorker backgroundWorker)
            {
                e.Cancel = true;
                return;
            }

            _device.StartCapture();
            while (!backgroundWorker.CancellationPending)
            {
#if TEST
                int index = _random.Next(SampleCdpPackets.Length);
                RawCapture samplePacket = new RawCapture(LinkLayers.Ethernet, new PosixTimeval(), HexConverter.ToBytes(SampleCdpPackets[index]));
                _capturedPackets.Writer.TryWrite(samplePacket);
                Debug.Print(BitConverter.ToString(samplePacket.Data).Replace("-", ":"));
#endif
                RawCapture capturedPacket;
                try
                {
                    capturedPacket = _capturedPackets.Reader.ReadAsync().AsTask().GetAwaiter().GetResult();
                }
                catch (ChannelClosedException)
                {
                    e.Cancel = true;
                    break;
                }

                if (backgroundWorker.CancellationPending)
                {
                    e.Cancel = true;
                    break;
                }

                if (IsPaused)
                {
                    continue;
                }

                CdpPacket? cdpPacket = null;
                try
                {
                    cdpPacket = _packetProcessor(capturedPacket);
                }
                catch (InvalidDataException exception)
                {
                    Debug.WriteLine($"Ignoring malformed captured frame: {exception.Message}");
                }

                if (cdpPacket is not null)
                {
                    cdpPacket.CaptureInterfaceDescription = _device.Description;
                    if (cdpPacket.IsCdpPacket)
                    {
                        CdpPacketCount++;
                        PacketDisplayForm.IncrementCdpPacketCount();

                        if (_settingsForm.cbFilter.Checked)
                        {
                            try
                            {
                                Regex filterRegex = new Regex(_settingsForm.txtFilter.Text);
                                if (filterRegex.IsMatch(cdpPacket.DeviceId?.DeviceId ?? string.Empty))
                                {
                                    cdpPacket.IsFilteredOut = false;
                                    PacketDisplayForm.IncrementFilteredCdpPacketCount();
                                }
                                else
                                {
                                    cdpPacket.IsFilteredOut = true;
                                }

                                backgroundWorker.ReportProgress(0, cdpPacket);
                            }
                            catch (ArgumentException)
                            {
                                // Ignore an invalid regular expression and keep the captured frame.
                                backgroundWorker.ReportProgress(0, cdpPacket);
                            }
                        }
                        else
                        {
                            backgroundWorker.ReportProgress(0, cdpPacket);
                        }
#if TEST
                        Thread.Sleep(_random.Next(2000, 5000));
#endif
                    }
                }
            }
        }

        public void Start()
        {
            if (IsReady)
            {
                _backgroundWorker?.RunWorkerAsync();
            }
        }

        public void Stop()
        {
            if (IsReady)
            {
                _capturedPackets.Writer.TryComplete();
                _backgroundWorker?.CancelAsync();
                try
                {
                    _device.StopCapture();
                }
                finally
                {
                    _device.Close();
                }
            }
        }

        private void BackgroundWorker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
        {
            if (e.UserState is not CdpPacket cdpPacket)
            {
                return;
            }

            _packetDisplay.lblTotalCDP.Text = "Celkem CDP rámců: " + PacketDisplayForm.TotalCdpPacketCount;
            _packetDisplay.lblTotalFilteredCDP.Text = "Filtrovaných CDP rámců: " + PacketDisplayForm.TotalFilteredCdpPacketCount;
            _packetDisplay.AddCapturedPacket(cdpPacket);
        }

        private void BackgroundWorker_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            CaptureEnded?.Invoke(" - konec");
        }
    }
}
