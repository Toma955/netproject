using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WorldCupWPF
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();

            // Wire up resolution slider event
            ResolutionSlider.ValueChanged += ResolutionSlider_ValueChanged;

            // Učitaj spremljene postavke prilikom pokretanja prozora
            LoadSettings();
        }

        private void SaveSettings_Click(object sender, RoutedEventArgs e)
        {
            bool isEnglish = LanguageToggleButton.IsChecked == true;
            bool isWomen = GenderToggleButton.IsChecked == true;

            // Get resolution from slider
            string resolution = GetResolutionFromSlider();

            // Save settings in a format compatible with MainWindow
            string filePath = "settings.txt";
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                // Convert gender to lowercase for API compatibility
                string gender = isWomen ? "women" : "men";
                string language = isEnglish ? "en" : "hr";
                
                writer.WriteLine(gender);
                writer.WriteLine(language);
                writer.WriteLine(resolution);
            }
            
            MessageBox.Show("Postavke su spremljene. Pokretanje glavne aplikacije...");
            
            // Open main window and close settings window
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void ResolutionSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (ResolutionDisplay != null)
            {
                string resolution = GetResolutionFromSlider();
                ResolutionDisplay.Text = resolution;
                
                // Don't apply resolution immediately - just show the preview
                // Resolution will be applied only when saving settings
            }
        }

        private string GetResolutionFromSlider()
        {
            switch ((int)ResolutionSlider.Value)
            {
                case 0: return "800x600";
                case 1: return "1024x768";
                case 2: return "1280x720";
                case 3: return "1366x768";
                case 4: return "1920x1080";
                case 5: return "FullScreen";
                default: return "800x600";
            }
        }

        private void ApplyResolution(string resolution)
        {
            if (resolution == "FullScreen")
            {
                this.WindowState = WindowState.Maximized;
            }
            else if (resolution.Contains("x"))
            {
                string[] dimensions = resolution.Split('x');
                if (dimensions.Length == 2)
                {
                    this.Width = Convert.ToDouble(dimensions[0]);
                    this.Height = Convert.ToDouble(dimensions[1]);
                    this.WindowState = WindowState.Normal;
                }
            }
        }

        private void SetSliderFromResolution(string resolution)
        {
            switch (resolution)
            {
                case "800x600":
                    ResolutionSlider.Value = 0;
                    break;
                case "1024x768":
                    ResolutionSlider.Value = 1;
                    break;
                case "1280x720":
                    ResolutionSlider.Value = 2;
                    break;
                case "1366x768":
                    ResolutionSlider.Value = 3;
                    break;
                case "1920x1080":
                    ResolutionSlider.Value = 4;
                    break;
                case "FullScreen":
                    ResolutionSlider.Value = 5;
                    break;
                default:
                    ResolutionSlider.Value = 0; // Default to 800x600 (small screen)
                    break;
            }
            
            // Update display
            if (ResolutionDisplay != null)
            {
                ResolutionDisplay.Text = resolution;
            }
        }

        private void LoadSettings()
        {
            string filePath = "settings.txt";
            if (File.Exists(filePath))
            {
                string[] settings = File.ReadAllLines(filePath);
                if (settings.Length >= 3)
                {
                    // First line: gender (men/women)
                    string gender = settings[0];
                    if (gender == "men")
                    {
                        GenderToggleButton.IsChecked = false; // Muški (unchecked)
                    }
                    else if (gender == "women")
                    {
                        GenderToggleButton.IsChecked = true; // Ženski (checked)
                    }
                    
                    // Second line: language (hr/en)
                    string language = settings[1];
                    if (language == "hr")
                    {
                        LanguageToggleButton.IsChecked = false; // Hrvatski (unchecked)
                    }
                    else if (language == "en")
                    {
                        LanguageToggleButton.IsChecked = true; // Engleski (checked)
                    }
                    
                    // Third line: resolution
                    string resolution = settings[2];
                    SetSliderFromResolution(resolution);
                    ApplyResolution(resolution);
                }
                else
                {
                    // Handle old format for backward compatibility
                    foreach (string setting in settings)
                    {
                        if (setting.StartsWith("Rezolucija:"))
                        {
                            string[] resolution = setting.Replace("Rezolucija: ", "").Split('x');
                            if (resolution.Length == 2)
                            {
                                this.Width = Convert.ToDouble(resolution[0]);
                                this.Height = Convert.ToDouble(resolution[1]);
                            }
                        }
                        else if (setting.StartsWith("Jezik:"))
                        {
                            string language = setting.Replace("Jezik: ", "");
                            if (language == "Hrvatski")
                            {
                                LanguageToggleButton.IsChecked = false;
                            }
                            else if (language == "Engleski")
                            {
                                LanguageToggleButton.IsChecked = true;
                            }
                        }
                        else if (setting.StartsWith("Spol:"))
                        {
                            string gender = setting.Replace("Spol: ", "");
                            if (gender == "Muški")
                            {
                                GenderToggleButton.IsChecked = false;
                            }
                            else if (gender == "Ženski")
                            {
                                GenderToggleButton.IsChecked = true;
                            }
                        }
                    }
                }
            }
            else
            {
                // Set default values for new installations
                LanguageToggleButton.IsChecked = false; // Hrvatski
                GenderToggleButton.IsChecked = false; // Muški
                ResolutionSlider.Value = 0; // 800x600 (small screen)
                ResolutionDisplay.Text = "800x600";
                ApplyResolution("800x600");
            }
        }
    }
}
