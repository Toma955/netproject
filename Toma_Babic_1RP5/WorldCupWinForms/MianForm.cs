using System;
using System.Windows.Forms;

namespace WorldCupWinForms
{
    public partial class MainForm : Form
    {
        // Varijable za pamćenje odabira
        private string _selectedGender = "Muško";  // Default: Muško
        private string _selectedLanguage = "Hrvatski";  // Default: Hrvatski

        public MainForm()
        {
            InitializeComponent();

            // Popunjavanje comboBox1 sa opcijama za prvenstvo
            comboBox1.Items.Add("Muško");
            comboBox1.Items.Add("Žensko");

            // Popunjavanje comboBox2 sa opcijama za jezik
            comboBox2.Items.Add("Hrvatski");
            comboBox2.Items.Add("Engleski");

            // Postavi početne vrednosti (default)
            comboBox1.SelectedIndex = 0;  // Muško
            comboBox2.SelectedIndex = 0;  // Hrvatski

            // Dodaj event handler-e za promjene
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                _selectedGender = comboBox1.SelectedItem.ToString();
            }
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem != null)
            {
                _selectedLanguage = comboBox2.SelectedItem.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Dobijanje odabranih vrednosti iz ComboBox kontrola
            string selectedChampionship = comboBox1.SelectedItem?.ToString() ?? "Muško";
            string selectedLanguage = comboBox2.SelectedItem?.ToString() ?? "Hrvatski";

            // Ažuriraj varijable
            _selectedGender = selectedChampionship;
            _selectedLanguage = selectedLanguage;

            // Prikaži odabrane vrijednosti
            MessageBox.Show($"Odabrano prvenstvo: {_selectedGender}, Jezik: {_selectedLanguage}", "Odabir", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Otvori glavnu formu i proslijedi odabrane vrijednosti
            WorldCupFinalsForm finalsForm = new WorldCupFinalsForm(_selectedGender, _selectedLanguage);
            finalsForm.Show();
            this.Hide(); // Sakrij trenutnu formu
        }
    }
}
