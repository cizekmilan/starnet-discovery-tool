using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

namespace CDPSniffer
{
    [TestClass]
    public class NetworkUtilitiesTests
    {
        [TestMethod]
        public void FromNetworkOrder_UInt16_ReversesBytes()
        {
            Assert.AreEqual((ushort)0xCDAB, NetworkByteOrder.FromNetworkOrder(0xABCD));
        }

        [TestMethod]
        public void FromNetworkOrder_UInt32_ReversesBytes()
        {
            Assert.AreEqual(0x12EFCDABu, NetworkByteOrder.FromNetworkOrder(0xABCDEF12));
        }

        [TestMethod]
        public void ToBytes_ConvertsHexString()
        {
            byte[] result = HexConverter.ToBytes("ABCDEF12");
            byte[] expected = { 0xAB, 0xCD, 0xEF, 0x12 };

            CollectionAssert.AreEqual(expected, result);
        }

        [TestMethod]
        public void FromNetworkOrder_UInt16_ZeroAndMaxValueRemainUnchanged()
        {
            Assert.AreEqual((ushort)0, NetworkByteOrder.FromNetworkOrder(0));
            Assert.AreEqual(ushort.MaxValue, NetworkByteOrder.FromNetworkOrder(ushort.MaxValue));
        }

        [TestMethod]
        public void FromNetworkOrder_UInt32_ZeroAndMaxValueRemainUnchanged()
        {
            Assert.AreEqual(0u, NetworkByteOrder.FromNetworkOrder(0));
            Assert.AreEqual(uint.MaxValue, NetworkByteOrder.FromNetworkOrder(uint.MaxValue));
        }

        [TestMethod]
        public void ToBytes_EmptyString_ReturnsEmptyArray()
        {
            CollectionAssert.AreEqual(Array.Empty<byte>(), HexConverter.ToBytes(string.Empty));
        }

        [TestMethod]
        public void ToBytes_InvalidHex_ThrowsFormatException()
        {
            Assert.ThrowsExactly<FormatException>(() => HexConverter.ToBytes("ABC"));
        }

        [TestMethod]
        public void ToBytes_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => HexConverter.ToBytes(null!));
        }
    }
}
