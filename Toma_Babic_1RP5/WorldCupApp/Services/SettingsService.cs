using System;
using System.IO;

namespace WorldCupApp.Services
{
    public class SettingsService
    {
        private const string SettingsFile = "settings.txt";

        public (string Prvenstvo, string Jezik, string Rezolucija) UcitajPostavke()
        {
            if (File.Exists(SettingsFile))
            {
                string[] settings = File.ReadAllLines(SettingsFile);
                if (settings.Length >= 3)
                {
                    return (settings[0], settings[1], settings[2]);
                }
            }
            return ("men", "hr", "1280x720"); 
        }

        public void SpremiPostavke(string prvenstvo, string jezik, string rezolucija)
        {
            File.WriteAllLines(SettingsFile, new[] { prvenstvo, jezik, rezolucija });
        }
    }
}
