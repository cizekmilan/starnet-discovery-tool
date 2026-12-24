namespace CDPSniffer
{
    using System.Buffers.Binary;

    public static class NetworkByteOrder
    {
        public static ushort FromNetworkOrder(ushort value)
        {
            return BinaryPrimitives.ReverseEndianness(value);
        }

        public static uint FromNetworkOrder(uint value)
        {
            return BinaryPrimitives.ReverseEndianness(value);
        }
    }
}
