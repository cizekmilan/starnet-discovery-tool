namespace CDPSniffer
{
    public static class HexConverter
    {
        public static byte[] ToBytes(string hex)
        {
            ArgumentNullException.ThrowIfNull(hex);
            return Convert.FromHexString(hex);
        }
    }
}
