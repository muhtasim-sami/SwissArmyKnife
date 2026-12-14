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

            // 1. If bundled tools are present, no install needed.
            var (ok, _) = ToolLocator.ValidateTools();

            if (!ok)
            {
                // 2. Not bundled — try winget.
                var progress = new Progress<string>(msg => Console.WriteLine($"[tools] {msg}"));
                bool installed = ToolInstaller
                    .EnsureToolsInstalledAsync(progress)
                    .GetAwaiter()
                    .GetResult();

                if (!installed)
                {
                    MessageBox.Show(
                        "Required tools (nmap, mitmproxy) are missing and could not be auto-installed.\n\n" +
                        "Install them manually:\n" +
                        "  winget install Insecure.Nmap\n" +
                        "  winget install mitmproxy.mitmproxy\n\n" +
                        "Or drop the portable folders into:\n" +
                        $"  {ToolLocator.NmapDir}\n" +
                        $"  {ToolLocator.MitmDir}",
                        "Tools Missing",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                // 3. Re-validate after winget ran.
                (ok, var msg) = ToolLocator.ValidateTools();
                if (!ok)
                {
                    MessageBox.Show($"Tools still not found after install:\n\n{msg}",
                        "Tools Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (!ToolLocator.IsNpcapInstalled())
            {
                // Non-fatal: fall back to -sT for SYN-based scans
                MessageBox.Show(
                    "Npcap is not installed. SYN scans (-sS) and OS detection (-O) will be disabled.\n" +
                    "Install Npcap from https://npcap.com/ for full functionality.",
                    "Limited Scanning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            // Start the scheduled-scan background runner.
            var scheduledRunner = new ScheduledScanRunner();
            scheduledRunner.Status += msg => Console.WriteLine($"[runner] {msg}");
            scheduledRunner.Start();

            // Stop it cleanly when the app exits.
            Application.ApplicationExit += async (_, _) => await scheduledRunner.StopAsync();

            Application.Run(new HomepageForm());
        }
    }
}
