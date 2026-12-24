namespace CDPSniffer.GUI
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal sealed class FilterPresetNameDialog : Form
    {
        private readonly TextBox _nameTextBox;

        public string PresetName => _nameTextBox.Text.Trim();

        public FilterPresetNameDialog(string title, string initialName = "")
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ShowIcon = false;
            ShowInTaskbar = false;
            TopMost = true;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(360, 108);

            Label nameLabel = new Label
            {
                AutoSize = true,
                Location = new Point(12, 12),
                Text = "Název předvolby:"
            };

            _nameTextBox = new TextBox
            {
                Location = new Point(12, 34),
                MaxLength = 64,
                Size = new Size(336, 23),
                Text = initialName
            };

            Button saveButton = new Button
            {
                Location = new Point(182, 68),
                Size = new Size(78, 27),
                Text = "Uložit"
            };
            saveButton.Click += SaveButton_Click;

            Button cancelButton = new Button
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(270, 68),
                Size = new Size(78, 27),
                Text = "Zrušit"
            };

            Controls.AddRange(new Control[] { nameLabel, _nameTextBox, saveButton, cancelButton });
            AcceptButton = saveButton;
            CancelButton = cancelButton;
            Shown += (_, _) =>
            {
                _nameTextBox.Focus();
                _nameTextBox.SelectAll();
            };
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show(
                    this,
                    "Zadej název předvolby.",
                    "Uložit filtr",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }

}
