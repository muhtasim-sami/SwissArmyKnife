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

            var (ok, message) = ToolLocator.ValidateTools();
            if (!ok)
            {
                MessageBox.Show(
                    $"Required tools are missing or incomplete:\n\n{message}\n\n" +
                    $"Expected tool folder:\n  {ToolLocator.NmapDir}\n  {ToolLocator.MitmDir}\n\n" +
                    "Rebuild the project so the 'tools' folder is copied to the output directory.",
                    "Tools Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!ToolLocator.IsNpcapInstalled())
            {
                // Non-fatal warning; scans will fall back to -sT
                MessageBox.Show(
                    "Npcap is not installed. SYN scans (-sS) and OS detection (-O) will be disabled.\n\n" +
                    "Install Npcap from https://npcap.com/ for full functionality.",
                    "Limited Scanning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            Application.Run(new LoginForm());
        }
    }
}
