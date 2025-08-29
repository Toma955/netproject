using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WorldCupApp.Views
{
    public partial class StartupWindow : Window
    {
        private const string SettingsFile = "settings.txt";

        public StartupWindow()
        {
            InitializeComponent();
            UcitajPostavke();
        }

        private void UcitajPostavke()
        {
            if (File.Exists(SettingsFile))
            {
                string[] settings = File.ReadAllLines(SettingsFile);
                if (settings.Length >= 3)
                {
                    cmbPrvenstvo.SelectedIndex = settings[0] == "men" ? 0 : 1;
                    cmbJezik.SelectedIndex = settings[1] == "hr" ? 0 : 1;
                    cmbRezolucija.SelectedIndex = settings[2] switch
                    {
                        "1024x768" => 0,
                        "1280x720" => 1,
                        "1920x1080" => 2,
                        "fullscreen" => 3,
                        _ => 0
                    };
                }
            }
        }

        private void BtnSpremi_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string? prvenstvo = (cmbPrvenstvo.SelectedItem as ComboBoxItem)?.Tag?.ToString();
                string? jezik = (cmbJezik.SelectedItem as ComboBoxItem)?.Tag?.ToString();
                string? rezolucija = (cmbRezolucija.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                if (!string.IsNullOrEmpty(prvenstvo) && !string.IsNullOrEmpty(jezik) && !string.IsNullOrEmpty(rezolucija))
                {
                    File.WriteAllLines(SettingsFile, new[] { prvenstvo, jezik, rezolucija });
                    MessageBox.Show("Postavke spremljene!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);

                    try
                    {
                        // Otvori MainWindow s odabranim postavkama
                        MessageBox.Show($"Pokušavam otvoriti MainWindow sa postavkama: {prvenstvo}, {jezik}, {rezolucija}", "Debug", MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        MainWindow mainWindow = new MainWindow(prvenstvo, jezik, rezolucija);
                        mainWindow.Show();
                        this.Close();
                    }
                    catch (Exception mainWindowEx)
                    {
                        MessageBox.Show($"GREŠKA pri otvaranju MainWindow: {mainWindowEx.Message}\n\nStackTrace:\n{mainWindowEx.StackTrace}", "KRITIČNA GREŠKA", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Molimo odaberite sve postavke.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
