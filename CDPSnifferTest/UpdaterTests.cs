using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CDPSniffer
{
    [TestClass]
    public class UpdaterTests
    {
        private const string VersionInfoUrl = "https://unit.test/version.ini";

        [TestMethod]
        public async Task DownloadVersionInfoAsync_NewerVersion_RaisesNewVersionAvailable()
        {
            const string downloadUrl = "https://unit.test/discovery.zip";
            using HttpClient client = CreateClient($"[Current]\nVersion=2.0.0.0\n[File]\nURL={downloadUrl}");
            Updater updater = new Updater(client, VersionInfoUrl, () => new Version(1, 0, 0, 0));
            string availableUrl = string.Empty;
            updater.NewVersionAvailable += url => availableUrl = url;

            await updater.DownloadVersionInfoAsync();

            Assert.AreEqual(downloadUrl, availableUrl);
        }

        [TestMethod]
        public async Task DownloadVersionInfoAsync_CurrentVersion_RaisesUpdateNotAvailable()
        {
            using HttpClient client = CreateClient("[Current]\nVersion=2.0.0.0\n");
            Updater updater = new Updater(client, VersionInfoUrl, () => new Version(2, 0, 0, 0));
            bool updateNotAvailable = false;
            updater.UpdateNotAvailable += () => updateNotAvailable = true;

            await updater.DownloadVersionInfoAsync();

            Assert.IsTrue(updateNotAvailable);
        }

        [TestMethod]
        public async Task DownloadVersionInfoAsync_InvalidVersion_RaisesDownloadError()
        {
            using HttpClient client = CreateClient("[Current]\nVersion=invalid\n");
            Updater updater = new Updater(client, VersionInfoUrl, () => new Version(1, 0, 0, 0));
            string downloadError = string.Empty;
            updater.DownloadError += message => downloadError = message;

            await updater.DownloadVersionInfoAsync();

            Assert.AreEqual("The version information file contains an invalid version number.", downloadError);
        }

        [TestMethod]
        public async Task DownloadVersionInfoAsync_RequestFails_RaisesDownloadError()
        {
            using HttpClient client = new HttpClient(new StubHttpMessageHandler(new HttpRequestException("network unavailable")));
            Updater updater = new Updater(client, VersionInfoUrl, () => new Version(1, 0, 0, 0));
            string downloadError = string.Empty;
            updater.DownloadError += message => downloadError = message;

            await updater.DownloadVersionInfoAsync();

            Assert.AreEqual("network unavailable", downloadError);
        }

        private static HttpClient CreateClient(string responseBody)
        {
            return new HttpClient(new StubHttpMessageHandler(
                () => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(responseBody)
                }));
        }

        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly Func<HttpResponseMessage> _responseFactory;
            private readonly Exception _exception;

            public StubHttpMessageHandler(Func<HttpResponseMessage> responseFactory)
            {
                _responseFactory = responseFactory;
            }

            public StubHttpMessageHandler(Exception exception)
            {
                _exception = exception;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                if (_exception is not null)
                {
                    return Task.FromException<HttpResponseMessage>(_exception);
                }

                return Task.FromResult(_responseFactory());
            }
        }
    }
}
