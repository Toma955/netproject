using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WorldCupData;
using WorldCupData.Models;

namespace WorldCupWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private WorldCupDataManager _dataManager;
        private List<Team> _currentTeams;
        private List<Match> _currentMatches;
        private List<Team> _currentGroupResults;
        private string _currentGender = "men";

        public MainWindow()
        {
            InitializeComponent();
            _dataManager = new WorldCupDataManager();
            
            // Load saved settings and set gender selection
            LoadSettings();
            
            // Initialize UI
            UpdateStatus("Ready to load data");
        }

        private async void LoadTeamsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetLoadingState(true);
                UpdateStatus("Loading teams...");

                _currentTeams = await _dataManager.GetTeamsAsync(_currentGender);
                
                if (_currentTeams != null && _currentTeams.Count > 0)
                {
                    TeamsDataGrid.ItemsSource = _currentTeams;
                    
                    // Populate team selection combo box
                    TeamSelectionComboBox.ItemsSource = _currentTeams;
                    TeamSelectionComboBox.DisplayMemberPath = "Country";
                    
                    UpdateStatus($"Loaded {_currentTeams.Count} teams successfully");
                }
                else
                {
                    MessageBox.Show("No teams found for the selected gender.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateStatus("No teams found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teams: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error loading teams");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void LoadMatchesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetLoadingState(true);
                UpdateStatus("Loading matches...");

                _currentMatches = await _dataManager.GetMatchesAsync(_currentGender);
                
                if (_currentMatches != null && _currentMatches.Count > 0)
                {
                    MatchesDataGrid.ItemsSource = _currentMatches;
                    UpdateStatus($"Loaded {_currentMatches.Count} matches successfully");
                }
                else
                {
                    MessageBox.Show("No matches found for the selected gender.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateStatus("No matches found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading matches: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error loading matches");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void LoadTeamDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if (TeamSelectionComboBox.SelectedItem is Team selectedTeam)
            {
                try
                {
                    SetLoadingState(true);
                    UpdateStatus("Loading team details...");

                    // Get matches for the selected team
                    var teamMatches = await _dataManager.GetMatchesByCountryAsync(_currentGender, selectedTeam.FIFA_Code);
                    
                    if (teamMatches != null && teamMatches.Count > 0)
                    {
                        DisplayTeamDetails(selectedTeam, teamMatches);
                        UpdateStatus($"Loaded details for {selectedTeam.Country}");
                    }
                    else
                    {
                        DisplayTeamDetails(selectedTeam, new List<Match>());
                        UpdateStatus($"No matches found for {selectedTeam.Country}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading team details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    UpdateStatus("Error loading team details");
                }
                finally
                {
                    SetLoadingState(false);
                }
            }
            else
            {
                MessageBox.Show("Please select a team first.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DisplayTeamDetails(Team team, List<Match> matches)
        {
            TeamDetailsPanel.Children.Clear();
            
            // Add team info
            var teamInfo = new TextBlock
            {
                Text = $"Country: {team.Country}\n" +
                       $"FIFA Code: {team.FIFA_Code}\n" +
                       $"Wins: {team.Wins}\n" +
                       $"Losses: {team.Losses}\n" +
                       $"Draws: {team.Draws}\n" +
                       $"Points: {team.Points}\n" +
                       $"Goals For: {team.Goals_For}\n" +
                       $"Goals Against: {team.Goals_Against}\n" +
                       $"Goal Difference: {team.GoalDifference}\n" +
                       $"Total Matches: {team.TotalMatches}",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 20)
            };
            TeamDetailsPanel.Children.Add(teamInfo);

            // Add players info
            DisplayPlayers(team);

            // Add matches info
            if (matches.Count > 0)
            {
                var matchesHeader = new TextBlock
                {
                    Text = $"Recent Matches ({matches.Count}):",
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                };
                TeamDetailsPanel.Children.Add(matchesHeader);

                foreach (var match in matches.Take(5)) // Show last 5 matches
                {
                    var matchInfo = new TextBlock
                    {
                        Text = $"{match.Home_Team?.Country ?? "TBD"} vs {match.Away_Team?.Country ?? "TBD"} - {match.Stage_Name} ({match.Status})",
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 0, 0, 5)
                    };
                    TeamDetailsPanel.Children.Add(matchInfo);
                }
            }
        }

        private void GenderToggleButton_Checked(object sender, RoutedEventArgs e)
        {
            _currentGender = "women";
            UpdateStatus("Gender changed to: Women");
            
            // Save settings when gender changes
            SaveSettings();
            
            // Clear current data when gender changes
            TeamsDataGrid.ItemsSource = null;
            MatchesDataGrid.ItemsSource = null;
            GroupResultsDataGrid.ItemsSource = null;
            TeamSelectionComboBox.ItemsSource = null;
            TeamDetailsPanel.Children.Clear();
            GroupSelectionComboBox.ItemsSource = null;
        }

        private void GenderToggleButton_Unchecked(object sender, RoutedEventArgs e)
        {
            _currentGender = "men";
            UpdateStatus("Gender changed to: Men");
            
            // Save settings when gender changes
            SaveSettings();
            
            // Clear current data when gender changes
            TeamsDataGrid.ItemsSource = null;
            MatchesDataGrid.ItemsSource = null;
            GroupResultsDataGrid.ItemsSource = null;
            TeamSelectionComboBox.ItemsSource = null;
            TeamDetailsPanel.Children.Clear();
            GroupSelectionComboBox.ItemsSource = null;
        }

        private void TeamSelectionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // This can be used for additional functionality when team selection changes
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            // Refresh both teams and matches
            await RefreshData();
        }

        private async Task RefreshData()
        {
            try
            {
                SetLoadingState(true);
                UpdateStatus("Refreshing data...");

                // Refresh teams
                if (_currentTeams != null)
                {
                    _currentTeams = await _dataManager.GetTeamsAsync(_currentGender);
                    TeamsDataGrid.ItemsSource = _currentTeams;
                    TeamSelectionComboBox.ItemsSource = _currentTeams;
                }

                // Refresh matches
                if (_currentMatches != null)
                {
                    _currentMatches = await _dataManager.GetMatchesAsync(_currentGender);
                    MatchesDataGrid.ItemsSource = _currentMatches;
                }

                // Refresh group results
                if (_currentGroupResults != null)
                {
                    _currentGroupResults = await _dataManager.GetTeamsGroupResultsAsync(_currentGender);
                    GroupResultsDataGrid.ItemsSource = _currentGroupResults;
                }

                UpdateStatus("Data refreshed successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error refreshing data");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoadingState(bool isLoading)
        {
            LoadTeamsButton.IsEnabled = !isLoading;
            LoadMatchesButton.IsEnabled = !isLoading;
            LoadGroupResultsButton.IsEnabled = !isLoading;
            RefreshButton.IsEnabled = !isLoading;
            LoadTeamDetailsButton.IsEnabled = !isLoading;
            
            ProgressBar.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        }

        private void UpdateStatus(string message)
        {
            StatusTextBlock.Text = message;
        }

        private void LoadSettings()
        {
            try
            {
                const string settingsFile = "settings.txt";
                if (File.Exists(settingsFile))
                {
                    string[] settings = File.ReadAllLines(settingsFile);
                    if (settings.Length >= 2)
                    {
                        // Parse gender setting (first line)
                        string gender = settings[0];
                        
                        // Set the gender selection based on saved setting
                        if (gender == "men")
                        {
                            GenderToggleButton.IsChecked = false; // Men (unchecked)
                            _currentGender = "men";
                        }
                        else if (gender == "women")
                        {
                            GenderToggleButton.IsChecked = true; // Women (checked)
                            _currentGender = "women";
                        }
                        
                        // Second line: language (hr/en) - not used in MainWindow but kept for compatibility
                        string language = settings[1];
                        
                        UpdateStatus($"Loaded gender setting: {gender}");
                    }
                }
                else
                {
                    // Set default selection if no settings file exists
                    GenderToggleButton.IsChecked = false; // Men (unchecked)
                    _currentGender = "men";
                }
            }
            catch (Exception)
            {
                // If there's an error loading settings, use defaults
                GenderToggleButton.IsChecked = false; // Men (unchecked)
                _currentGender = "men";
                UpdateStatus("Error loading settings, using defaults");
            }
        }

        private void SaveSettings()
        {
            try
            {
                const string settingsFile = "settings.txt";
                // Get the gender based on ToggleButton state
                string gender = GenderToggleButton.IsChecked == true ? "women" : "men";
                
                // Save settings in a format compatible with other parts of the application
                // We'll keep the language as "hr" (Croatian) for now since MainWindow doesn't have language toggle
                File.WriteAllLines(settingsFile, new[] { gender, "hr", "800x600" });
                UpdateStatus("Settings saved");
            }
            catch (Exception)
            {
                UpdateStatus("Error saving settings");
            }
        }

        private void DisplayPlayers(Team team)
        {
            // Starting Eleven header
            var startingHeader = new TextBlock
            {
                Text = "Starting Eleven:",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10)
            };
            TeamDetailsPanel.Children.Add(startingHeader);

            if (team.StartingEleven != null && team.StartingEleven.Count > 0)
            {
                foreach (var player in team.StartingEleven)
                {
                    var playerInfo = new TextBlock
                    {
                        Text = $"#{player.Shirt_Number} {player.Name} - {player.Position}" + (player.Captain ? " (C)" : ""),
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(20, 0, 0, 2)
                    };
                    TeamDetailsPanel.Children.Add(playerInfo);
                }
            }
            else
            {
                var noPlayersInfo = new TextBlock
                {
                    Text = "No starting eleven data available",
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(20, 0, 0, 5)
                };
                TeamDetailsPanel.Children.Add(noPlayersInfo);
            }

            // Substitutes header
            var substitutesHeader = new TextBlock
            {
                Text = "Substitutes:",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 20, 0, 10)
            };
            TeamDetailsPanel.Children.Add(substitutesHeader);

            if (team.Substitutes != null && team.Substitutes.Count > 0)
            {
                foreach (var player in team.Substitutes)
                {
                    var playerInfo = new TextBlock
                    {
                        Text = $"#{player.Shirt_Number} {player.Name} - {player.Position}",
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(20, 0, 0, 2)
                    };
                    TeamDetailsPanel.Children.Add(playerInfo);
                }
            }
            else
            {
                var noSubstitutesInfo = new TextBlock
                {
                    Text = "No substitutes data available",
                    FontStyle = FontStyles.Italic,
                    Margin = new Thickness(20, 0, 0, 5)
                };
                TeamDetailsPanel.Children.Add(noSubstitutesInfo);
            }
        }

        private async void LoadGroupResultsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetLoadingState(true);
                UpdateStatus("Loading group results...");

                _currentGroupResults = await _dataManager.GetTeamsGroupResultsAsync(_currentGender);
                
                if (_currentGroupResults != null && _currentGroupResults.Count > 0)
                {
                    GroupResultsDataGrid.ItemsSource = _currentGroupResults;
                    
                    // Populate group selection combo box
                    var groups = _currentGroupResults
                        .Where(t => !string.IsNullOrEmpty(t.Group))
                        .Select(t => t.Group)
                        .Distinct()
                        .OrderBy(g => g)
                        .ToList();
                    
                    GroupSelectionComboBox.ItemsSource = groups;
                    
                    UpdateStatus($"Loaded {_currentGroupResults.Count} teams with group results successfully");
                }
                else
                {
                    MessageBox.Show("No group results found for the selected gender.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateStatus("No group results found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading group results: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error loading group results");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async void LoadAllGroupsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SetLoadingState(true);
                UpdateStatus("Loading all groups...");

                _currentGroupResults = await _dataManager.GetTeamsGroupResultsDetailedAsync(_currentGender, true);
                
                if (_currentGroupResults != null && _currentGroupResults.Count > 0)
                {
                    GroupResultsDataGrid.ItemsSource = _currentGroupResults;
                    UpdateStatus($"Loaded detailed group results for {_currentGroupResults.Count} teams successfully");
                }
                else
                {
                    MessageBox.Show("No detailed group results found.", "Information", MessageBoxButton.OK, MessageBoxImage.Error);
                    UpdateStatus("No detailed group results found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading detailed group results: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus("Error loading detailed group results");
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            // Save current settings before closing
            SaveSettings();
            
            _dataManager?.Dispose();
            base.OnClosed(e);
        }
    }
}
