namespace CDPSniffer.GUI
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using CustomCheckedListBox;
    using SharpPcap;

    public partial class SettingsForm : Form
    {
        public event Action<Regex>? FilterChanged;
        public event Action<ICaptureDevice, bool>? CaptureInterfaceCheckedChanged;

        public EnhancedCheckedListBox InterfaceList { get; private set; }

        private readonly List<FilterPreset> _filterPresets;

        private bool _isLoadingFilterPreset;

        public SettingsForm()
        {
            InitializeComponent();

            _filterPresets = FilterPresetStore.LoadOrInitialize();
            cmbFilterPresets.DisplayMember = nameof(FilterPreset.Name);
            cmbFilterPresets.Items.AddRange(_filterPresets.Cast<object>().ToArray());
            cmbFilterPresets.Enabled = _filterPresets.Count > 0;

            cbFilter.Checked = true;
            txtFilter.Text = Properties.Settings.Default.Filter;
            txtFilter.Enabled = true;

            FilterTextBox_TextChanged(txtFilter, EventArgs.Empty);

            int matchingPresetIndex = _filterPresets.FindIndex(preset =>
                string.Equals(preset.Pattern, txtFilter.Text, StringComparison.Ordinal));
            if (matchingPresetIndex >= 0)
            {
                cmbFilterPresets.SelectedIndex = matchingPresetIndex;
            }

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


        private void FilterTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!_isLoadingFilterPreset)
            {
                cmbFilterPresets.SelectedIndex = -1;
            }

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

        private void FilterPresetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnDeleteFilterPreset.Enabled = cmbFilterPresets.SelectedItem is FilterPreset;
            if (cmbFilterPresets.SelectedItem is not FilterPreset preset)
            {
                return;
            }

            bool patternChanged = !string.Equals(txtFilter.Text, preset.Pattern, StringComparison.Ordinal);
            _isLoadingFilterPreset = true;
            try
            {
                cbFilter.Checked = true;
                txtFilter.Enabled = true;
                txtFilter.Text = preset.Pattern;
            }
            finally
            {
                _isLoadingFilterPreset = false;
            }

            if (!patternChanged && IsValidRegexPattern(preset.Pattern))
            {
                FilterChanged?.Invoke(new Regex(preset.Pattern));
            }
        }

        private void SaveFilterPresetButton_Click(object sender, EventArgs e)
        {
            if (!IsValidRegexPattern(txtFilter.Text))
            {
                MessageBox.Show(
                    this,
                    "Neplatný regulární výraz nelze uložit.",
                    "Uložit filtr",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string initialName = (cmbFilterPresets.SelectedItem as FilterPreset)?.Name ?? string.Empty;
            using FilterPresetNameDialog dialog = new FilterPresetNameDialog("Uložit filtr", initialName);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string presetName = dialog.PresetName;
            int existingIndex = _filterPresets.FindIndex(preset =>
                string.Equals(preset.Name, presetName, StringComparison.OrdinalIgnoreCase));

            if (existingIndex >= 0)
            {
                DialogResult overwriteResult = MessageBox.Show(
                    this,
                    $"Předvolba „{presetName}“ už existuje. Chceš ji přepsat?",
                    "Uložit filtr",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (overwriteResult != DialogResult.Yes)
                {
                    return;
                }

                _filterPresets[existingIndex] = new FilterPreset(presetName, txtFilter.Text);
            }
            else
            {
                if (_filterPresets.Count >= FilterPresetStore.MaximumPresetCount)
                {
                    MessageBox.Show(
                        this,
                        $"Lze uložit nejvýše {FilterPresetStore.MaximumPresetCount} předvoleb. Nejprve některou odstraň.",
                        "Uložit filtr",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                _filterPresets.Add(new FilterPreset(presetName, txtFilter.Text));
            }

            FilterPresetStore.Save(_filterPresets);
            RefreshFilterPresetComboBox(presetName);
        }

        private void DeleteFilterPresetButton_Click(object sender, EventArgs e)
        {
            if (cmbFilterPresets.SelectedItem is not FilterPreset selectedPreset)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                this,
                $"Opravdu chceš odstranit předvolbu „{selectedPreset.Name}“?",
                "Odstranit předvolbu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return;
            }

            _filterPresets.Remove(selectedPreset);
            FilterPresetStore.Save(_filterPresets);
            RefreshFilterPresetComboBox(selectedName: null);
        }

        private void RefreshFilterPresetComboBox(string? selectedName)
        {
            cmbFilterPresets.BeginUpdate();
            try
            {
                cmbFilterPresets.Items.Clear();
                cmbFilterPresets.Items.AddRange(_filterPresets.Cast<object>().ToArray());
                cmbFilterPresets.Enabled = _filterPresets.Count > 0;

                int selectedIndex = selectedName is null
                    ? -1
                    : _filterPresets.FindIndex(preset =>
                        string.Equals(preset.Name, selectedName, StringComparison.OrdinalIgnoreCase));
                cmbFilterPresets.SelectedIndex = selectedIndex;
                btnDeleteFilterPreset.Enabled = selectedIndex >= 0;
            }
            finally
            {
                cmbFilterPresets.EndUpdate();
            }
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }
    }
}
