namespace CDPSniffer
{
    public class PlatformParameters
    {
        public string Platform { get; private set; }

        public PlatformParameters(byte[] data)
        {
            Platform = System.Text.Encoding.ASCII.GetString(data);
        }
    }
}
