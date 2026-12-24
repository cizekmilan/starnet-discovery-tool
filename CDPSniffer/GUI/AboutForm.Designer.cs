
namespace CDPSniffer.GUI
{
    partial class AboutForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            lblUrlNpcap = new LinkLabel();
            lblUrlWinPcap = new LinkLabel();
            lblPipeSeparator = new Label();
            pictureBox1 = new PictureBox();
            lblNpcapVer = new Label();
            lblCurrentVersion = new Label();
            lblAuthor = new Label();
            btnCheckUpdate = new Button();
            lblSDT = new Label();
            lblEmail = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblUrlNpcap
            // 
            lblUrlNpcap.AutoSize = true;
            lblUrlNpcap.Font = new Font("Segoe UI", 8F);
            lblUrlNpcap.Location = new Point(95, 173);
            lblUrlNpcap.Margin = new Padding(4, 0, 4, 0);
            lblUrlNpcap.Name = "lblUrlNpcap";
            lblUrlNpcap.Size = new Size(98, 13);
            lblUrlNpcap.TabIndex = 2;
            lblUrlNpcap.TabStop = true;
            lblUrlNpcap.Text = "https://npcap.org";
            lblUrlNpcap.Click += UrlLinkLabel_LinkClicked;
            // 
            // lblUrlWinPcap
            // 
            lblUrlWinPcap.AutoSize = true;
            lblUrlWinPcap.Font = new Font("Segoe UI", 8F);
            lblUrlWinPcap.Location = new Point(197, 173);
            lblUrlWinPcap.Margin = new Padding(0);
            lblUrlWinPcap.Name = "lblUrlWinPcap";
            lblUrlWinPcap.Size = new Size(140, 13);
            lblUrlWinPcap.TabIndex = 3;
            lblUrlWinPcap.TabStop = true;
            lblUrlWinPcap.Text = "https://www.winpcap.org";
            lblUrlWinPcap.Click += UrlLinkLabel_LinkClicked;
            // 
            // lblPipeSeparator
            // 
            lblPipeSeparator.AutoSize = true;
            lblPipeSeparator.Font = new Font("Segoe UI", 8.25F);
            lblPipeSeparator.Location = new Point(190, 173);
            lblPipeSeparator.Margin = new Padding(4, 0, 4, 0);
            lblPipeSeparator.Name = "lblPipeSeparator";
            lblPipeSeparator.Size = new Size(10, 13);
            lblPipeSeparator.TabIndex = 7;
            lblPipeSeparator.Text = "|";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(2, 2);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(82, 190);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // lblNpcapVer
            // 
            lblNpcapVer.Font = new Font("Segoe UI", 8.25F);
            lblNpcapVer.Location = new Point(95, 138);
            lblNpcapVer.Margin = new Padding(4, 0, 4, 0);
            lblNpcapVer.Name = "lblNpcapVer";
            lblNpcapVer.Size = new Size(239, 35);
            lblNpcapVer.TabIndex = 4;
            lblNpcapVer.Text = "{NpcapVer}";
            // 
            // lblCurrentVersion
            // 
            lblCurrentVersion.Font = new Font("Segoe UI", 11.25F);
            lblCurrentVersion.Location = new Point(104, 27);
            lblCurrentVersion.Margin = new Padding(4, 0, 4, 0);
            lblCurrentVersion.Name = "lblCurrentVersion";
            lblCurrentVersion.Size = new Size(230, 20);
            lblCurrentVersion.TabIndex = 8;
            lblCurrentVersion.Text = "{CurrentVersion}";
            lblCurrentVersion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAuthor
            // 
            lblAuthor.Font = new Font("Segoe UI", 11.25F);
            lblAuthor.Location = new Point(104, 85);
            lblAuthor.Margin = new Padding(4, 0, 4, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(230, 20);
            lblAuthor.TabIndex = 9;
            lblAuthor.Text = "Milan Čížek";
            lblAuthor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCheckUpdate
            // 
            btnCheckUpdate.Location = new Point(116, 55);
            btnCheckUpdate.Margin = new Padding(4, 3, 4, 3);
            btnCheckUpdate.Name = "btnCheckUpdate";
            btnCheckUpdate.Size = new Size(200, 24);
            btnCheckUpdate.TabIndex = 0;
            btnCheckUpdate.Text = "Kontrola dostupnosti novější verze";
            btnCheckUpdate.UseVisualStyleBackColor = true;
            btnCheckUpdate.Click += CheckUpdateButton_Click;
            // 
            // lblSDT
            // 
            lblSDT.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblSDT.Location = new Point(104, 2);
            lblSDT.Margin = new Padding(4, 0, 4, 0);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(230, 25);
            lblSDT.TabIndex = 13;
            lblSDT.Text = "STARNET Discovery Tool";
            lblSDT.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 9.75F);
            lblEmail.Location = new Point(104, 105);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(230, 20);
            lblEmail.TabIndex = 1;
            lblEmail.TabStop = true;
            lblEmail.Text = "cizek.milan@seznam.cz";
            lblEmail.TextAlign = ContentAlignment.MiddleCenter;
            lblEmail.LinkClicked += EmailLinkLabel_LinkClicked;
            // 
            // AboutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 193);
            Controls.Add(lblEmail);
            Controls.Add(lblSDT);
            Controls.Add(pictureBox1);
            Controls.Add(btnCheckUpdate);
            Controls.Add(lblAuthor);
            Controls.Add(lblCurrentVersion);
            Controls.Add(lblPipeSeparator);
            Controls.Add(lblUrlWinPcap);
            Controls.Add(lblUrlNpcap);
            Controls.Add(lblNpcapVer);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "O aplikaci SDT";
            TopMost = true;
            FormClosed += AboutForm_FormClosed;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel lblUrlNpcap;
        private System.Windows.Forms.LinkLabel lblUrlWinPcap;
        private System.Windows.Forms.Label lblPipeSeparator;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNpcapVer;
        private System.Windows.Forms.Label lblCurrentVersion;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Button btnCheckUpdate;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.LinkLabel lblEmail;
    }
}
