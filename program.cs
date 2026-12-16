using System;
using System.Windows.Forms;
using SwissArmyKnife;
using SwissArmyKnife.Tools;

namespace SwissArmyKnife
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // If tools are missing, try to install them into bin/tools/.
            var (ok, message) = ToolLocator.ValidateTools();
            if (!ok)
            {
                var progress = new Progress<string>(msg => Console.WriteLine($"[tools] {msg}"));

                // Block on the install (WinForms hasn't started yet, so async isn't
                // valuable here — the user sees the console output or a splash).
                bool installed = ToolInstaller
                    .EnsureToolsInstalledAsync(progress)
                    .GetAwaiter()
                    .GetResult();

                if (!installed)
                {
                    MessageBox.Show(
                        "Required tools (nmap, mitmproxy) are missing and could not be installed.\n\n" +
                        $"{message}\n\n" +
                        "Manual fix options:\n" +
                        $"  1. Drop portable ZIPs into:\n     {Path.Combine(AppContext.BaseDirectory, "tools", "_cache")}\n" +
                        $"     as nmap.zip and mitmproxy.zip, then relaunch.\n" +
                        $"  2. Or extract nmap/mitmdump manually into:\n     {ToolLocator.NmapDir}\n     {ToolLocator.MitmDir}",
                        "Tools Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Re-validate after install.
                (ok, _) = ToolLocator.ValidateTools();
                if (!ok)
                {
                    MessageBox.Show("Tools installed but still not found at runtime.",
                        "Tools Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Optional Npcap warning as before...

            Application.Run(new HomepageForm());
        }
    }
}
