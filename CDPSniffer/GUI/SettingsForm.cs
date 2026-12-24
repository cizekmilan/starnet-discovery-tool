namespace CDPSniffer.GUI
{
    using System;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using CustomCheckedListBox;
    using SharpPcap;

    public partial class SettingsForm : Form
    {
        public event Action<Regex>? FilterChanged;
        public event Action<ICaptureDevice, bool>? CaptureInterfaceCheckedChanged;

        public EnhancedCheckedListBox InterfaceList { get; private set; }

        public SettingsForm()
        {
            InitializeComponent();

            cbFilter.Checked = true;
            txtFilter.Text = Properties.Settings.Default.Filter;
            txtFilter.Enabled = true;

            FilterTextBox_TextChanged(txtFilter, EventArgs.Empty);

            InterfaceList = new EnhancedCheckedListBox
            {
                Location = new Point(12, 12),
                Size = new Size(420, 180)
            };
            Controls.Add(InterfaceList);
            InterfaceList.InterfaceCheckedChanged += InterfaceList_CaptureInterfaceCheckedChanged;
        }

        private void InterfaceList_CaptureInterfaceCheckedChanged(ICaptureDevice device, bool isChecked)
        {
            CaptureInterfaceCheckedChanged?.Invoke(device, isChecked);
        }


        private void FilterCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            txtFilter.Enabled = cbFilter.Checked;
            if (!txtFilter.Enabled)
                txtFilter.Text = "";
        }


        public static bool IsValidRegexPattern(string pattern)
        {
            try
            {
                new Regex(pattern);
            }
            catch (ArgumentException)
            {
                return false;
            }

            return true;
        }


        private void NatFilterButton_Click(object sender, EventArgs e)
        {
            cbFilter.Checked = true;
            txtFilter.Enabled = true;
            txtFilter.Text = Properties.Settings.Default.NATFilter;
        }

        private void FilterTextBox_TextChanged(object sender, EventArgs e)
        {
            if (IsValidRegexPattern(txtFilter.Text))
            {
                lblRegexOK.Text = "Regulární výraz OK";
                lblRegexOK.ForeColor = System.Drawing.Color.Green;
                if (cbFilter.Checked)
                    FilterChanged?.Invoke(new Regex(txtFilter.Text));
            }
            else
            {
                lblRegexOK.Text = "Regulární výraz je neplatný";
                lblRegexOK.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
