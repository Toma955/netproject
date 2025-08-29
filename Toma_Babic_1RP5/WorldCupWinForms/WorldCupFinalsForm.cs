using System;
using System.Windows.Forms;
using WorldCupData;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using WorldCupData.Models;
using System.Drawing;

namespace WorldCupWinForms
{
    public partial class WorldCupFinalsForm : Form
    {
        private WorldCupDataManager _dataManager;
        private string _selectedGender;
        private string _selectedLanguage;

        public WorldCupFinalsForm(string gender, string language)
        {
            try
            {
                Console.WriteLine($"DEBUG: WorldCupFinalsForm konstruktor - gender: {gender}, language: {language}");
                
                InitializeComponent();
                Console.WriteLine("DEBUG: InitializeComponent završen");
                
                _dataManager = new WorldCupDataManager();
                Console.WriteLine("DEBUG: WorldCupDataManager kreiran");
                
                _selectedGender = gender;
                _selectedLanguage = language;
                Console.WriteLine($"DEBUG: Varijable postavljene - _selectedGender: {_selectedGender}, _selectedLanguage: {_selectedLanguage}");
                
                // Dodaj opcije direktno u ComboBoxGender
                ComboBoxGender.Items.Clear();
                if (_selectedLanguage == "Hrvatski")
                {
                    ComboBoxGender.Items.Add("Muško");
                    ComboBoxGender.Items.Add("Žensko");
                    Console.WriteLine("DEBUG: Dodane opcije na hrvatskom: Muško, Žensko");
                }
                else
                {
                    ComboBoxGender.Items.Add("Men");
                    ComboBoxGender.Items.Add("Women");
                    Console.WriteLine("DEBUG: Dodane opcije na engleskom: Men, Women");
                }
                
                // Postavi odabrani pol
                SetGenderSelection();
                Console.WriteLine("DEBUG: SetGenderSelection završen");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u konstruktoru: {ex.Message}");
                MessageBox.Show($"Greška u konstruktoru: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetGenderSelection()
        {
            Console.WriteLine($"DEBUG: SetGenderSelection - Jezik: {_selectedLanguage}, Pol: {_selectedGender}");
            
            // Postavi odabrani pol u ComboBox prema jeziku
            if (_selectedLanguage == "Hrvatski")
            {
                if (_selectedGender == "Muško")
                {
                    ComboBoxGender.SelectedIndex = 0; // Muško
                    Console.WriteLine("DEBUG: Postavljen hrvatski Muško na index 0");
                }
                else if (_selectedGender == "Žensko")
                {
                    ComboBoxGender.SelectedIndex = 1; // Žensko
                    Console.WriteLine("DEBUG: Postavljen hrvatski Žensko na index 1");
                }
            }
            else
            {
                if (_selectedGender == "Muško")
                {
                    ComboBoxGender.SelectedIndex = 0; // Men
                    Console.WriteLine("DEBUG: Postavljen engleski Men na index 0");
                }
                else if (_selectedGender == "Žensko")
                {
                    ComboBoxGender.SelectedIndex = 1; // Women
                    Console.WriteLine("DEBUG: Postavljen engleski Women na index 1");
                }
            }
            
            // Postavi tekst koji se prikazuje u ComboBox
            if (ComboBoxGender.Items.Count > 0 && ComboBoxGender.SelectedIndex >= 0)
            {
                ComboBoxGender.Text = ComboBoxGender.Items[ComboBoxGender.SelectedIndex].ToString();
                Console.WriteLine($"DEBUG: ComboBoxGender.Text postavljen na: {ComboBoxGender.Text}");
            }
            else
            {
                Console.WriteLine($"DEBUG: ComboBoxGender nije mogao biti postavljen - Items: {ComboBoxGender.Items.Count}, SelectedIndex: {ComboBoxGender.SelectedIndex}");
            }
        }

        private async void WorldCupFinalsForm_Load(object sender, EventArgs e)
        {
            try
            {
                Console.WriteLine("DEBUG: WorldCupFinalsForm_Load - Učitavanje postavki i prikaz omiljene reprezentacije");
                // Učitavanje postavki i prikaz omiljene reprezentacije
                string favoriteTeam = LoadFavoriteTeam();
                if (!string.IsNullOrEmpty(favoriteTeam))
                {
                    MessageBox.Show($"Vaša omiljena reprezentacija je: {favoriteTeam}", "Omiljena reprezentacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Console.WriteLine("DEBUG: WorldCupFinalsForm_Load - Učitavanje postavki i prikaz omiljene reprezentacije završeno");

                // Automatski učitaj timove za odabrani pol
                await LoadData();
                Console.WriteLine("DEBUG: WorldCupFinalsForm_Load - Automatski učitaj timove za odabrani pol završen");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u WorldCupFinalsForm_Load: {ex.Message}");
                MessageBox.Show($"Greška pri učitavanju forme: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ComboBoxGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Ažuriraj spremljenu vrijednost pola prema jeziku
                if (ComboBoxGender.SelectedItem != null)
                {
                    string selectedGender = ComboBoxGender.SelectedItem.ToString();
                    
                    if (_selectedLanguage == "Hrvatski")
                    {
                        if (selectedGender == "Muško")
                        {
                            _selectedGender = "Muško";
                        }
                        else if (selectedGender == "Žensko")
                        {
                            _selectedGender = "Žensko";
                        }
                    }
                    else
                    {
                        if (selectedGender == "Men")
                        {
                            _selectedGender = "Muško";
                        }
                        else if (selectedGender == "Women")
                        {
                            _selectedGender = "Žensko";
                        }
                    }
                }

                // Osvježi sadržaj za novi odabir
                await RefreshContent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri promjeni pola: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void ComboBoxTeams_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedTeam = ComboBoxTeams.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(selectedTeam))
                {
                    SaveFavoriteTeam(selectedTeam);
                    
                    // Izvuci FIFA kod iz odabranog tima (format: "NAZIV (FIFA_Code)")
                    string fifaCode = ExtractFifaCode(selectedTeam);
                    if (!string.IsNullOrEmpty(fifaCode))
                    {
                        // Postavi FIFA kod u TextBox
                        TextBoxFifaCode.Text = fifaCode;
                        
                        // Učitaj igrače za odabrani tim i prikaži ih na panelima
                        await LoadPlayers();
                    }
                    else
                    {
                        MessageBox.Show("Nije moguće izvući FIFA kod iz odabranog tima.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri odabiru tima: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        // Pomoćna metoda za izvlačenje FIFA koda iz stringa "NAZIV (FIFA_Code)"
        private string ExtractFifaCode(string teamString)
        {
            try
            {
                // Pronađi otvorenu zagradu
                int openBracketIndex = teamString.IndexOf('(');
                if (openBracketIndex != -1)
                {
                    // Pronađi zatvorenu zagradu
                    int closeBracketIndex = teamString.IndexOf(')', openBracketIndex);
                    if (closeBracketIndex != -1)
                    {
                        // Izvuci FIFA kod između zagrada
                        string fifaCode = teamString.Substring(openBracketIndex + 1, closeBracketIndex - openBracketIndex - 1);
                        Console.WriteLine($"DEBUG: Izvučen FIFA kod: {fifaCode} iz stringa: {teamString}");
                        return fifaCode;
                    }
                }
                Console.WriteLine($"DEBUG: Nije moguće izvući FIFA kod iz: {teamString}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u ExtractFifaCode: {ex.Message}");
                return null;
            }
        }

        private async Task LoadData()
        {
            try
            {
                Console.WriteLine($"DEBUG: LoadData - Početak, _selectedGender: {_selectedGender}");
                
                // Koristi spremljenu vrijednost pola
                string gender = _selectedGender == "Muško" ? "men" : "women";
                Console.WriteLine($"DEBUG: LoadData - gender za API: {gender}");
                
                var teams = await _dataManager.GetTeamsAsync(gender);
                Console.WriteLine($"DEBUG: LoadData - API poziv završen, teams count: {teams?.Count ?? 0}");

                if (teams != null && teams.Count > 0)
                {
                    Console.WriteLine("DEBUG: LoadData - Timovi uspješno učitani, postavljam DataSource");
                    dataGridView1.DataSource = teams;

                    // Popuni ComboBox sa timovima u formatu "NAZIV (FIFA_Code)"
                    ComboBoxTeams.Items.Clear();
                    foreach (var team in teams)
                    {
                        ComboBoxTeams.Items.Add($"{team.Country} ({team.FIFA_Code})");
                    }
                    Console.WriteLine($"DEBUG: LoadData - ComboBoxTeams popunjen sa {ComboBoxTeams.Items.Count} timova");
                }
                else
                {
                    Console.WriteLine("DEBUG: LoadData - Nema podataka za prikaz");
                    MessageBox.Show("Nema podataka za prikaz.", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u LoadData: {ex.Message}");
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadMatches()
        {
            try
            {
                // Koristi spremljenu vrijednost pola
                string gender = _selectedGender == "Muško" ? "men" : "women";
                string fifaCode = TextBoxFifaCode.Text;

                if (string.IsNullOrWhiteSpace(fifaCode))
                {
                    MessageBox.Show("Molimo odaberite tim prvo.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var matches = await _dataManager.GetMatchesByCountryAsync(gender, fifaCode);

                if (matches != null && matches.Count > 0)
                {
                    dataGridView2.DataSource = matches;
                }
                else
                {
                    MessageBox.Show("Nema podataka o utakmicama za odabrani tim.", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju utakmica: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPlayers()
        {
            try
            {
                Console.WriteLine("DEBUG: LoadPlayers - Početak");
                
                // Koristi spremljenu vrijednost pola
                string gender = _selectedGender == "Muško" ? "men" : "women";
                string fifaCode = TextBoxFifaCode.Text;
                
                Console.WriteLine($"DEBUG: LoadPlayers - Gender: {gender}, FIFA Code: {fifaCode}");

                if (string.IsNullOrEmpty(fifaCode))
                {
                    MessageBox.Show("FIFA kod nije postavljen. Odaberite tim.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Prvo pokušaj dohvatiti tim direktno s igračima
                Console.WriteLine("DEBUG: LoadPlayers - Pokušavam dohvatiti tim s igračima");
                var team = await _dataManager.GetTeamWithPlayersAsync(gender, fifaCode);
                
                // Tim model ne sadrži igrače direktno, trebamo ih dohvatiti iz utakmica
                Console.WriteLine("DEBUG: LoadPlayers - Tim model ne sadrži igrače, prelazim na dohvaćanje iz utakmica");

                // Ako nema igrača u timu, pokušaj dohvatiti iz utakmica
                Console.WriteLine("DEBUG: LoadPlayers - Nema igrača u timu, pokušavam dohvatiti iz utakmica");
                var matches = await _dataManager.GetMatchesByCountryAsync(gender, fifaCode);
                Console.WriteLine($"DEBUG: LoadPlayers - Dohvaćeno {matches?.Count ?? 0} utakmica");

                if (matches != null && matches.Count > 0)
                {
                    var match = matches.FirstOrDefault();
                    if (match != null)
                    {
                        Console.WriteLine($"DEBUG: LoadPlayers - Prva utakmica: {match.Home_Team?.Country} vs {match.Away_Team?.Country}");
                        
                        var players = new List<Player>();
                        
                        // Dodaj igrače iz domaćeg tima ako odgovara odabranom timu
                        if (match.Home_Team?.FIFA_Code == fifaCode)
                        {
                            Console.WriteLine("DEBUG: LoadPlayers - Dodajem igrače iz domaćeg tima (utakmica)");
                            if (match.Home_Team_Statistics?.StartingEleven != null)
                            {
                                players.AddRange(match.Home_Team_Statistics.StartingEleven);
                                Console.WriteLine($"DEBUG: LoadPlayers - Dodano {match.Home_Team_Statistics.StartingEleven.Count} početnih igrača iz utakmice");
                            }
                            if (match.Home_Team_Statistics?.Substitutes != null)
                            {
                                players.AddRange(match.Home_Team_Statistics.Substitutes);
                                Console.WriteLine($"DEBUG: LoadPlayers - Dodano {match.Home_Team_Statistics.Substitutes.Count} zamjena iz utakmice");
                            }
                        }
                        // Dodaj igrače iz gostujućeg tima ako odgovara odabranom timu
                        else if (match.Away_Team?.FIFA_Code == fifaCode)
                        {
                            Console.WriteLine("DEBUG: LoadPlayers - Dodajem igrače iz gostujućeg tima (utakmica)");
                            if (match.Away_Team_Statistics?.StartingEleven != null)
                            {
                                players.AddRange(match.Away_Team_Statistics.StartingEleven);
                                Console.WriteLine($"DEBUG: LoadPlayers - Dodano {match.Away_Team_Statistics.StartingEleven.Count} početnih igrača iz utakmice");
                            }
                            if (match.Away_Team_Statistics?.Substitutes != null)
                            {
                                players.AddRange(match.Away_Team_Statistics.Substitutes);
                                Console.WriteLine($"DEBUG: LoadPlayers - Dodano {match.Away_Team_Statistics.Substitutes.Count} zamjena iz utakmice");
                            }
                        }

                        Console.WriteLine($"DEBUG: LoadPlayers - Ukupno igrača iz utakmica: {players.Count}");

                        if (players.Count > 0)
                        {
                            DisplayPlayers(players);
                            Console.WriteLine("DEBUG: LoadPlayers - Igrači prikazani iz utakmica");
                            return;
                        }
                    }
                }

                // Ako ništa nije uspjelo, prikaži specifičnu poruku
                if (team == null)
                {
                    MessageBox.Show($"Nije moguće dohvatiti tim s FIFA kodom: {fifaCode}. Provjerite je li kod ispravan.", "Greška dohvata tima", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (matches == null || matches.Count == 0)
                {
                    MessageBox.Show($"Nema utakmica za tim {team.Country} ({fifaCode}). Provjerite je li tim sudjelovao u prvenstvu.", "Nema utakmica", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Tim {team.Country} ({fifaCode}) nema dostupne podatke o igračima. Ovo može biti zbog:\n\n1. API nije vratio podatke o igračima\n2. Tim nema registrirane igrače\n3. Podaci nisu dostupni za odabrani turnir", "Nema podataka o igračima", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u LoadPlayers: {ex.Message}");
                MessageBox.Show($"Greška pri dohvaćanju podataka o igračima: {ex.Message}\n\nDetalji:\n- FIFA kod: {TextBoxFifaCode.Text}\n- Spol: {_selectedGender}\n- API endpoint: matches/country", "Greška dohvata igrača", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayPlayers(List<Player> players)
        {
            try
            {
                Console.WriteLine($"DEBUG: DisplayPlayers - Početak, broj igrača: {players.Count}");
                
                panelAllPlayers.Controls.Clear();
                panelFavoritePlayers.Controls.Clear();

                foreach (var player in players)
                {
                    // Kreiraj label za igrača s više informacija
                    Label playerLabel = new Label();
                    playerLabel.Text = $"{player.Name} - Broj: {player.Shirt_Number} - Pozicija: {player.Position}";
                    playerLabel.Size = new Size(300, 35);
                    playerLabel.Tag = player;
                    playerLabel.BorderStyle = BorderStyle.FixedSingle;
                    playerLabel.Padding = new Padding(5);
                    playerLabel.BackColor = Color.LightBlue;
                    playerLabel.Font = new Font("Arial", 9, FontStyle.Regular);
                    
                    // Dodaj tooltip s dodatnim informacijama
                    ToolTip tooltip = new ToolTip();
                    tooltip.SetToolTip(playerLabel, $"Igrač: {player.Name}\nBroj: {player.Shirt_Number}\nPozicija: {player.Position}");

                    panelAllPlayers.Controls.Add(playerLabel);
                }

                Console.WriteLine($"DEBUG: DisplayPlayers - Dodano {panelAllPlayers.Controls.Count} igrača u panelAllPlayers");

                // Dodavanje funkcionalnosti za povlačenje (drag and drop) i premještanje igrača između panela
                foreach (Label label in panelAllPlayers.Controls)
                {
                    label.MouseDown += (s, e) =>
                    {
                        if (e.Button == MouseButtons.Left)
                        {
                            label.DoDragDrop(label, DragDropEffects.Move);
                        }
                    };
                }

                // Postavi panelFavoritePlayers za drop
                panelFavoritePlayers.AllowDrop = true;
                panelFavoritePlayers.DragEnter += (s, e) =>
                {
                    if (e.Data.GetDataPresent(typeof(Label)))
                    {
                        e.Effect = DragDropEffects.Move;
                    }
                };
                panelFavoritePlayers.DragDrop += (s, e) =>
                {
                    if (e.Data.GetData(typeof(Label)) is Label label)
                    {
                        // Promijeni boju kada se premjesti u favorite
                        label.BackColor = Color.LightGreen;
                        label.Text = "⭐ " + label.Text;
                        panelFavoritePlayers.Controls.Add(label);
                        Console.WriteLine($"DEBUG: DisplayPlayers - Igrač premješten u favorite: {label.Text}");
                    }
                };
                
                Console.WriteLine("DEBUG: DisplayPlayers - Završeno");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DEBUG ERROR u DisplayPlayers: {ex.Message}");
                MessageBox.Show($"Greška pri prikazivanju igrača: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveFavoriteTeam(string favoriteTeam)
        {
            try
            {
                string settingsPath = "favorite_team.txt";
                using (StreamWriter writer = new StreamWriter(settingsPath))
                {
                    writer.WriteLine(favoriteTeam);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to save favorite team: {ex.Message}");
            }
        }

        private string LoadFavoriteTeam()
        {
            try
            {
                string settingsPath = "favorite_team.txt";
                if (File.Exists(settingsPath))
                {
                    return File.ReadAllText(settingsPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Failed to load favorite team: {ex.Message}");
            }
            return null;
        }

        private async void ButtonLoadMatches_Click(object sender, EventArgs e)
        {
            await LoadMatches();
        }

        // Metode za dohvaćanje spremljenih vrijednosti
        public string GetSelectedGender()
        {
            return _selectedGender;
        }

        public string GetSelectedLanguage()
        {
            return _selectedLanguage;
        }

        // Metoda za promjenu jezika (ako je potrebno)
        public void SetLanguage(string language)
        {
            _selectedLanguage = language;
            
            // Osvježi ComboBoxGender s novim jezikom
            ComboBoxGender.Items.Clear();
            EnsureComboBoxGenderInitialized();
        }

        // Metoda za osvježavanje sadržaja
        private async Task RefreshContent()
        {
            try
            {
                // Očisti postojeće podatke
                dataGridView1.DataSource = null;
                dataGridView2.DataSource = null;
                ComboBoxTeams.Items.Clear();
                panelAllPlayers.Controls.Clear();
                panelFavoritePlayers.Controls.Clear();

                // Učitaj nove podatke za odabrani pol
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri osvježavanju sadržaja: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Metoda za provjeru i postavljanje ComboBoxGender
        private void EnsureComboBoxGenderInitialized()
        {
            Console.WriteLine($"DEBUG: EnsureComboBoxGenderInitialized - Jezik: {_selectedLanguage}, Pol: {_selectedGender}");
            
            // Ažuriraj postojeće opcije prema jeziku
            if (ComboBoxGender.Items.Count > 0)
            {
                ComboBoxGender.Items.Clear();
            }
            
            // Dodaj opcije prema odabranom jeziku
            if (_selectedLanguage == "Hrvatski")
            {
                ComboBoxGender.Items.Add("Muško");
                ComboBoxGender.Items.Add("Žensko");
                Console.WriteLine("DEBUG: Dodane opcije na hrvatskom: Muško, Žensko");
            }
            else
            {
                ComboBoxGender.Items.Add("Men");
                ComboBoxGender.Items.Add("Women");
                Console.WriteLine("DEBUG: Dodane opcije na engleskom: Men, Women");
            }
            
            // Postavi odabrani pol
            SetGenderSelection();
            Console.WriteLine($"DEBUG: EnsureComboBoxGenderInitialized završen - Items count: {ComboBoxGender.Items.Count}");
        }
    }
}
