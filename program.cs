using System;
using System.Windows.Forms;
using SwissArmyKnife;

namespace SwissArmyKnife
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());  // or HomepageForm, etc.
        }
    }
}
