using Microsoft.VisualStudio.TestTools.UnitTesting;
using SharpPcap;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CDPSniffer
{
    [TestClass]
    public class CdpPacketTests
    {
        private const string CapturedSampleHex =
            "01000CCCCCCC00156DDAA3340066AAAA0300000C20000178D05C0001001441505F322E345F4E616E6F5F766F727300020011000000010101CC00040AC90B270004000800000001000500265853322E6172323331362E76332E332E322E343235372E3039303231342E31343531000600074E5332";

        [TestMethod]
        public void Parse_CapturedSamplePacket_IsRecognized()
        {
            CdpPacket packet = new CdpPacket(CreateCapture(HexConverter.ToBytes(CapturedSampleHex)));

            packet.Parse();

            Assert.IsTrue(packet.IsCdpPacket);
            Assert.AreEqual("AP_2.4_Nano_vors", packet.DeviceId!.DeviceId);
            Assert.AreEqual("10.201.11.39", packet.Addresses!.FormattedAddresses);
        }

        [TestMethod]
        public void Parse_ValidFrame_ReadsKnownAndUnknownTlvs()
        {
            byte[] frame = CreateCdpFrame(
                (0x0001, Encoding.ASCII.GetBytes("switch-01")),
                (0x0003, Encoding.ASCII.GetBytes("Gi0/1")),
                (0x1234, new byte[] { 0xCA, 0xFE }));
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            packet.Parse();

            Assert.IsTrue(packet.IsCdpPacket);
            Assert.AreEqual("switch-01", packet.DeviceId!.DeviceId);
            Assert.AreEqual("Gi0/1", packet.PortId!.PortId);
            Assert.AreEqual("CA FE", packet.UnknownTlv!.HexValue);
        }

        [TestMethod]
        public void Parse_EthernetPaddingAfterDeclaredPayload_IsIgnored()
        {
            byte[] frame = CreateCdpFrame((0x0001, Encoding.ASCII.GetBytes("switch-01")));
            Array.Resize(ref frame, frame.Length + 8);
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            packet.Parse();

            Assert.IsTrue(packet.IsCdpPacket);
            Assert.AreEqual("switch-01", packet.DeviceId!.DeviceId);
        }

        [TestMethod]
        public void Parse_VlanTaggedFrame_ReadsTlvs()
        {
            byte[] untaggedFrame = CreateCdpFrame((0x0001, Encoding.ASCII.GetBytes("switch-01")));
            List<byte> taggedFrame = new List<byte>(untaggedFrame[..12]);
            taggedFrame.AddRange(new byte[] { 0x81, 0x00, 0x00, 0x01 });
            taggedFrame.AddRange(untaggedFrame[12..]);
            CdpPacket packet = new CdpPacket(CreateCapture(taggedFrame.ToArray()));

            packet.Parse();

            Assert.IsTrue(packet.IsCdpPacket);
            Assert.AreEqual("switch-01", packet.DeviceId!.DeviceId);
        }

        [TestMethod]
        public void Parse_FrameWithDifferentDestination_IsNotCdp()
        {
            byte[] frame = CreateCdpFrame();
            frame[0] = 0x02;
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            packet.Parse();

            Assert.IsFalse(packet.IsCdpPacket);
            Assert.IsNull(packet.DeviceId);
        }

        [TestMethod]
        public void Parse_TruncatedCdpHeader_ThrowsInvalidDataException()
        {
            byte[] frame = CreateCdpFrame();
            Array.Resize(ref frame, 25);
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            Assert.ThrowsExactly<InvalidDataException>(() => packet.Parse());
            Assert.IsFalse(packet.IsCdpPacket);
        }

        [TestMethod]
        public void Parse_TlvLengthShorterThanHeader_ThrowsInvalidDataException()
        {
            byte[] frame = CreateCdpFrame((0x0001, Array.Empty<byte>()));
            frame[28] = 0x00;
            frame[29] = 0x03;
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            Assert.ThrowsExactly<InvalidDataException>(() => packet.Parse());
            Assert.IsFalse(packet.IsCdpPacket);
        }

        [TestMethod]
        public void Parse_IncompleteTlvHeader_ThrowsInvalidDataException()
        {
            byte[] frame = CreateCdpFrame();
            Array.Resize(ref frame, 29);
            frame[13] = 15;
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            Assert.ThrowsExactly<InvalidDataException>(() => packet.Parse());
            Assert.IsFalse(packet.IsCdpPacket);
        }

        [TestMethod]
        public void Parse_TlvExtendingPastFrame_ThrowsInvalidDataException()
        {
            byte[] frame = CreateCdpFrame((0x0001, new byte[] { 0x41 }));
            frame[28] = 0x00;
            frame[29] = 0x08;
            CdpPacket packet = new CdpPacket(CreateCapture(frame));

            Assert.ThrowsExactly<InvalidDataException>(() => packet.Parse());
            Assert.IsFalse(packet.IsCdpPacket);
        }

        private static RawCapture CreateCapture(byte[] data)
        {
            return new RawCapture(default, new PosixTimeval(), data);
        }

        private static byte[] CreateCdpFrame(params (ushort Type, byte[] Value)[] tlvs)
        {
            List<byte> frame = new List<byte>
            {
                0x01, 0x00, 0x0C, 0xCC, 0xCC, 0xCC
            };
            frame.AddRange(new byte[6]);
            frame.AddRange(new byte[] { 0x00, 0x00 });
            frame.AddRange(new byte[] { 0xAA, 0xAA, 0x03, 0x00, 0x00, 0x0C, 0x20, 0x00 });
            frame.AddRange(new byte[] { 0x02, 0xB4, 0x00, 0x00 });

            foreach ((ushort type, byte[] value) in tlvs)
            {
                ushort length = checked((ushort)(value.Length + 4));
                frame.Add((byte)(type >> 8));
                frame.Add((byte)type);
                frame.Add((byte)(length >> 8));
                frame.Add((byte)length);
                frame.AddRange(value);
            }

            ushort payloadLength = checked((ushort)(frame.Count - 14));
            frame[12] = (byte)(payloadLength >> 8);
            frame[13] = (byte)payloadLength;

            return frame.ToArray();
        }
    }
}
