using System;
using System.Windows.Forms;
using System.Net.Http;
using System.Threading.Tasks;

namespace WorldCupWinForms
{
    public partial class WorldCupStatsForm : Form
    {
        // Definišemo UI kontrole
        private ComboBox comboBox1;
        private Button buttonLoadStats;
        private DataGridView dataGridViewStats;

        public WorldCupStatsForm()
        {
            InitializeComponent();  // Povezuje formu sa dizajnom
        }

        private void InitializeComponent()
        {
            this.comboBox1 = new ComboBox();
            this.buttonLoadStats = new Button();
            this.dataGridViewStats = new DataGridView();

            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(20, 20);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(200, 23);
            this.comboBox1.TabIndex = 0;

            // 
            // buttonLoadStats
            // 
            this.buttonLoadStats.Location = new System.Drawing.Point(240, 20);
            this.buttonLoadStats.Name = "buttonLoadStats";
            this.buttonLoadStats.Size = new System.Drawing.Size(100, 23);
            this.buttonLoadStats.TabIndex = 1;
            this.buttonLoadStats.Text = "Load Stats";
            this.buttonLoadStats.UseVisualStyleBackColor = true;
            this.buttonLoadStats.Click += new System.EventHandler(this.LoadStatsButton_Click);

            // 
            // dataGridViewStats
            // 
            this.dataGridViewStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStats.Location = new System.Drawing.Point(20, 60);
            this.dataGridViewStats.Name = "dataGridViewStats";
            this.dataGridViewStats.Size = new System.Drawing.Size(600, 300);
            this.dataGridViewStats.TabIndex = 2;

            // 
            // WorldCupStatsForm
            // 
            this.ClientSize = new System.Drawing.Size(640, 380);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.buttonLoadStats);
            this.Controls.Add(this.dataGridViewStats);
            this.Name = "WorldCupStatsForm";
            this.Text = "WorldCup Stats";
            this.Load += new System.EventHandler(this.WorldCupStatsForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStats)).EndInit();
            this.ResumeLayout(false);
        }

        // Ova metoda se poziva kada se forma učita
        private void WorldCupStatsForm_Load(object sender, EventArgs e)
        {
            // Logika koja će se izvršavati kada se forma učita
        }

        // Metoda koja se poziva kada se klikne na dugme Load Stats
        private async void LoadStatsButton_Click(object sender, EventArgs e)
        {
            string selectedTeam = comboBox1.SelectedItem.ToString();
            string url = $"https://worldcup-vua.nullbit.hr/men/teams/results";  // Primer URL-a

            var teamsData = await FetchDataFromApi(url);
            if (teamsData != null)
            {
                // Prikaz podataka u DataGridView
                DisplayData(teamsData);
            }
        }

        // Asinkrona metoda za dohvaćanje podataka sa API-ja
        private async Task<string> FetchDataFromApi(string url)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();
                    return responseBody;
                }
                catch (HttpRequestException e)
                {
                    MessageBox.Show($"Request error: {e.Message}");
                    return null;
                }
            }
        }

        // Metoda za prikaz podataka u DataGridView
        private void DisplayData(string jsonData)
        {
            // Parsiraj JSON podatke i prikaži u DataGridView
            // Ovdje dodaj logiku za parsiranje i prikaz podataka
        }

        // Metoda za spremanje odabranog tima u datoteku
        private void SaveSettings(string team)
        {
            string settingsPath = "settings.txt";
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(settingsPath))
            {
                writer.WriteLine(team);
            }
        }
    }
}
