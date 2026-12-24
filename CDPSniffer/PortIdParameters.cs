namespace CDPSniffer
{
    public class PortIdParameters
    {
        public string PortId { get; private set; }

        public PortIdParameters(byte[] data)
        {
            // The TLV value contains the port ID as ASCII characters.
            PortId = System.Text.Encoding.ASCII.GetString(data);
        }
    }
}
