using System;
using System.Windows;

namespace WorldCupWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Always show settings window first
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
            MainWindow = null;
        }
    }
}
