
namespace CDPSniffer
{
    partial class FatalErrorDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FatalErrorDialog));
            lblErrorText = new Label();
            lblStackTrace = new Label();
            txtStackTrace = new TextBox();
            btnOK = new Button();
            SuspendLayout();
            // 
            // lblErrorText
            // 
            lblErrorText.BorderStyle = BorderStyle.Fixed3D;
            lblErrorText.Location = new Point(12, 9);
            lblErrorText.Margin = new Padding(5, 0, 5, 0);
            lblErrorText.Name = "lblErrorText";
            lblErrorText.Size = new Size(496, 70);
            lblErrorText.TabIndex = 0;
            // 
            // lblStackTrace
            // 
            lblStackTrace.AutoSize = true;
            lblStackTrace.Font = new Font("Segoe UI", 8.25F);
            lblStackTrace.Location = new Point(9, 90);
            lblStackTrace.Margin = new Padding(0);
            lblStackTrace.Name = "lblStackTrace";
            lblStackTrace.Size = new Size(93, 13);
            lblStackTrace.TabIndex = 2;
            lblStackTrace.Text = "Výpis zásobníku:";
            // 
            // txtStackTrace
            // 
            txtStackTrace.Location = new Point(12, 109);
            txtStackTrace.Margin = new Padding(5, 3, 5, 3);
            txtStackTrace.Multiline = true;
            txtStackTrace.Name = "txtStackTrace";
            txtStackTrace.ReadOnly = true;
            txtStackTrace.ScrollBars = ScrollBars.Both;
            txtStackTrace.Size = new Size(496, 293);
            txtStackTrace.TabIndex = 3;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(223, 417);
            btnOK.Margin = new Padding(5, 3, 5, 3);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += OkButton_Click;
            // 
            // FatalErrorDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 457);
            Controls.Add(btnOK);
            Controls.Add(txtStackTrace);
            Controls.Add(lblStackTrace);
            Controls.Add(lblErrorText);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 3, 5, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FatalErrorDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Neošetřená výjimka";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblErrorText;
        private System.Windows.Forms.Label lblStackTrace;
        private System.Windows.Forms.TextBox txtStackTrace;
        private System.Windows.Forms.Button btnOK;
    }
}
