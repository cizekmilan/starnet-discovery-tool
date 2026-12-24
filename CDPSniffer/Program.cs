using CDPSniffer.GUI;

namespace CDPSniffer
{
    internal static class Program
    {
        private const string InstanceMutexName = "8fe9e5b3-6ab4-4e43-80e9-da2cb7f8c05a";
        private static Mutex? _instanceMutex;

        static bool IsSingleInstance()
        {
            _instanceMutex = new Mutex(true, InstanceMutexName, out bool created);
            return created;
        }

        [STAThread]
        static void Main()
        {
            try
            {
                if (IsSingleInstance())
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new PacketDisplayForm());
                }
                else
                {
                    MessageBox.Show("Instance aplikace je již spuštěna.", "Upozornění", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception e)
            {
                if (e is SharpPcap.PcapException)
                {
                    MessageBox.Show("Zřejmě nemáte nainstalovanou podpůrnou knihovnu Npcap/WinPcap. Pokuste se chybu odstranit opakovaným spuštěním instalačního programu (balíčku) nebo proveďte ruční instalaci Npcap/WinPcap.",
                        "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    try
                    {
                        using var fatalErrorDialog = new FatalErrorDialog(e);
                        fatalErrorDialog.ShowDialog();
                    }
                    catch (Exception dialogException)
                    {
                        MessageBox.Show(
                            $"{e}{Environment.NewLine}{Environment.NewLine}The error dialog could not be displayed:{Environment.NewLine}{dialogException}",
                            "Fatal application error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }

                    Application.Exit();
                }
            }

        }
    }
}
