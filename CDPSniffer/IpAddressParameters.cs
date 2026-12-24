namespace CDPSniffer
{
    using System;
    using System.Buffers.Binary;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;

    public class IpAddressParameters
    {
        public List<string> Addresses { get; } = new List<string>();

        public string FormattedAddresses
        {
            get
            {
                return string.Join(", ", Addresses);
            }
        }


        public IpAddressParameters(byte[] data)
        {
            ArgumentNullException.ThrowIfNull(data);

            // The address TLV starts with a four-byte count, followed by protocol and address data for each entry.
            if (data.Length < sizeof(uint))
            {
                throw new InvalidDataException("The CDP address TLV is missing its address count.");
            }

            uint addressCount = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(0, sizeof(uint)));
            int index = sizeof(uint);
            for (int i = 0; i < addressCount; i++)
            {
                const int protocolHeaderPrefixLength = 2;
                const int addressLengthFieldSize = sizeof(ushort);
                if (data.Length - index < protocolHeaderPrefixLength)
                {
                    throw new InvalidDataException("The CDP address TLV contains an incomplete address header.");
                }

                byte protocolLength = data[index + 1];
                int protocolHeaderLength = protocolHeaderPrefixLength + protocolLength;
                if (protocolLength == 0 || data.Length - index < protocolHeaderLength + addressLengthFieldSize)
                {
                    throw new InvalidDataException("The CDP address TLV contains an incomplete address header.");
                }

                index += protocolHeaderLength;
                ushort addressLength = BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(index, addressLengthFieldSize));
                index += addressLengthFieldSize;
                if (addressLength == 0 || addressLength > data.Length - index)
                {
                    throw new InvalidDataException("The CDP address TLV contains an invalid address length.");
                }

                ReadOnlySpan<byte> addressBytes = data.AsSpan(index, addressLength);
                string ipAddress = addressLength is 4 or 16
                    ? new IPAddress(addressBytes).ToString()
                    : Convert.ToHexString(addressBytes);
                index += addressLength;
                Addresses.Add(ipAddress);
            }

            if (index != data.Length)
            {
                throw new InvalidDataException("The CDP address TLV contains unexpected trailing data.");
            }
        }
    }
}
