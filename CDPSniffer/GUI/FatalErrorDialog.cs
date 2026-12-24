namespace CDPSniffer
{
    using System;
    using System.Windows.Forms;

    public partial class FatalErrorDialog : Form
    {
        public FatalErrorDialog(Exception e, string Caption = "Neošetřená výjimka")
        {
            InitializeComponent();
            Text = Caption;
            lblErrorText.Text = e.Message;
            txtStackTrace.Text = e.ToString();
            btnOK.Focus();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
