// #define TEST

namespace CDPSniffer
{
    using System;
    using System.Net.Http;
    using System.Reflection;
    using CDPSniffer.Properties;

    public class Updater
    {
        private static readonly HttpClient SharedHttpClient = new HttpClient();

        private readonly HttpClient _httpClient;
        private readonly string _versionInfoUrl;
        private readonly Func<Version> _currentVersionProvider;

        public event Action<string>? NewVersionAvailable;
        public event Action<string>? DownloadError;
        public event Action? UpdateNotAvailable;

        public Updater()
            : this(SharedHttpClient, Settings.Default.VersionINIFile)
        {
        }

        public Updater(HttpClient httpClient, string versionInfoUrl, Func<Version>? currentVersionProvider = null)
        {
            ArgumentNullException.ThrowIfNull(httpClient);
            ArgumentException.ThrowIfNullOrWhiteSpace(versionInfoUrl);

            _httpClient = httpClient;
            _versionInfoUrl = versionInfoUrl;
            _currentVersionProvider = currentVersionProvider ?? GetCurrentVersion;
        }

        public Version GetCurrentVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0, 0, 0);
        }

        public async Task DownloadVersionInfoAsync()
        {
            try
            {
                string contents = await _httpClient.GetStringAsync(_versionInfoUrl);
                string versionText = ReadIniValue(contents, "Current", "Version", "0.0.0.0");
                string fileUrl = ReadIniValue(contents, "File", "URL", string.Empty);

                if (!Version.TryParse(versionText, out Version? availableVersion))
                {
                    throw new FormatException("The version information file contains an invalid version number.");
                }

#if TEST
                Version currentVersion = new Version(0, 0, 0, 1);
#else
                Version currentVersion = _currentVersionProvider();
#endif
                if (availableVersion.CompareTo(currentVersion) > 0)
                {
                    NewVersionAvailable?.Invoke(fileUrl);
                }
                else
                {
                    UpdateNotAvailable?.Invoke();
                }
            }
            catch (Exception exception)
            {
                DownloadError?.Invoke(exception.Message);
            }
        }

        private static string ReadIniValue(string contents, string sectionName, string keyName, string defaultValue)
        {
            string? currentSection = null;

            foreach (string rawLine in contents.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith(';') || line.StartsWith('#'))
                {
                    continue;
                }

                if (line.StartsWith('[') && line.EndsWith(']'))
                {
                    currentSection = line[1..^1].Trim();
                    continue;
                }

                if (!string.Equals(currentSection, sectionName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int separatorIndex = line.IndexOf('=');
                if (separatorIndex >= 0 && string.Equals(line[..separatorIndex].Trim(), keyName, StringComparison.OrdinalIgnoreCase))
                {
                    return line[(separatorIndex + 1)..].Trim();
                }
            }

            return defaultValue;
        }
    }
}
