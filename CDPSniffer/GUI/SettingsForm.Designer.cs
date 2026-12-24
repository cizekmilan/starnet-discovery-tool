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
            btnNAT = new Button();
            lblRegexOK = new Label();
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
            txtFilter.Size = new Size(264, 23);
            txtFilter.TabIndex = 3;
            txtFilter.Text = "^nat\\-\\d+\\.starnet\\.cz$";
            txtFilter.TextChanged += FilterTextBox_TextChanged;
            // 
            // btnNAT
            // 
            btnNAT.Location = new Point(374, 186);
            btnNAT.Margin = new Padding(4, 3, 4, 3);
            btnNAT.Name = "btnNAT";
            btnNAT.Size = new Size(50, 27);
            btnNAT.TabIndex = 6;
            btnNAT.Text = "NATy";
            btnNAT.UseVisualStyleBackColor = true;
            btnNAT.Click += NatFilterButton_Click;
            // 
            // lblRegexOK
            // 
            lblRegexOK.AutoSize = true;
            lblRegexOK.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblRegexOK.Location = new Point(101, 218);
            lblRegexOK.Margin = new Padding(4, 0, 4, 0);
            lblRegexOK.Name = "lblRegexOK";
            lblRegexOK.Size = new Size(162, 15);
            lblRegexOK.TabIndex = 8;
            lblRegexOK.Text = "Kontrola regulárního výrazu";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(442, 243);
            Controls.Add(lblRegexOK);
            Controls.Add(btnNAT);
            Controls.Add(txtFilter);
            Controls.Add(cbFilter);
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
        private System.Windows.Forms.Button btnNAT;

        public System.Windows.Forms.CheckBox cbFilter;
        public System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label lblRegexOK;
        
    }
}
