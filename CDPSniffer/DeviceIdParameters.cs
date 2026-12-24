namespace CDPSniffer
{
    public class DeviceIdParameters
    {
        public string DeviceId { get; private set; }

        public DeviceIdParameters(byte[] data)
        {
            DeviceId = System.Text.Encoding.ASCII.GetString(data);
        }
    }
}
