namespace CDPSniffer
{
    public class SoftwareVersionParameters
    {
        public string SoftwareVersion { get; private set; }

        public SoftwareVersionParameters(byte[] data)
        {
            SoftwareVersion = System.Text.Encoding.ASCII.GetString(data);
        }
    }
}
