using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace CDPSniffer
{
    [TestClass]
    public class IpAddressParametersTests
    {
        [TestMethod]
        public void Constructor_OneIpv4Address_ParsesAddress()
        {
            IpAddressParameters parameters = new IpAddressParameters(CreateAddressTlv("192.0.2.10"));

            CollectionAssert.AreEqual(new[] { "192.0.2.10" }, parameters.Addresses);
            Assert.AreEqual("192.0.2.10", parameters.FormattedAddresses);
        }

        [TestMethod]
        public void Constructor_MultipleIpv4Addresses_ParsesAllAddresses()
        {
            IpAddressParameters parameters = new IpAddressParameters(
                CreateAddressTlv("192.0.2.10", "198.51.100.20"));

            CollectionAssert.AreEqual(new[] { "192.0.2.10", "198.51.100.20" }, parameters.Addresses);
            Assert.AreEqual("192.0.2.10, 198.51.100.20", parameters.FormattedAddresses);
        }

        [TestMethod]
        public void Constructor_OneIpv6Address_FormatsAddress()
        {
            IpAddressParameters parameters = new IpAddressParameters(CreateAddressTlv("2001:db8::1"));

            CollectionAssert.AreEqual(new[] { "2001:db8::1" }, parameters.Addresses);
            Assert.AreEqual("2001:db8::1", parameters.FormattedAddresses);
        }

        [TestMethod]
        public void Constructor_MultiByteProtocolIdentifier_ParsesAddress()
        {
            byte[] data = { 0, 0, 0, 1, 2, 3, 0, 0, 12, 0, 4, 192, 0, 2, 1 };
            IpAddressParameters parameters = new IpAddressParameters(data);

            CollectionAssert.AreEqual(new[] { "192.0.2.1" }, parameters.Addresses);
        }

        [TestMethod]
        public void Constructor_ZeroAddresses_ReturnsEmptyList()
        {
            IpAddressParameters parameters = new IpAddressParameters(new byte[] { 0, 0, 0, 0 });

            Assert.AreEqual(0, parameters.Addresses.Count);
            Assert.AreEqual(string.Empty, parameters.FormattedAddresses);
        }

        [TestMethod]
        public void Constructor_MissingAddressCount_ThrowsInvalidDataException()
        {
            Assert.ThrowsExactly<InvalidDataException>(() => new IpAddressParameters(new byte[] { 0, 0, 0 }));
        }

        [TestMethod]
        public void Constructor_TruncatedAddress_ThrowsInvalidDataException()
        {
            byte[] data = { 0, 0, 0, 1, 1, 1, 1, 0, 4, 192, 0 };

            Assert.ThrowsExactly<InvalidDataException>(() => new IpAddressParameters(data));
        }

        private static byte[] CreateAddressTlv(params string[] addresses)
        {
            List<byte> data = new List<byte>
            {
                (byte)(addresses.Length >> 24),
                (byte)(addresses.Length >> 16),
                (byte)(addresses.Length >> 8),
                (byte)addresses.Length
            };

            foreach (string address in addresses)
            {
                byte[] octets = IPAddress.Parse(address).GetAddressBytes();
                if (octets.Length is not (4 or 16))
                {
                    throw new ArgumentException("Only IPv4 and IPv6 addresses are supported by this test helper.", nameof(addresses));
                }

                data.Add(1); // protocol type
                data.Add(1); // protocol length
                data.Add(1); // protocol identifier
                data.Add((byte)(octets.Length >> 8));
                data.Add((byte)octets.Length);
                data.AddRange(octets);
            }

            return data.ToArray();
        }
    }
}
