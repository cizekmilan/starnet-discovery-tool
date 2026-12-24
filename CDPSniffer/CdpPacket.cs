namespace CDPSniffer
{
    using System;
    using System.Buffers.Binary;
    using System.IO;
    using SharpPcap;

    /// <summary>
    /// Parses captured Ethernet frames and exposes the values found in CDP TLVs.
    /// </summary>
    public class CdpPacket
    {
        private const int EthernetHeaderLength = 14;
        private const int VlanTagLength = 4;
        private const int SnapHeaderLength = 8;
        private const int CdpHeaderLength = 4;
        private const int TlvHeaderLength = 4;

        private static readonly byte[] CdpDestinationAddress = { 0x01, 0x00, 0x0c, 0xcc, 0xcc, 0xcc };
        private static readonly byte[] CdpSnapHeader = { 0xaa, 0xaa, 0x03, 0x00, 0x00, 0x0c, 0x20, 0x00 };

        private const ushort DeviceIdTlvType = 0x0001;
        private const ushort AddressTlvType = 0x0002;
        private const ushort PortIdTlvType = 0x0003;
        private const ushort CapabilitiesTlvType = 0x0004;
        private const ushort SoftwareVersionTlvType = 0x0005;
        private const ushort PlatformTlvType = 0x0006;
        private const ushort IpPrefixTlvType = 0x0007;
        private const ushort VtpManagementDomainTlvType = 0x0009;
        private const ushort NativeVlanTlvType = 0x000a;
        private const ushort DuplexTlvType = 0x000b;

        public RawCapture Capture { get; }

        public DeviceIdParameters? DeviceId { get; private set; }
        public DateTime Timestamp { get; private set; }
        public IpAddressParameters? Addresses { get; private set; }
        public PortIdParameters? PortId { get; private set; }
        public TlvValue? Capabilities { get; private set; }
        public SoftwareVersionParameters? SoftwareVersion { get; private set; }
        public PlatformParameters? Platform { get; private set; }
        public bool IsCdpPacket { get; private set; }
        public bool IsFilteredOut { get; set; }
        public string? CaptureInterfaceDescription { get; set; }

        public TlvValue? IpPrefix { get; private set; }
        public TlvValue? VtpManagementDomain { get; private set; }
        public TlvValue? NativeVlan { get; private set; }
        public TlvValue? Duplex { get; private set; }
        public TlvValue? UnknownTlv { get; private set; }

        public CdpPacket(RawCapture capture)
        {
            ArgumentNullException.ThrowIfNull(capture);
            Capture = capture;
        }

        public string ToHexString(bool addSpaces = true)
        {
            return BitConverter.ToString(Capture.Data).Replace("-", addSpaces ? " " : string.Empty);
        }

        public void Parse()
        {
            ReadOnlySpan<byte> packetData = Capture.Data;

            IsCdpPacket = false;
            if (packetData.Length < CdpDestinationAddress.Length)
            {
                throw new InvalidDataException("The captured frame is too short to contain a destination address.");
            }

            // CDP uses the reserved multicast destination address 01:00:0c:cc:cc:cc.
            if (!packetData[..CdpDestinationAddress.Length].SequenceEqual(CdpDestinationAddress))
            {
                return;
            }

            if (packetData.Length < EthernetHeaderLength)
            {
                throw new InvalidDataException("The captured CDP frame is missing its Ethernet header.");
            }

            int ethernetHeaderLength = EthernetHeaderLength;
            ushort payloadLength = BinaryPrimitives.ReadUInt16BigEndian(packetData.Slice(12, 2));
            while (payloadLength is 0x8100 or 0x88a8 or 0x9100)
            {
                if (packetData.Length < ethernetHeaderLength + VlanTagLength)
                {
                    throw new InvalidDataException("The captured CDP frame contains an incomplete VLAN header.");
                }

                ethernetHeaderLength += VlanTagLength;
                payloadLength = BinaryPrimitives.ReadUInt16BigEndian(packetData.Slice(ethernetHeaderLength - 2, 2));
            }

            // An 802.3 length is at most 1500. Larger values are EtherTypes, not CDP payload lengths.
            if (payloadLength > 1500)
            {
                return;
            }

            int frameEndOffset = ethernetHeaderLength + payloadLength;
            int cdpHeaderOffset = ethernetHeaderLength + SnapHeaderLength;
            int tlvOffset = cdpHeaderOffset + CdpHeaderLength;
            if (payloadLength < SnapHeaderLength + CdpHeaderLength || frameEndOffset > packetData.Length)
            {
                throw new InvalidDataException("The captured CDP frame is shorter than its declared length.");
            }

            if (!packetData.Slice(ethernetHeaderLength, SnapHeaderLength).SequenceEqual(CdpSnapHeader))
            {
                return;
            }

            while (tlvOffset < frameEndOffset)
            {
                int remainingLength = frameEndOffset - tlvOffset;
                if (remainingLength < TlvHeaderLength)
                {
                    throw new InvalidDataException("The captured CDP frame contains an incomplete TLV header.");
                }

                ushort tlvType = BinaryPrimitives.ReadUInt16BigEndian(packetData.Slice(tlvOffset, 2));
                ushort tlvLength = BinaryPrimitives.ReadUInt16BigEndian(packetData.Slice(tlvOffset + 2, 2));
                if (tlvLength < TlvHeaderLength)
                {
                    throw new InvalidDataException("A CDP TLV length cannot be shorter than its header.");
                }

                if (tlvLength > remainingLength)
                {
                    throw new InvalidDataException("A CDP TLV extends beyond the captured frame.");
                }

                int valueLength = tlvLength - TlvHeaderLength;
                byte[] data = packetData.Slice(tlvOffset + TlvHeaderLength, valueLength).ToArray();
                tlvOffset += tlvLength;

                switch (tlvType)
                {
                    case DeviceIdTlvType:
                        DeviceId = new DeviceIdParameters(data);
                        break;

                    case AddressTlvType:
                        Addresses = new IpAddressParameters(data);
                        break;

                    case PortIdTlvType:
                        PortId = new PortIdParameters(data);
                        break;

                    case CapabilitiesTlvType:
                        Capabilities = new TlvValue(data);
                        break;

                    case SoftwareVersionTlvType:
                        SoftwareVersion = new SoftwareVersionParameters(data);
                        break;

                    case PlatformTlvType:
                        Platform = new PlatformParameters(data);
                        break;

                    case IpPrefixTlvType:
                        IpPrefix = new TlvValue(data);
                        break;

                    case VtpManagementDomainTlvType:
                        VtpManagementDomain = new TlvValue(data);
                        break;

                    case NativeVlanTlvType:
                        NativeVlan = new TlvValue(data);
                        break;

                    case DuplexTlvType:
                        Duplex = new TlvValue(data);
                        break;

                    default:
                        UnknownTlv = new TlvValue(data);
                        break;
                }
            }

            IsCdpPacket = true;
            Timestamp = DateTime.Now;
        }
    }
}
