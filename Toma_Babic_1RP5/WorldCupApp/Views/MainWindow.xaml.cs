using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Windows.Input;
using WorldCupData.Models;
using WorldCupData.Services;
using WorldCupApp.Services;
using System.Threading.Tasks; // Added for Task.Delay
using System.Windows.Media; // Added for VisualTreeHelper

namespace WorldCupApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly MatchService _matchService;
        private List<Team>? _teams;
        private List<Match>? _matches;
        private List<string>? _allTeamNames; // Svi nazivi reprezentacija za pretraživanje

        // Svojstva za postavke
        public string TournamentType { get; set; } = "men";
        public new string Language { get; set; } = "hr";
        public string Resolution { get; set; } = "1024x768";

        public MainWindow()
        {
            InitializeComponent();
            _matchService = new MatchService();
            
            // Dodaj event handler za slider nakon što se prozor učita
            this.Loaded += (s, e) => {
                sliderUtakmice.ValueChanged += sliderUtakmice_ValueChanged;
                Dispatcher.BeginInvoke(new Action(() => UcitajPodatke()));
            };
        }

        // Konstruktor koji prima postavke
        public MainWindow(string tournamentType, string language, string resolution)
        {
            InitializeComponent();
            _matchService = new MatchService();
            
            // Postavi postavke
            TournamentType = tournamentType;
            Language = language;
            Resolution = resolution;
            
            // Primeni rezoluciju
            if (resolution == "fullscreen")
            {
                this.WindowState = WindowState.Maximized;
            }
            else if (resolution.Contains("x"))
            {
                string[] dimensions = resolution.Split('x');
                if (dimensions.Length == 2 && int.TryParse(dimensions[0], out int width) && int.TryParse(dimensions[1], out int height))
                {
                    this.Width = width;
                    this.Height = height;
                }
            }
            
            // Odloži učitavanje podataka dok se prozor ne učita
            this.Loaded += (s, e) => {
                sliderUtakmice.ValueChanged += sliderUtakmice_ValueChanged;
                Dispatcher.BeginInvoke(new Action(() => UcitajPodatke()));
            };
        }

        private async void UcitajPodatke()
        {
            try
            {
                // Proveri da li su svi potrebni elementi inicijalizovani
                if (txtRezultat == null || cmbReprezentacije2 == null)
                {
                    // Pokušaj ponovo nakon kratke pauze
                    await Task.Delay(100);
                    if (txtRezultat == null || cmbReprezentacije2 == null)
                    {
                        MessageBox.Show("Greška: Neki elementi prozora nisu inicijalizovani.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                txtRezultat.Text = "Učitavam podatke...";
                
                // Prvo učitaj reprezentacije (osnovni popis)
                _teams = await _matchService.GetTeamsAsync(TournamentType);
                
                if (txtRezultat != null)
                    txtRezultat.Text = $"Teams (osnovni): {(_teams?.Count ?? 0)}";
                
                // Zatim učitaj utakmice
                _matches = await _matchService.GetMatchesAsync(TournamentType);
                
                if (txtRezultat != null)
                    txtRezultat.Text = $"Teams: {(_teams?.Count ?? 0)}, Matches: {(_matches?.Count ?? 0)}";

                if (_matches == null || _matches.Count == 0 || _teams == null || _teams.Count == 0)
                {
                    if (txtRezultat != null)
                        txtRezultat.Text = "Nije moguće učitati podatke. Provjerite internet vezu.";
                    MessageBox.Show("Nije moguće učitati podatke. Provjerite internet vezu.", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Inicijaliziraj sve nazive reprezentacija za pretraživanje
                _allTeamNames = _teams.Select(t => $"{t.Country} ({t.FIFA_Code})").ToList();
                
                // Postavi početni popis reprezentacija
                if (cmbReprezentacije2 != null)
                    cmbReprezentacije2.ItemsSource = _allTeamNames;
                
                // Debug info
                if (txtRezultat != null)
                {
                    txtRezultat.Text = $"Učitano {_teams.Count} reprezentacija i {_matches.Count} utakmica";
                    txtRezultat.Text += "\n\nOdaberite reprezentaciju iz gornjeg izbornika da vidite protivnike.";
                    
                    // Test prva reprezentacija
                    if (_teams.Count > 0)
                    {
                        var firstTeam = _teams[0];
                        txtRezultat.Text += $"\n\nPrva reprezentacija: {firstTeam.Country} ({firstTeam.FIFA_Code})";
                    }

                    // Test prva utakmica
                    if (_matches.Count > 0)
                    {
                        var firstMatch = _matches[0];
                        txtRezultat.Text += $"\nPrva utakmica: {firstMatch.Home_Team?.Country} vs {firstMatch.Away_Team?.Country}";
                    }
                }
            }
            catch (System.Exception ex)
            {
                if (txtRezultat != null)
                {
                    txtRezultat.Text = $"Greška: {ex.Message}";
                }
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Nova metoda za pretraživanje reprezentacija
        private void txtPretrazivanje_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (_allTeamNames == null || _teams == null) return;

            string searchText = txtPretrazivanje.Text.Trim();
            
            if (string.IsNullOrEmpty(searchText))
            {
                // Ako je pretraživanje prazno, prikaži sve reprezentacije
                cmbReprezentacije2.ItemsSource = _allTeamNames;
            }
            else
            {
                // Koristi novu metodu iz MatchService za filtriranje
                var filteredTeams = _matchService.FilterTeamsByName(_teams, searchText);
                var filteredTeamNames = filteredTeams.Select(t => $"{t.Country} ({t.FIFA_Code})").ToList();
                
                cmbReprezentacije2.ItemsSource = filteredTeamNames;
                
                // Ako je pronađena točno jedna reprezentacija, automatski je odaberi
                if (filteredTeamNames.Count == 1)
                {
                    cmbReprezentacije2.SelectedItem = filteredTeamNames[0];
                }
            }
        }





        private void BtnDetalji_Click(object sender, RoutedEventArgs e)
        {
            if (cmbReprezentacije2.SelectedItem != null && _teams != null)
            {
                string selectedItemText = cmbReprezentacije2.SelectedItem.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(selectedItemText)) return;
                
                var selectedTeam = _teams.FirstOrDefault(t => selectedItemText.Contains(t.FIFA_Code));
                if (selectedTeam != null)
                {
                    // Dodajem animaciju otvaranja prozora
                    TeamDetailsWindow detailsWindow = new TeamDetailsWindow(selectedTeam);
                    DoubleAnimation animation = new DoubleAnimation(0, 1, new Duration(System.TimeSpan.FromSeconds(0.5)));
                    detailsWindow.BeginAnimation(OpacityProperty, animation);
                    detailsWindow.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Prvo odaberite reprezentaciju iz gornjeg izbornika.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Event handler za checkbox igrača reprezentacije
        private void chkIgraciReprezentacije_Checked(object sender, RoutedEventArgs e)
        {
            if (cmbReprezentacije2.SelectedItem != null)
            {
                txtRezultat.Text += "\n\n👥 Checkbox za igrače reprezentacije je označen!";
                // Ovdje možete dodati logiku za prikaz igrača
            }
        }

        private void chkIgraciReprezentacije_Unchecked(object sender, RoutedEventArgs e)
        {
            txtRezultat.Text += "\n\n👥 Checkbox za igrače reprezentacije je odznačen!";
            // Ovdje možete dodati logiku za sakrivanje igrača
        }

        // Event handler za slider utakmica
        private void sliderUtakmice_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sliderUtakmice.Value > 0)
            {
                txtSliderValue.Text = ((int)sliderUtakmice.Value).ToString();
                
                // Ako je odabrana reprezentacija, ažuriraj prikaz utakmica
                if (cmbReprezentacije2.SelectedItem != null)
                {
                    string selectedItemText = cmbReprezentacije2.SelectedItem.ToString() ?? string.Empty;
                    if (!string.IsNullOrEmpty(selectedItemText))
                    {
                        var selectedTeam = _teams?.FirstOrDefault(t => selectedItemText.Contains(t.FIFA_Code));
                        if (selectedTeam != null)
                        {
                            PrikaziSveUtakmice(selectedTeam.FIFA_Code, (int)sliderUtakmice.Value);
                        }
                    }
                }
            }
        }

        // Metoda za prikaz svih utakmica odabrane reprezentacije
        private void PrikaziSveUtakmice(string fifaKod, int maxUtakmica)
        {
            if (_matches == null) return;

            // Pronađi SVE utakmice gdje je odabrana reprezentacija domaćin ILI gost
            var sveUtakmice = _matches
                .Where(m => m.Home_Team?.FIFA_Code == fifaKod || m.Away_Team?.FIFA_Code == fifaKod)
                .OrderByDescending(m => m.Date) // Najnovije prvo
                .Take(maxUtakmica)
                .ToList();

            if (sveUtakmice.Any())
            {
                txtSveUtakmice.Text = $"🏆 Sve utakmice za {fifaKod} (prikazano {sveUtakmice.Count} od ukupno {_matches.Count(m => m.Home_Team?.FIFA_Code == fifaKod || m.Away_Team?.FIFA_Code == fifaKod)}):\n\n";
                
                foreach (var match in sveUtakmice)
                {
                    string homeTeam = match.Home_Team?.Country ?? "N/A";
                    string awayTeam = match.Away_Team?.Country ?? "N/A";
                    string homeFifa = match.Home_Team?.FIFA_Code ?? "N/A";
                    string awayFifa = match.Away_Team?.FIFA_Code ?? "N/A";
                    string date = !string.IsNullOrEmpty(match.Date) ? match.Date : "N/A";
                    
                    // Označi odabranu reprezentaciju
                    if (homeFifa == fifaKod)
                    {
                        txtSveUtakmice.Text += $"⚽ {homeTeam} ({homeFifa}) vs {awayTeam} ({awayFifa}) - {date}\n";
                    }
                    else
                    {
                        txtSveUtakmice.Text += $"⚽ {awayTeam} ({awayFifa}) vs {homeTeam} ({homeFifa}) - {date}\n";
                    }
                }
            }
            else
            {
                txtSveUtakmice.Text = "❌ Nema pronađenih utakmica za ovu reprezentaciju.";
            }
        }

        // Event handler za drugi padajući izbornik
        private void cmbReprezentacije2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbReprezentacije2.SelectedItem != null)
            {
                string selectedItemText = cmbReprezentacije2.SelectedItem.ToString() ?? string.Empty;
                if (string.IsNullOrEmpty(selectedItemText)) return;

                // Pronađi FIFA kod odabrane reprezentacije
                var selectedTeam = _teams?.FirstOrDefault(t => selectedItemText.Contains(t.FIFA_Code));
                if (selectedTeam != null)
                {
                    // Popuni FIFA kod polje
                    txtFifaKod.Text = selectedTeam.FIFA_Code;
                    
                    // Prikaži informacije o mečevima
                    PrikaziInformacijeOMacevima(selectedTeam.FIFA_Code);
                    
                    // Popuni 4 kvadrata
                    PopuniKvadrate(selectedTeam.FIFA_Code);
                    
                    // Prikaži sve utakmice s trenutnim slider vrijednostima
                    PrikaziSveUtakmice(selectedTeam.FIFA_Code, (int)sliderUtakmice.Value);
                }
            }
        }

        // Event handler za unos FIFA koda
        private void txtFifaKod_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Automatski pretvori u velika slova
            if (txtFifaKod.Text != txtFifaKod.Text.ToUpper())
            {
                txtFifaKod.Text = txtFifaKod.Text.ToUpper();
                txtFifaKod.CaretIndex = txtFifaKod.Text.Length; // Postavi kursor na kraj
            }

            if (txtFifaKod.Text.Length == 3)
            {
                string fifaKod = txtFifaKod.Text;
                
                // Pronađi tim po FIFA kodu
                var selectedTeam = _teams?.FirstOrDefault(t => t.FIFA_Code.Equals(fifaKod, StringComparison.OrdinalIgnoreCase));
                if (selectedTeam != null)
                {
                    // Odaberi u drugom izborniku
                    string teamText = $"{selectedTeam.Country} ({selectedTeam.FIFA_Code})";
                    cmbReprezentacije2.SelectedItem = teamText;
                    
                    // Prikaži informacije o mečevima
                    PrikaziInformacijeOMacevima(fifaKod);
                    
                    // Popuni 4 kvadrata
                    PopuniKvadrate(fifaKod);
                }
                else
                {
                    txtMacevi.Text = "❌ FIFA kod nije pronađen!";
                }
            }
        }

        // Metoda za prikaz informacija o mečevima
        private void PrikaziInformacijeOMacevima(string fifaKod)
        {
            if (_matches == null) return;

            var matchesForTeam = _matches
                .Where(m => m.Home_Team?.FIFA_Code == fifaKod || m.Away_Team?.FIFA_Code == fifaKod)
                .ToList();

            if (matchesForTeam.Any())
            {
                txtMacevi.Text = $"🏆 Reprezentacija: {fifaKod}\n";
                txtMacevi.Text += $"📊 Ukupno mečeva: {matchesForTeam.Count}\n\n";
                
                foreach (var match in matchesForTeam.Take(3))
                {
                    string homeTeam = match.Home_Team?.Country ?? "N/A";
                    string awayTeam = match.Away_Team?.Country ?? "N/A";
                    
                    txtMacevi.Text += $"⚽ {homeTeam} vs {awayTeam}\n";
                }
            }
            else
            {
                txtMacevi.Text = "❌ Nema pronađenih mečeva za ovu reprezentaciju.";
            }
        }

        // Metoda za popunjavanje 4 kvadrata
        private void PopuniKvadrate(string fifaKod)
        {
            if (_teams == null || _matches == null) return;

            var team = _teams.FirstOrDefault(t => t.FIFA_Code == fifaKod);
            if (team == null) return;

            // Kvadrat 1 - Osnovne informacije (element ne postoji u XAML)
            // txtKvadrat1.Text = $"Država: {team.Country}\nFIFA kod: {team.FIFA_Code}\nGrupa: {team.Group}";

            // Kvadrat 2 - Statistika mečeva (element ne postoji u XAML)
            // txtKvadrat2.Text = $"Pobjede: {team.Wins}\nNeriješeno: {team.Draws}\nPorazi: {team.Losses}";

            // Kvadrat 3 - Golovi (koristimo postojeća svojstva iz Team modela)
            txtKvadrat3.Text = $"Golovi za: {team.Goals_For}\nGolovi protiv: {team.Goals_Against}\nGol razlika: {team.GoalDifference}";

            // Kvadrat 4 - Zadnji meč
            var matchesForTeam = _matches
                .Where(m => m.Home_Team?.FIFA_Code == fifaKod || m.Away_Team?.FIFA_Code == fifaKod)
                .ToList();
                
            var lastMatch = matchesForTeam.OrderByDescending(m => m.Date).FirstOrDefault();
            if (lastMatch != null)
            {
                string homeTeam = lastMatch.Home_Team?.Country ?? "N/A";
                string awayTeam = lastMatch.Away_Team?.Country ?? "N/A";
                
                txtKvadrat4.Text = $"Zadnji meč:\n{homeTeam} vs {awayTeam}";
            }
            else
            {
                txtKvadrat4.Text = "Nema mečeva";
            }
        }

        private void PopuniKvadrate()
        {
            try
            {
                if (_teams == null || _teams.Count == 0)
                {
                    txtKvadrat3.Text = "Nema podataka o timovima";
                    txtKvadrat4.Text = "Nema podataka o timovima";
                    return;
                }

                // Kvadrat 3 - Statistika timova
                var topTeams = _teams.OrderByDescending(t => t.Wins).Take(3).ToList();
                var kvadrat3Text = "Top 3 timovi po pobjedama:\n";
                foreach (var team in topTeams)
                {
                    kvadrat3Text += $"• {team.Country}: {team.Wins}W, {team.Losses}L, {team.Draws}D\n";
                }
                txtKvadrat3.Text = kvadrat3Text;

                // Kvadrat 4 - Ukupan broj golova
                var totalGoals = _teams.Sum(t => t.Goals_For);
                var totalGoalsAgainst = _teams.Sum(t => t.Goals_Against);
                txtKvadrat4.Text = $"Ukupan broj golova:\n• Za: {totalGoals}\n• Protiv: {totalGoalsAgainst}\n• Razlika: {totalGoals - totalGoalsAgainst}";
            }
            catch (Exception ex)
            {
                txtKvadrat3.Text = $"Greška: {ex.Message}";
                txtKvadrat4.Text = $"Greška: {ex.Message}";
            }
        }

        // Drag and Drop funkcionalnost za igrače
        private void lstSviIgraci_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is ListBox listBox)
            {
                var item = GetItemAtPosition(listBox, e.GetPosition(listBox));
                if (item != null)
                {
                    DragDrop.DoDragDrop(listBox, item, DragDropEffects.Copy);
                }
            }
        }

        private void lstOdabraniIgraci_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Player)))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void lstOdabraniIgraci_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Player)))
            {
                var player = (Player)e.Data.GetData(typeof(Player));
                var targetListBox = (ListBox)sender;
                
                // Provjeri da li igrač već postoji u listi
                if (!targetListBox.Items.Cast<Player>().Any(p => p.Name == player.Name))
                {
                    targetListBox.Items.Add(player);
                }
            }
        }

        private object GetItemAtPosition(ListBox listBox, Point position)
        {
            var result = VisualTreeHelper.HitTest(listBox, position);
            if (result != null)
            {
                var element = result.VisualHit;
                while (element != null && !(element is ListBoxItem))
                {
                    element = VisualTreeHelper.GetParent(element);
                }
                if (element is ListBoxItem item)
                {
                    return item.DataContext;
                }
            }
            return null;
        }

        // Popuni listu svih igrača
        private void PopuniListuIgraci()
        {
            try
            {
                if (_teams == null || _teams.Count == 0)
                    return;

                var allPlayers = new List<Player>();
                
                foreach (var team in _teams)
                {
                    if (team.StartingEleven != null)
                    {
                        allPlayers.AddRange(team.StartingEleven);
                    }
                    if (team.Substitutes != null)
                    {
                        allPlayers.AddRange(team.Substitutes);
                    }
                }

                lstSviIgraci.ItemsSource = allPlayers;
                
                // Dodaj event handler za drag
                lstSviIgraci.PreviewMouseMove += lstSviIgraci_MouseMove;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri popunjavanju liste igrača: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
