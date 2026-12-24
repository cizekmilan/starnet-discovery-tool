namespace CDPSniffer
{
    public class TlvValue
    {
        public string HexValue { get; private set; }

        public TlvValue(byte[] data)
        {
            HexValue = BitConverter.ToString(data).Replace("-", " ");
        }
    }
}
