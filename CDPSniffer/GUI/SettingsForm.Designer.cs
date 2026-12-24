namespace CDPSniffer.GUI
{
    partial class SettingsForm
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
            cbFilter = new CheckBox();
            txtFilter = new TextBox();
            lblRegexOK = new Label();
            lblSavedFilterPresets = new Label();
            cmbFilterPresets = new ComboBox();
            btnSaveFilterPreset = new Button();
            btnDeleteFilterPreset = new Button();
            SuspendLayout();
            // 
            // cbFilter
            // 
            cbFilter.AutoSize = true;
            cbFilter.Checked = true;
            cbFilter.CheckState = CheckState.Checked;
            cbFilter.Location = new Point(22, 191);
            cbFilter.Margin = new Padding(4, 3, 4, 3);
            cbFilter.Name = "cbFilter";
            cbFilter.Size = new Size(83, 19);
            cbFilter.TabIndex = 2;
            cbFilter.Text = "Použít filtr:";
            cbFilter.UseVisualStyleBackColor = true;
            cbFilter.CheckedChanged += FilterCheckBox_CheckedChanged;
            // 
            // txtFilter
            // 
            txtFilter.Enabled = false;
            txtFilter.Location = new Point(104, 188);
            txtFilter.Margin = new Padding(4, 3, 4, 3);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(320, 23);
            txtFilter.TabIndex = 3;
            txtFilter.Text = "^nat\\-\\d+\\.starnet\\.cz$";
            txtFilter.TextChanged += FilterTextBox_TextChanged;
            // 
            // lblRegexOK
            // 
            lblRegexOK.AutoSize = true;
            lblRegexOK.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblRegexOK.Location = new Point(101, 250);
            lblRegexOK.Margin = new Padding(4, 0, 4, 0);
            lblRegexOK.Name = "lblRegexOK";
            lblRegexOK.Size = new Size(162, 15);
            lblRegexOK.TabIndex = 8;
            lblRegexOK.Text = "Kontrola regulárního výrazu";
            //
            // lblSavedFilterPresets
            //
            lblSavedFilterPresets.AutoSize = true;
            lblSavedFilterPresets.Location = new Point(22, 222);
            lblSavedFilterPresets.Margin = new Padding(4, 0, 4, 0);
            lblSavedFilterPresets.Name = "lblSavedFilterPresets";
            lblSavedFilterPresets.Size = new Size(58, 15);
            lblSavedFilterPresets.TabIndex = 9;
            lblSavedFilterPresets.Text = "Předvolby:";
            //
            // cmbFilterPresets
            //
            cmbFilterPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterPresets.FormattingEnabled = true;
            cmbFilterPresets.Location = new Point(104, 218);
            cmbFilterPresets.Margin = new Padding(4, 3, 4, 3);
            cmbFilterPresets.Name = "cmbFilterPresets";
            cmbFilterPresets.Size = new Size(153, 23);
            cmbFilterPresets.TabIndex = 10;
            cmbFilterPresets.SelectedIndexChanged += FilterPresetComboBox_SelectedIndexChanged;
            //
            // btnSaveFilterPreset
            //
            btnSaveFilterPreset.Location = new Point(263, 216);
            btnSaveFilterPreset.Margin = new Padding(4, 3, 4, 3);
            btnSaveFilterPreset.Name = "btnSaveFilterPreset";
            btnSaveFilterPreset.Size = new Size(75, 27);
            btnSaveFilterPreset.TabIndex = 11;
            btnSaveFilterPreset.Text = "Uložit";
            btnSaveFilterPreset.UseVisualStyleBackColor = true;
            btnSaveFilterPreset.Click += SaveFilterPresetButton_Click;
            //
            // btnDeleteFilterPreset
            //
            btnDeleteFilterPreset.Enabled = false;
            btnDeleteFilterPreset.Location = new Point(344, 216);
            btnDeleteFilterPreset.Margin = new Padding(4, 3, 4, 3);
            btnDeleteFilterPreset.Name = "btnDeleteFilterPreset";
            btnDeleteFilterPreset.Size = new Size(84, 27);
            btnDeleteFilterPreset.TabIndex = 12;
            btnDeleteFilterPreset.Text = "Odstranit";
            btnDeleteFilterPreset.UseVisualStyleBackColor = true;
            btnDeleteFilterPreset.Click += DeleteFilterPresetButton_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 272);
            Controls.Add(lblRegexOK);
            Controls.Add(txtFilter);
            Controls.Add(cbFilter);
            Controls.Add(lblSavedFilterPresets);
            Controls.Add(cmbFilterPresets);
            Controls.Add(btnSaveFilterPreset);
            Controls.Add(btnDeleteFilterPreset);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nastavení";
            TopMost = true;
            FormClosing += SettingsForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSavedFilterPresets;
        private System.Windows.Forms.ComboBox cmbFilterPresets;
        private System.Windows.Forms.Button btnSaveFilterPreset;
        private System.Windows.Forms.Button btnDeleteFilterPreset;

        public System.Windows.Forms.CheckBox cbFilter;
        public System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label lblRegexOK;
        
    }
}
