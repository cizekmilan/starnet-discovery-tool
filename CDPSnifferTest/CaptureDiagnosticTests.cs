#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using SharpPcap;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CDPSniffer
{
    [TestClass]
    public class CaptureDiagnosticTests
    {
        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public void ListCaptureDeviceNames()
        {
            foreach (ICaptureDevice device in CaptureDeviceList.Instance)
            {
                TestContext.WriteLine($"{device.Name}: {device.Description}");
            }
        }

        [TestMethod]
        public async Task CaptureCdpTrafficForOneAdvertisementInterval()
        {
            IReadOnlyList<ICaptureDevice> devices = CaptureDeviceList.Instance;
            long[] packetCounts = new long[devices.Count];
            long[] parsedPacketCounts = new long[devices.Count];
            string?[] errors = new string?[devices.Count];
            string?[] parseErrors = new string?[devices.Count];
            string?[] firstFrameHex = new string?[devices.Count];
            PacketArrivalEventHandler?[] handlers = new PacketArrivalEventHandler?[devices.Count];
            List<int> startedDevices = new List<int>();

            for (int i = 0; i < devices.Count; i++)
            {
                int deviceIndex = i;
                ICaptureDevice device = devices[i];
                handlers[i] = (sender, capture) =>
                {
                    byte[] data = capture.GetPacket().Data;
                    if (data.Length >= 6 &&
                        data[0] == 0x01 && data[1] == 0x00 && data[2] == 0x0c &&
                        data[3] == 0xcc && data[4] == 0xcc && data[5] == 0xcc)
                    {
                        Interlocked.Increment(ref packetCounts[deviceIndex]);
                        Interlocked.CompareExchange(ref firstFrameHex[deviceIndex], Convert.ToHexString(data), null);

                        try
                        {
                            CdpPacket packet = new CdpPacket(capture.GetPacket());
                            packet.Parse();
                            if (packet.IsCdpPacket)
                            {
                                Interlocked.Increment(ref parsedPacketCounts[deviceIndex]);
                            }
                        }
                        catch (Exception exception)
                        {
                            Interlocked.CompareExchange(
                                ref parseErrors[deviceIndex],
                                $"{exception.GetType().Name}: {exception.Message}",
                                null);
                        }
                    }
                };

                try
                {
                    device.OnPacketArrival += handlers[i];
                    device.Open(DeviceModes.Promiscuous, 1000);
                    device.Filter = "ether multicast and ether dst 01:00:0c:cc:cc:cc";
                    device.StartCapture();
                    startedDevices.Add(i);
                }
                catch (Exception exception)
                {
                    errors[i] = $"{exception.GetType().Name}: {exception.Message}";
                    try
                    {
                        device.Close();
                    }
                    catch
                    {
                    }
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(65));

            foreach (int index in startedDevices)
            {
                ICaptureDevice device = devices[index];
                try
                {
                    device.StopCapture();
                }
                catch (Exception exception)
                {
                    errors[index] = $"StopCapture: {exception.Message}";
                }
                finally
                {
                    device.OnPacketArrival -= handlers[index];
                    device.Close();
                }
            }

            for (int i = 0; i < devices.Count; i++)
            {
                TestContext.WriteLine(
                    $"{devices[i].Name} ({devices[i].Description}): " +
                    $"{packetCounts[i]} destination frames, {parsedPacketCounts[i]} parsed as CDP; " +
                    $"capture error: {errors[i] ?? "none"}; parser error: {parseErrors[i] ?? "none"}; " +
                    $"first frame: {firstFrameHex[i] ?? "none"}");
            }
        }
    }
}
