namespace CDPSniffer.GUI
{
    using System;
    using System.Diagnostics;
    using System.Windows.Forms;
    using SharpPcap;

    /// <summary>
    /// Displays application information and checks for available updates.
    /// </summary>
    public partial class AboutForm : Form
    {
        private readonly Updater _updater;
        private readonly PacketDisplayForm _mainWindow;

        private enum NewVersionStatus
        {
            Unknown,
            Available,
            NotAvailable,
            Error
        }

        private NewVersionStatus _versionStatus = NewVersionStatus.Unknown;

        public AboutForm(Updater updater, PacketDisplayForm mainWindow)
        {
            InitializeComponent();
            _updater = updater;
            _mainWindow = mainWindow;
            _updater.NewVersionAvailable += Updater_NewVersionAvailable;
            _updater.DownloadError += Updater_DownloadError;
            _updater.UpdateNotAvailable += Updater_UpdateNotAvailable;
            lblCurrentVersion.Text = string.Format("version {0}", _updater.GetCurrentVersion());

            try
            {
                lblNpcapVer.Text = Pcap.Version;
            }
            catch
            {
                lblNpcapVer.Text = "Informace o Npcap (WinPcap) verzi není dostupná";
            }
        }

        private void UpdateCheckButtonStatus(NewVersionStatus versionStatus)
        {
            switch (versionStatus)
            {
                case NewVersionStatus.Error:
                    btnCheckUpdate.Text = "Kontrola dostupnosti verze selhala.";
                    btnCheckUpdate.Enabled = false;
                    break;
                case NewVersionStatus.NotAvailable:
                    btnCheckUpdate.Text = "Nyní používáte nejnovější verzi.";
                    btnCheckUpdate.Enabled = false;
                    break;
                case NewVersionStatus.Available:
                    btnCheckUpdate.Text = "Zjištěna nová verze, aktualizovat?";
                    break;
            }
        }

        private async void CheckUpdateButton_Click(object sender, EventArgs e)
        {
            switch (_versionStatus)
            {
                case NewVersionStatus.Unknown:
                    await _updater.DownloadVersionInfoAsync();
                    break;
                case NewVersionStatus.Available:
                    {
                        Close();
                        _mainWindow.OpenUpdateLink();
                    }
                    break;
            }
        }

        private void Updater_DownloadError(string errorMessage)
        {
            _versionStatus = NewVersionStatus.Error;
            UpdateCheckButtonStatus(_versionStatus);
        }

        private void Updater_UpdateNotAvailable()
        {
            _versionStatus = NewVersionStatus.NotAvailable;
            UpdateCheckButtonStatus(_versionStatus);
        }

        private void Updater_NewVersionAvailable(string fileUrl)
        {
            _versionStatus = NewVersionStatus.Available;
            UpdateCheckButtonStatus(_versionStatus);
        }

        private void UrlLinkLabel_LinkClicked(object sender, EventArgs e)
        {
            LinkLabel clicked = (LinkLabel)sender;
            Process.Start(new ProcessStartInfo { FileName = clicked.Text, UseShellExecute = true });
        }

        private void EmailLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string command = "mailto:cizek.milan@seznam.cz?subject=STARNET Discovery Tool";
            Process.Start(new ProcessStartInfo { FileName = command, UseShellExecute = true });
        }

        private void AboutForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _updater.NewVersionAvailable -= Updater_NewVersionAvailable;
            _updater.DownloadError -= Updater_DownloadError;
            _updater.UpdateNotAvailable -= Updater_UpdateNotAvailable;
        }
    }
}
