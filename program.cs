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

            var progress = new Progress<string>(msg => Console.WriteLine($"[tools] {msg}"));
            bool ready = ToolInstaller
                .EnsureToolsInstalledAsync(progress)
                .GetAwaiter()
                .GetResult();

            if (!ready)
            {
                MessageBox.Show(
                    "nmap and/or mitmproxy are missing and could not be installed.\n\n" +
                    $"Expected locations:\n  {ToolLocator.NmapDir}\n  {ToolLocator.MitmDir}",
                    "Tools Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new HomepageForm());
        }
    }
}
