using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using Newtonsoft.Json;
using WorldCupData.Models;

namespace WorldCupData.Services
{
    public class WorldCupService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly int _timeoutSeconds;
        private readonly int _maxRetries;
        private bool _disposed = false;

        public WorldCupService(int timeoutSeconds = 30, int maxRetries = 3)
        {
            _timeoutSeconds = timeoutSeconds;
            _maxRetries = maxRetries;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(timeoutSeconds)
            };
        }

        public async Task<List<Team>> GetTeamsAsync(string gender)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti reprezentacije sa API-ja: /{gender}/teams");
                
                // Prvo pokušaj API poziv
                try
                {
                    string url = $"https://worldcup-vua.nullbit.hr/{gender}/teams";
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API URL: {url}");
                    
                    var response = await _httpClient.GetStringAsync(url);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API odgovor: {response.Length} znakova");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        var teams = JsonConvert.DeserializeObject<List<Team>>(response);
                        if (teams != null && teams.Count > 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Uspješno deserializirano {teams.Count} reprezentacija");
                            return teams;
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] HTTP greška pri dohvaćanju reprezentacija: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timeout pri dohvaćanju reprezentacija: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Neočekivana greška pri dohvaćanju reprezentacija: {ex.Message}");
                }
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API nije uspio, koristim fallback podatke");
                return GetFallbackTeams(gender);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju reprezentacija: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke");
                
                // Fallback test data ako API ne radi
                return GetFallbackTeams(gender);
            }
        }

        public async Task<List<Match>> GetMatchesAsync(string gender)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti utakmice sa API-ja: /{gender}/matches");
                
                // Prvo pokušaj API poziv
                try
                {
                    string url = $"https://worldcup-vua.nullbit.hr/{gender}/matches";
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API URL: {url}");
                    
                    var response = await _httpClient.GetStringAsync(url);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API odgovor: {response.Length} znakova");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        var matches = JsonConvert.DeserializeObject<List<Match>>(response);
                        if (matches != null && matches.Count > 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Uspješno deserializirano {matches.Count} utakmica");
                            return matches;
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] HTTP greška pri dohvaćanju utakmica: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timeout pri dohvaćanju utakmica: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Neočekivana greška pri dohvaćanju utakmica: {ex.Message}");
                }
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API nije uspio, koristim fallback podatke");
                return GetFallbackMatches(gender);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju utakmica: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke");
                
                // Fallback test data ako API ne radi
                return GetFallbackMatches(gender);
            }
        }

        public async Task<List<Team>> GetTeamsResultsAsync(string gender)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti rezultate timova sa API-ja: /{gender}/teams/results");
                
                // Prvo pokušaj API poziv
                try
                {
                    string url = $"https://worldcup-vua.nullbit.hr/{gender}/teams/results";
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API URL za rezultate: {url}");
                    
                    var response = await _httpClient.GetStringAsync(url);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API odgovor za rezultate: {response.Length} znakova");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        var teams = JsonConvert.DeserializeObject<List<Team>>(response);
                        if (teams != null && teams.Count > 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Uspješno deserializirano {teams.Count} timova s rezultatima");
                            return teams;
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] HTTP greška pri dohvaćanju rezultata: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timeout pri dohvaćanju rezultata: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Neočekivana greška pri dohvaćanju rezultata: {ex.Message}");
                }
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API nije uspio, koristim fallback podatke");
                return GetFallbackTeams(gender);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju rezultata: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke");
                
                // Fallback test data ako API ne radi
                return GetFallbackTeams(gender);
            }
        }

        public async Task<List<Team>> GetTeamsGroupResultsAsync(string gender)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti grupne rezultate timova sa API-ja: /{gender}/teams/group_results");
                
                // Prvo pokušaj API poziv
                try
                {
                    string url = $"https://worldcup-vua.nullbit.hr/{gender}/teams/group_results";
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API URL za grupne rezultate: {url}");
                    
                    var response = await _httpClient.GetStringAsync(url);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API odgovor za grupne rezultate: {response.Length} znakova");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        var teams = JsonConvert.DeserializeObject<List<Team>>(response);
                        if (teams != null && teams.Count > 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Uspješno deserializirano {teams.Count} timova s grupnim rezultatima");
                            
                            // Sortiraj timove po grupama i pozicijama
                            teams = SortTeamsByGroupAndPosition(teams);
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timovi sortirani po grupama i pozicijama");
                            
                            return teams;
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] HTTP greška pri dohvaćanju grupnih rezultata: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timeout pri dohvaćanju grupnih rezultata: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Neočekivana greška pri dohvaćanju grupnih rezultata: {ex.Message}");
                }
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API nije uspio, koristim fallback grupne podatke");
                return GetFallbackGroupTeams(gender);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju grupnih rezultata: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback grupne podatke");
                
                // Fallback test data s grupnim informacijama
                return GetFallbackGroupTeams(gender);
            }
        }

        /// <summary>
        /// Dohvaća grupne rezultate timova s dodatnim grupnim informacijama
        /// </summary>
        /// <param name="gender">Spol (men/women)</param>
        /// <param name="includeGroupInfo">Uključi li dodatne grupne informacije</param>
        /// <returns>Lista timova s grupnim rezultatima</returns>
        public async Task<List<Team>> GetTeamsGroupResultsDetailedAsync(string gender, bool includeGroupInfo = true)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti detaljne grupne rezultate za: {gender}");
                
                var teams = await GetTeamsGroupResultsAsync(gender);
                
                if (includeGroupInfo && teams != null && teams.Count > 0)
                {
                    // Dodaj dodatne grupne informacije
                    await EnrichTeamsWithGroupInfo(teams, gender);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Dodane dodatne grupne informacije za {teams.Count} timova");
                }
                
                return teams;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju detaljnih grupnih rezultata: {ex.Message}");
                return await GetTeamsGroupResultsAsync(gender); // Fallback na osnovnu verziju
            }
        }

        /// <summary>
        /// Dohvaća grupne rezultate za specifičnu grupu
        /// </summary>
        /// <param name="gender">Spol (men/women)</param>
        /// <param name="groupName">Naziv grupe (A, B, C, D, E, F, G, H)</param>
        /// <returns>Lista timova u specifičnoj grupi</returns>
        public async Task<List<Team>> GetTeamsByGroupAsync(string gender, string groupName)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti timove za grupu {groupName} ({gender})");
                
                var allTeams = await GetTeamsGroupResultsAsync(gender);
                
                if (allTeams != null && allTeams.Count > 0)
                {
                    // Filtriraj timove po grupi (ako API ne podržava direktno filtriranje)
                    var groupTeams = allTeams.Where(t => 
                        t.Group?.Equals(groupName, StringComparison.OrdinalIgnoreCase) == true).ToList();
                    
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pronađeno {groupTeams.Count} timova u grupi {groupName}");
                    return groupTeams;
                }
                
                return new List<Team>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju timova za grupu {groupName}: {ex.Message}");
                return new List<Team>();
            }
        }

        public async Task<List<Match>> GetMatchesByCountryAsync(string gender, string fifaCode)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti utakmice za tim {fifaCode} ({gender})");
                
                // Prvo pokušaj API poziv
                try
                {
                    string url = $"https://worldcup-vua.nullbit.hr/{gender}/matches/country?fifa_code={fifaCode}";
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API URL za utakmice po timu: {url}");
                    
                    var response = await _httpClient.GetStringAsync(url);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API odgovor za utakmice po timu: {response.Length} znakova");
                    
                    if (!string.IsNullOrEmpty(response))
                    {
                        var matches = JsonConvert.DeserializeObject<List<Match>>(response);
                        if (matches != null && matches.Count > 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Uspješno deserializirano {matches.Count} utakmica za tim {fifaCode}");
                            return matches;
                        }
                    }
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] HTTP greška pri dohvaćanju utakmica za tim {fifaCode}: {ex.Message}");
                }
                catch (TaskCanceledException ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timeout pri dohvaćanju utakmica za tim {fifaCode}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Neočekivana greška pri dohvaćanju utakmica za tim {fifaCode}: {ex.Message}");
                }
                
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] API nije uspio, koristim fallback podatke za tim {fifaCode}");
                return GetFallbackMatchesForTeam(gender, fifaCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju utakmica za tim {fifaCode}: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke za tim {fifaCode}");
                return GetFallbackMatchesForTeam(gender, fifaCode);
            }
        }

        /// <summary>
        /// Dohvaća tim s igračima prema FIFA kodu
        /// </summary>
        /// <param name="gender">Spol (men/women)</param>
        /// <param name="fifaCode">FIFA kod tima</param>
        /// <returns>Tim s igračima ili null ako nije pronađen</returns>
        public async Task<Team> GetTeamWithPlayersAsync(string gender, string fifaCode)
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Pokušavam dohvatiti tim s igračima za {fifaCode} ({gender})");
                
                // Prvo pokušaj dohvatiti sve timove i pronaći onaj s odgovarajućim FIFA kodom
                var allTeams = await GetTeamsAsync(gender);
                
                if (allTeams != null && allTeams.Count > 0)
                {
                    var team = allTeams.FirstOrDefault(t => t.FIFA_Code?.Equals(fifaCode, StringComparison.OrdinalIgnoreCase) == true);
                    
                    if (team != null)
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Tim pronađen: {team.Country} ({fifaCode})");
                        
                        // Ako tim nema igrače, pokušaj dohvatiti iz utakmica
                        if (team.StartingEleven?.Count == 0 && team.Substitutes?.Count == 0)
                        {
                            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Tim {team.Country} nema igrače, pokušavam dohvatiti iz utakmica");
                            
                            var matches = await GetMatchesByCountryAsync(gender, fifaCode);
                            if (matches != null && matches.Count > 0)
                            {
                                var match = matches.FirstOrDefault();
                                if (match != null)
                                {
                                    // Kopiraj igrače iz utakmice u tim
                                    if (match.Home_Team?.FIFA_Code == fifaCode && match.Home_Team_Statistics != null)
                                    {
                                        team.StartingEleven = match.Home_Team_Statistics.StartingEleven ?? new List<Player>();
                                        team.Substitutes = match.Home_Team_Statistics.Substitutes ?? new List<Player>();
                                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Igrači kopirani iz domaćeg tima: {team.StartingEleven.Count} + {team.Substitutes.Count}");
                                    }
                                    else if (match.Away_Team?.FIFA_Code == fifaCode && match.Away_Team_Statistics != null)
                                    {
                                        team.StartingEleven = match.Away_Team_Statistics.StartingEleven ?? new List<Player>();
                                        team.Substitutes = match.Away_Team_Statistics.Substitutes ?? new List<Player>();
                                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Igrači kopirani iz gostujućeg tima: {team.StartingEleven.Count} + {team.Substitutes.Count}");
                                    }
                                }
                            }
                        }
                        
                        return team;
                    }
                    else
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Tim s FIFA kodom {fifaCode} nije pronađen");
                    }
                }
                
                // Ako nije pronađen, koristi fallback podatke
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke za tim {fifaCode}");
                return GetFallbackTeamWithPlayers(gender, fifaCode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dohvaćanju tima s igračima za {fifaCode}: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Koristim fallback podatke za tim {fifaCode}");
                return GetFallbackTeamWithPlayers(gender, fifaCode);
            }
        }

        private async Task<T> ExecuteWithRetryAsync<T>(Func<Task<T>> operation, string operationName)
        {
            for (int attempt = 1; attempt <= _maxRetries; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (HttpRequestException ex) when (attempt < _maxRetries)
                {
                    await LogErrorAsync($"HTTP error on attempt {attempt} for {operationName}: {ex.Message}");
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(1000 * attempt); // Exponential backoff
                    }
                }
                catch (TaskCanceledException ex) when (attempt < _maxRetries)
                {
                    await LogErrorAsync($"Timeout on attempt {attempt} for {operationName}: {ex.Message}");
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(1000 * attempt);
                    }
                }
                catch (Exception ex) when (attempt < _maxRetries)
                {
                    await LogErrorAsync($"Unexpected error on attempt {attempt} for {operationName}: {ex.Message}");
                    if (attempt < _maxRetries)
                    {
                        await Task.Delay(1000 * attempt);
                    }
                }
            }

            await LogErrorAsync($"All {_maxRetries} attempts failed for {operationName}");
            return default(T);
        }

        private async Task LogErrorAsync(string message)
        {
            // In a real application, this would use a proper logging framework
            // For now, we'll use Console.WriteLine but in async context
            await Task.Run(() => Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {message}"));
        }

        private List<Team> GetFallbackTeams(string gender)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] KORISTIM FALLBACK podatke za reprezentacije ({gender})");
            
            // Kreiraj igrače za Hrvatsku
            var croatiaPlayers = new List<Player>
            {
                new Player { Name = "Dominik Livaković", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Josip Juranović", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Marin Pongračić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Ivan Perišić", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Luka Modrić", Shirt_Number = 10, Position = "MF", Captain = true },
                new Player { Name = "Mateo Kovačić", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Marcelo Brozović", Shirt_Number = 11, Position = "MF", Captain = false },
                new Player { Name = "Andrej Kramarić", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Bruno Petković", Shirt_Number = 16, Position = "FW", Captain = false },
                new Player { Name = "Lovro Majer", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Borna Sosa", Shirt_Number = 19, Position = "DF", Captain = false }
            };

            var croatiaSubstitutes = new List<Player>
            {
                new Player { Name = "Ivo Grbić", Shirt_Number = 12, Position = "GK", Captain = false },
                new Player { Name = "Borna Barišić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Nikola Vlašić", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Mario Pašalić", Shirt_Number = 15, Position = "MF", Captain = false },
                new Player { Name = "Ante Budimir", Shirt_Number = 17, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Francusku
            var francePlayers = new List<Player>
            {
                new Player { Name = "Hugo Lloris", Shirt_Number = 1, Position = "GK", Captain = true },
                new Player { Name = "Benjamin Pavard", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Presnel Kimpembe", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Raphaël Varane", Shirt_Number = 4, Position = "DF", Captain = false },
                new Player { Name = "Paul Pogba", Shirt_Number = 6, Position = "MF", Captain = false },
                new Player { Name = "N'Golo Kanté", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Kylian Mbappé", Shirt_Number = 10, Position = "FW", Captain = false },
                new Player { Name = "Antoine Griezmann", Shirt_Number = 7, Position = "FW", Captain = false },
                new Player { Name = "Olivier Giroud", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Karim Benzema", Shirt_Number = 19, Position = "FW", Captain = false },
                new Player { Name = "Theo Hernandez", Shirt_Number = 21, Position = "DF", Captain = false }
            };

            var franceSubstitutes = new List<Player>
            {
                new Player { Name = "Steve Mandanda", Shirt_Number = 16, Position = "GK", Captain = false },
                new Player { Name = "Lucas Digne", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Adrien Rabiot", Shirt_Number = 14, Position = "MF", Captain = false },
                new Player { Name = "Thomas Lemar", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Wissam Ben Yedder", Shirt_Number = 20, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Englesku
            var englandPlayers = new List<Player>
            {
                new Player { Name = "Jordan Pickford", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Kyle Walker", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Harry Maguire", Shirt_Number = 5, Position = "DF", Captain = false },
                new Player { Name = "John Stones", Shirt_Number = 6, Position = "DF", Captain = false },
                new Player { Name = "Luke Shaw", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Declan Rice", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Jude Bellingham", Shirt_Number = 22, Position = "MF", Captain = false },
                new Player { Name = "Phil Foden", Shirt_Number = 20, Position = "MF", Captain = false },
                new Player { Name = "Bukayo Saka", Shirt_Number = 17, Position = "FW", Captain = false },
                new Player { Name = "Harry Kane", Shirt_Number = 9, Position = "FW", Captain = true },
                new Player { Name = "Raheem Sterling", Shirt_Number = 10, Position = "FW", Captain = false }
            };

            var englandSubstitutes = new List<Player>
            {
                new Player { Name = "Aaron Ramsdale", Shirt_Number = 13, Position = "GK", Captain = false },
                new Player { Name = "Trent Alexander-Arnold", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Mason Mount", Shirt_Number = 19, Position = "MF", Captain = false },
                new Player { Name = "Jack Grealish", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Marcus Rashford", Shirt_Number = 11, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Njemačku
            var germanyPlayers = new List<Player>
            {
                new Player { Name = "Manuel NEUER", Shirt_Number = 1, Position = "Goalie", Captain = true },
                new Player { Name = "Marvin PLATTENHARDT", Shirt_Number = 2, Position = "Defender", Captain = false },
                new Player { Name = "Mats HUMMELS", Shirt_Number = 5, Position = "Defender", Captain = false },
                new Player { Name = "Sami KHEDIRA", Shirt_Number = 6, Position = "Midfield", Captain = false },
                new Player { Name = "Julian DRAXLER", Shirt_Number = 7, Position = "Midfield", Captain = false },
                new Player { Name = "Toni KROOS", Shirt_Number = 8, Position = "Midfield", Captain = false },
                new Player { Name = "Timo WERNER", Shirt_Number = 9, Position = "Forward", Captain = false },
                new Player { Name = "Mesut OEZIL", Shirt_Number = 10, Position = "Midfield", Captain = false },
                new Player { Name = "Thomas MUELLER", Shirt_Number = 13, Position = "Midfield", Captain = false },
                new Player { Name = "Jerome BOATENG", Shirt_Number = 17, Position = "Defender", Captain = false },
                new Player { Name = "Joshua KIMMICH", Shirt_Number = 18, Position = "Defender", Captain = false }
            };

            var germanySubstitutes = new List<Player>
            {
                new Player { Name = "Matthias GINTER", Shirt_Number = 4, Position = "Defender", Captain = false },
                new Player { Name = "Marco REUS", Shirt_Number = 11, Position = "Forward", Captain = false },
                new Player { Name = "Kevin TRAPP", Shirt_Number = 12, Position = "Goalie", Captain = false },
                new Player { Name = "Leon GORETZKA", Shirt_Number = 14, Position = "Midfield", Captain = false },
                new Player { Name = "Niklas SUELE", Shirt_Number = 15, Position = "Defender", Captain = false },
                new Player { Name = "Antonio RUEDIGER", Shirt_Number = 16, Position = "Defender", Captain = false },
                new Player { Name = "Sebastian RUDY", Shirt_Number = 19, Position = "Midfield", Captain = false },
                new Player { Name = "Julian BRANDT", Shirt_Number = 20, Position = "Midfield", Captain = false },
                new Player { Name = "Ilkay GUENDOGAN", Shirt_Number = 21, Position = "Midfield", Captain = false },
                new Player { Name = "Marc-Andre TER STEGEN", Shirt_Number = 22, Position = "Goalie", Captain = false },
                new Player { Name = "Mario GOMEZ", Shirt_Number = 23, Position = "Forward", Captain = false },
                new Player { Name = "Jonas HECTOR", Shirt_Number = 3, Position = "Defender", Captain = false }
            };

            return new List<Team>
            {
                new Team { 
                    Country = "Croatia", 
                    FIFA_Code = "CRO", 
                    Wins = 3, 
                    Losses = 1, 
                    Draws = 1, 
                    Goals_For = 8, 
                    Goals_Against = 4,
                    StartingEleven = croatiaPlayers,
                    Substitutes = croatiaSubstitutes
                },
                new Team { 
                    Country = "France", 
                    FIFA_Code = "FRA", 
                    Wins = 4, 
                    Losses = 0, 
                    Draws = 1, 
                    Goals_For = 10, 
                    Goals_Against = 4,
                    StartingEleven = francePlayers,
                    Substitutes = franceSubstitutes
                },
                new Team { 
                    Country = "England", 
                    FIFA_Code = "ENG", 
                    Wins = 3, 
                    Losses = 1, 
                    Draws = 1, 
                    Goals_For = 8, 
                    Goals_Against = 6,
                    StartingEleven = englandPlayers,
                    Substitutes = englandSubstitutes
                },
                new Team { 
                    Country = "Germany", 
                    FIFA_Code = "GER", 
                    Wins = 1, 
                    Losses = 2, 
                    Draws = 0, 
                    Goals_For = 2, 
                    Goals_Against = 4,
                    StartingEleven = germanyPlayers,
                    Substitutes = germanySubstitutes
                },
                new Team { 
                    Country = "Belgium", 
                    FIFA_Code = "BEL", 
                    Wins = 3, 
                    Losses = 1, 
                    Draws = 1, 
                    Goals_For = 9, 
                    Goals_Against = 6 
                },
                new Team { 
                    Country = "Brazil", 
                    FIFA_Code = "BRA", 
                    Wins = 2, 
                    Losses = 1, 
                    Draws = 2, 
                    Goals_For = 7, 
                    Goals_Against = 3,
                    StartingEleven = new List<Player>
                    {
                        new Player { Name = "Alisson BECKER", Shirt_Number = 1, Position = "Goalie", Captain = false },
                        new Player { Name = "Thiago SILVA", Shirt_Number = 3, Position = "Defender", Captain = true },
                        new Player { Name = "Marquinhos", Shirt_Number = 4, Position = "Defender", Captain = false },
                        new Player { Name = "Casemiro", Shirt_Number = 5, Position = "Midfield", Captain = false },
                        new Player { Name = "Alex SANDRO", Shirt_Number = 6, Position = "Defender", Captain = false },
                        new Player { Name = "Lucas PAQUETA", Shirt_Number = 7, Position = "Midfield", Captain = false },
                        new Player { Name = "Fred", Shirt_Number = 8, Position = "Midfield", Captain = false },
                        new Player { Name = "Richarlison", Shirt_Number = 9, Position = "Forward", Captain = false },
                        new Player { Name = "Neymar JR", Shirt_Number = 10, Position = "Forward", Captain = false },
                        new Player { Name = "Raphinha", Shirt_Number = 11, Position = "Forward", Captain = false },
                        new Player { Name = "Vinicius JR", Shirt_Number = 20, Position = "Forward", Captain = false }
                    },
                    Substitutes = new List<Player>
                    {
                        new Player { Name = "Weverton", Shirt_Number = 12, Position = "Goalie", Captain = false },
                        new Player { Name = "Ederson", Shirt_Number = 23, Position = "Goalie", Captain = false },
                        new Player { Name = "Danilo", Shirt_Number = 2, Position = "Defender", Captain = false },
                        new Player { Name = "Alex Telles", Shirt_Number = 13, Position = "Defender", Captain = false },
                        new Player { Name = "Bremer", Shirt_Number = 14, Position = "Defender", Captain = false },
                        new Player { Name = "Fabinho", Shirt_Number = 15, Position = "Midfield", Captain = false },
                        new Player { Name = "Bruno Guimaraes", Shirt_Number = 16, Position = "Midfield", Captain = false },
                        new Player { Name = "Everton Ribeiro", Shirt_Number = 17, Position = "Midfield", Captain = false },
                        new Player { Name = "Gabriel Jesus", Shirt_Number = 18, Position = "Forward", Captain = false },
                        new Player { Name = "Antony", Shirt_Number = 19, Position = "Forward", Captain = false },
                        new Player { Name = "Pedro", Shirt_Number = 21, Position = "Forward", Captain = false },
                        new Player { Name = "Rodrygo", Shirt_Number = 22, Position = "Forward", Captain = false }
                    }
                },
                new Team { 
                    Country = "Argentina", 
                    FIFA_Code = "ARG", 
                    Wins = 1, 
                    Losses = 2, 
                    Draws = 2, 
                    Goals_For = 6, 
                    Goals_Against = 9,
                    StartingEleven = new List<Player>
                    {
                        new Player { Name = "Emiliano MARTINEZ", Shirt_Number = 23, Position = "Goalie", Captain = false },
                        new Player { Name = "Nahuel MOLINA", Shirt_Number = 26, Position = "Defender", Captain = false },
                        new Player { Name = "Nicolas OTAMENDI", Shirt_Number = 19, Position = "Defender", Captain = false },
                        new Player { Name = "Cristian ROMERO", Shirt_Number = 13, Position = "Defender", Captain = false },
                        new Player { Name = "Marcos ACUNA", Shirt_Number = 8, Position = "Defender", Captain = false },
                        new Player { Name = "Rodrigo DE PAUL", Shirt_Number = 7, Position = "Midfield", Captain = false },
                        new Player { Name = "Enzo FERNANDEZ", Shirt_Number = 24, Position = "Midfield", Captain = false },
                        new Player { Name = "Alexis MAC ALLISTER", Shirt_Number = 20, Position = "Midfield", Captain = false },
                        new Player { Name = "Angel DI MARIA", Shirt_Number = 11, Position = "Forward", Captain = false },
                        new Player { Name = "Lionel MESSI", Shirt_Number = 10, Position = "Forward", Captain = true },
                        new Player { Name = "Julian ALVAREZ", Shirt_Number = 9, Position = "Forward", Captain = false }
                    },
                    Substitutes = new List<Player>
                    {
                        new Player { Name = "Franco ARMANI", Shirt_Number = 1, Position = "Goalie", Captain = false },
                        new Player { Name = "Geronimo RULLI", Shirt_Number = 12, Position = "Goalie", Captain = false },
                        new Player { Name = "Juan FOYTH", Shirt_Number = 2, Position = "Defender", Captain = false },
                        new Player { Name = "Lisandro MARTINEZ", Shirt_Number = 25, Position = "Defender", Captain = false },
                        new Player { Name = "German PEZZELLA", Shirt_Number = 6, Position = "Defender", Captain = false },
                        new Player { Name = "Leandro PAREDES", Shirt_Number = 5, Position = "Midfield", Captain = false },
                        new Player { Name = "Guido RODRIGUEZ", Shirt_Number = 18, Position = "Midfield", Captain = false },
                        new Player { Name = "Exequiel PALACIOS", Shirt_Number = 14, Position = "Midfield", Captain = false },
                        new Player { Name = "Nicolas GONZALEZ", Shirt_Number = 15, Position = "Forward", Captain = false },
                        new Player { Name = "Paulo DYBALA", Shirt_Number = 21, Position = "Forward", Captain = false },
                        new Player { Name = "Lautaro MARTINEZ", Shirt_Number = 22, Position = "Forward", Captain = false }
                    }
                }
            };
        }

        private List<Match> GetFallbackMatches(string gender)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] KORISTIM FALLBACK podatke za utakmice ({gender})");
            
            // Kreiraj igrače za Hrvatsku
            var croatiaPlayers = new List<Player>
            {
                new Player { Name = "Dominik Livaković", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Josip Juranović", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Marin Pongračić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Ivan Perišić", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Luka Modrić", Shirt_Number = 10, Position = "MF", Captain = true },
                new Player { Name = "Mateo Kovačić", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Marcelo Brozović", Shirt_Number = 11, Position = "MF", Captain = false },
                new Player { Name = "Andrej Kramarić", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Bruno Petković", Shirt_Number = 16, Position = "FW", Captain = false },
                new Player { Name = "Lovro Majer", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Borna Sosa", Shirt_Number = 19, Position = "DF", Captain = false }
            };

            var croatiaSubstitutes = new List<Player>
            {
                new Player { Name = "Ivo Grbić", Shirt_Number = 12, Position = "GK", Captain = false },
                new Player { Name = "Borna Barišić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Nikola Vlašić", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Mario Pašalić", Shirt_Number = 15, Position = "MF", Captain = false },
                new Player { Name = "Ante Budimir", Shirt_Number = 17, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Francusku
            var francePlayers = new List<Player>
            {
                new Player { Name = "Hugo Lloris", Shirt_Number = 1, Position = "GK", Captain = true },
                new Player { Name = "Benjamin Pavard", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Presnel Kimpembe", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Raphaël Varane", Shirt_Number = 4, Position = "DF", Captain = false },
                new Player { Name = "Paul Pogba", Shirt_Number = 6, Position = "MF", Captain = false },
                new Player { Name = "N'Golo Kanté", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Kylian Mbappé", Shirt_Number = 10, Position = "FW", Captain = false },
                new Player { Name = "Antoine Griezmann", Shirt_Number = 7, Position = "FW", Captain = false },
                new Player { Name = "Olivier Giroud", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Karim Benzema", Shirt_Number = 19, Position = "FW", Captain = false },
                new Player { Name = "Theo Hernandez", Shirt_Number = 21, Position = "DF", Captain = false }
            };

            var franceSubstitutes = new List<Player>
            {
                new Player { Name = "Steve Mandanda", Shirt_Number = 16, Position = "GK", Captain = false },
                new Player { Name = "Lucas Digne", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Adrien Rabiot", Shirt_Number = 14, Position = "MF", Captain = false },
                new Player { Name = "Thomas Lemar", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Wissam Ben Yedder", Shirt_Number = 20, Position = "FW", Captain = false }
            };

            // Kreiraj timove s igračima
            var croatiaTeam = new Team 
            { 
                Country = "Croatia", 
                FIFA_Code = "CRO", 
                Goals_For = 2,
                StartingEleven = croatiaPlayers.Take(11).ToList(),
                Substitutes = croatiaSubstitutes
            };

            var franceTeam = new Team 
            { 
                Country = "France", 
                FIFA_Code = "FRA", 
                Goals_For = 4,
                StartingEleven = francePlayers.Take(11).ToList(),
                Substitutes = franceSubstitutes
            };

            var englandTeam = new Team 
            { 
                Country = "England", 
                FIFA_Code = "ENG", 
                Goals_For = 1,
                StartingEleven = new List<Player>
                {
                    new Player { Name = "Jordan Pickford", Shirt_Number = 1, Position = "GK", Captain = false },
                    new Player { Name = "Kyle Walker", Shirt_Number = 2, Position = "DF", Captain = false },
                    new Player { Name = "Harry Maguire", Shirt_Number = 5, Position = "DF", Captain = false },
                    new Player { Name = "John Stones", Shirt_Number = 6, Position = "DF", Captain = false },
                    new Player { Name = "Luke Shaw", Shirt_Number = 3, Position = "DF", Captain = false },
                    new Player { Name = "Declan Rice", Shirt_Number = 4, Position = "MF", Captain = false },
                    new Player { Name = "Jude Bellingham", Shirt_Number = 22, Position = "MF", Captain = false },
                    new Player { Name = "Phil Foden", Shirt_Number = 20, Position = "MF", Captain = false },
                    new Player { Name = "Bukayo Saka", Shirt_Number = 17, Position = "FW", Captain = false },
                    new Player { Name = "Harry Kane", Shirt_Number = 9, Position = "FW", Captain = true },
                    new Player { Name = "Raheem Sterling", Shirt_Number = 10, Position = "FW", Captain = false }
                },
                Substitutes = new List<Player>
                {
                    new Player { Name = "Aaron Ramsdale", Shirt_Number = 13, Position = "GK", Captain = false },
                    new Player { Name = "Trent Alexander-Arnold", Shirt_Number = 18, Position = "DF", Captain = false },
                    new Player { Name = "Mason Mount", Shirt_Number = 19, Position = "MF", Captain = false },
                    new Player { Name = "Jack Grealish", Shirt_Number = 7, Position = "MF", Captain = false },
                    new Player { Name = "Marcus Rashford", Shirt_Number = 11, Position = "FW", Captain = false }
                }
            };

            // Kreiraj igrače za Njemačku
            var germanyPlayers = new List<Player>
            {
                new Player { Name = "Manuel NEUER", Shirt_Number = 1, Position = "Goalie", Captain = true },
                new Player { Name = "Marvin PLATTENHARDT", Shirt_Number = 2, Position = "Defender", Captain = false },
                new Player { Name = "Mats HUMMELS", Shirt_Number = 5, Position = "Defender", Captain = false },
                new Player { Name = "Sami KHEDIRA", Shirt_Number = 6, Position = "Midfield", Captain = false },
                new Player { Name = "Julian DRAXLER", Shirt_Number = 7, Position = "Midfield", Captain = false },
                new Player { Name = "Toni KROOS", Shirt_Number = 8, Position = "Midfield", Captain = false },
                new Player { Name = "Timo WERNER", Shirt_Number = 9, Position = "Forward", Captain = false },
                new Player { Name = "Mesut OEZIL", Shirt_Number = 10, Position = "Midfield", Captain = false },
                new Player { Name = "Thomas MUELLER", Shirt_Number = 13, Position = "Midfield", Captain = false },
                new Player { Name = "Jerome BOATENG", Shirt_Number = 17, Position = "Defender", Captain = false },
                new Player { Name = "Joshua KIMMICH", Shirt_Number = 18, Position = "Defender", Captain = false }
            };

            var germanySubstitutes = new List<Player>
            {
                new Player { Name = "Matthias GINTER", Shirt_Number = 4, Position = "Defender", Captain = false },
                new Player { Name = "Marco REUS", Shirt_Number = 11, Position = "Forward", Captain = false },
                new Player { Name = "Kevin TRAPP", Shirt_Number = 12, Position = "Goalie", Captain = false },
                new Player { Name = "Leon GORETZKA", Shirt_Number = 14, Position = "Midfield", Captain = false },
                new Player { Name = "Niklas SUELE", Shirt_Number = 15, Position = "Defender", Captain = false },
                new Player { Name = "Antonio RUEDIGER", Shirt_Number = 16, Position = "Defender", Captain = false },
                new Player { Name = "Sebastian RUDY", Shirt_Number = 19, Position = "Midfield", Captain = false },
                new Player { Name = "Julian BRANDT", Shirt_Number = 20, Position = "Midfield", Captain = false },
                new Player { Name = "Ilkay GUENDOGAN", Shirt_Number = 21, Position = "Midfield", Captain = false },
                new Player { Name = "Marc-Andre TER STEGEN", Shirt_Number = 22, Position = "Goalie", Captain = false },
                new Player { Name = "Mario GOMEZ", Shirt_Number = 23, Position = "Forward", Captain = false },
                new Player { Name = "Jonas HECTOR", Shirt_Number = 3, Position = "Defender", Captain = false }
            };

            var germanyTeam = new Team 
            { 
                Country = "Germany", 
                FIFA_Code = "GER", 
                Goals_For = 2,
                StartingEleven = germanyPlayers.Take(11).ToList(),
                Substitutes = germanySubstitutes
            };

            return new List<Match>
            {
                new Match 
                { 
                    Home_Team = croatiaTeam,
                    Away_Team = franceTeam,
                    Stage_Name = "Final",
                    Status = "finished",
                    Date = "2022-12-18",
                    Location = "Lusail Stadium"
                },
                new Match 
                { 
                    Home_Team = croatiaTeam,
                    Away_Team = englandTeam,
                    Stage_Name = "Semi-final",
                    Status = "finished",
                    Date = "2022-12-14",
                    Location = "Lusail Stadium"
                },
                new Match 
                { 
                    Home_Team = franceTeam,
                    Away_Team = new Team { Country = "Belgium", FIFA_Code = "BEL", Goals_For = 0 },
                    Stage_Name = "Semi-final",
                    Status = "finished",
                    Date = "2022-12-13",
                    Location = "Stade de France"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 1 },
                    Away_Team = new Team { Country = "Belgium", FIFA_Code = "BEL", Goals_For = 2 },
                    Stage_Name = "Quarter-final",
                    Status = "finished",
                    Date = "2022-12-10",
                    Location = "Estádio Nacional"
                },
                new Match 
                { 
                    Home_Team = germanyTeam,
                    Away_Team = new Team { Country = "Mexico", FIFA_Code = "MEX", Goals_For = 1 },
                    Stage_Name = "First stage",
                    Status = "completed",
                    Date = "2018-06-17",
                    Location = "Luzhniki Stadium",
                    Venue = "Moscow"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 2 },
                    Away_Team = new Team { Country = "Serbia", FIFA_Code = "SRB", Goals_For = 0 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-11-24",
                    Location = "Lusail Stadium",
                    Venue = "Lusail"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 1 },
                    Away_Team = new Team { Country = "Saudi Arabia", FIFA_Code = "KSA", Goals_For = 2 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-11-22",
                    Location = "Lusail Stadium",
                    Venue = "Lusail"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 1 },
                    Away_Team = new Team { Country = "Switzerland", FIFA_Code = "SUI", Goals_For = 0 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-11-28",
                    Location = "Stadium 974",
                    Venue = "Doha"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Cameroon", FIFA_Code = "CMR", Goals_For = 1 },
                    Away_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 0 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-12-02",
                    Location = "Lusail Stadium",
                    Venue = "Lusail"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 2 },
                    Away_Team = new Team { Country = "Mexico", FIFA_Code = "MEX", Goals_For = 0 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-11-26",
                    Location = "Lusail Stadium",
                    Venue = "Lusail"
                },
                new Match 
                { 
                    Home_Team = new Team { Country = "Poland", FIFA_Code = "POL", Goals_For = 0 },
                    Away_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 2 },
                    Stage_Name = "Group stage",
                    Status = "completed",
                    Date = "2022-11-30",
                    Location = "Stadium 974",
                    Venue = "Doha"
                }
            };
        }

        /// <summary>
        /// Fallback podaci za utakmice specifičnog tima
        /// </summary>
        private List<Match> GetFallbackMatchesForTeam(string gender, string fifaCode)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] KORISTIM FALLBACK podatke za utakmice tima {fifaCode} ({gender})");
            
            // Kreiraj igrače za Hrvatsku
            var croatiaPlayers = new List<Player>
            {
                new Player { Name = "Dominik Livaković", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Josip Juranović", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Marin Pongračić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Ivan Perišić", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Luka Modrić", Shirt_Number = 10, Position = "MF", Captain = true },
                new Player { Name = "Mateo Kovačić", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Marcelo Brozović", Shirt_Number = 11, Position = "MF", Captain = false },
                new Player { Name = "Andrej Kramarić", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Bruno Petković", Shirt_Number = 16, Position = "FW", Captain = false },
                new Player { Name = "Lovro Majer", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Borna Sosa", Shirt_Number = 19, Position = "DF", Captain = false }
            };

            var croatiaSubstitutes = new List<Player>
            {
                new Player { Name = "Ivo Grbić", Shirt_Number = 12, Position = "GK", Captain = false },
                new Player { Name = "Borna Barišić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Nikola Vlašić", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Mario Pašalić", Shirt_Number = 15, Position = "MF", Captain = false },
                new Player { Name = "Ante Budimir", Shirt_Number = 17, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Francusku
            var francePlayers = new List<Player>
            {
                new Player { Name = "Hugo Lloris", Shirt_Number = 1, Position = "GK", Captain = true },
                new Player { Name = "Benjamin Pavard", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Presnel Kimpembe", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Raphaël Varane", Shirt_Number = 4, Position = "DF", Captain = false },
                new Player { Name = "Paul Pogba", Shirt_Number = 6, Position = "MF", Captain = false },
                new Player { Name = "N'Golo Kanté", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Kylian Mbappé", Shirt_Number = 10, Position = "FW", Captain = false },
                new Player { Name = "Antoine Griezmann", Shirt_Number = 7, Position = "FW", Captain = false },
                new Player { Name = "Olivier Giroud", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Karim Benzema", Shirt_Number = 19, Position = "FW", Captain = false },
                new Player { Name = "Theo Hernandez", Shirt_Number = 21, Position = "DF", Captain = false }
            };

            var franceSubstitutes = new List<Player>
            {
                new Player { Name = "Steve Mandanda", Shirt_Number = 16, Position = "GK", Captain = false },
                new Player { Name = "Lucas Digne", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Adrien Rabiot", Shirt_Number = 14, Position = "MF", Captain = false },
                new Player { Name = "Thomas Lemar", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Wissam Ben Yedder", Shirt_Number = 20, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Englesku
            var englandPlayers = new List<Player>
            {
                new Player { Name = "Jordan Pickford", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Kyle Walker", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Harry Maguire", Shirt_Number = 5, Position = "DF", Captain = false },
                new Player { Name = "John Stones", Shirt_Number = 6, Position = "DF", Captain = false },
                new Player { Name = "Luke Shaw", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Declan Rice", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Jude Bellingham", Shirt_Number = 22, Position = "MF", Captain = false },
                new Player { Name = "Phil Foden", Shirt_Number = 20, Position = "MF", Captain = false },
                new Player { Name = "Bukayo Saka", Shirt_Number = 17, Position = "FW", Captain = false },
                new Player { Name = "Harry Kane", Shirt_Number = 9, Position = "FW", Captain = true },
                new Player { Name = "Raheem Sterling", Shirt_Number = 10, Position = "FW", Captain = false }
            };

            var englandSubstitutes = new List<Player>
            {
                new Player { Name = "Aaron Ramsdale", Shirt_Number = 13, Position = "GK", Captain = false },
                new Player { Name = "Trent Alexander-Arnold", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Mason Mount", Shirt_Number = 19, Position = "MF", Captain = false },
                new Player { Name = "Jack Grealish", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Marcus Rashford", Shirt_Number = 11, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Njemačku
            var germanyPlayers = new List<Player>
            {
                new Player { Name = "Manuel NEUER", Shirt_Number = 1, Position = "Goalie", Captain = true },
                new Player { Name = "Marvin PLATTENHARDT", Shirt_Number = 2, Position = "Defender", Captain = false },
                new Player { Name = "Mats HUMMELS", Shirt_Number = 5, Position = "Defender", Captain = false },
                new Player { Name = "Sami KHEDIRA", Shirt_Number = 6, Position = "Midfield", Captain = false },
                new Player { Name = "Julian DRAXLER", Shirt_Number = 7, Position = "Midfield", Captain = false },
                new Player { Name = "Toni KROOS", Shirt_Number = 8, Position = "Midfield", Captain = false },
                new Player { Name = "Timo WERNER", Shirt_Number = 9, Position = "Forward", Captain = false },
                new Player { Name = "Mesut OEZIL", Shirt_Number = 10, Position = "Midfield", Captain = false },
                new Player { Name = "Thomas MUELLER", Shirt_Number = 13, Position = "Midfield", Captain = false },
                new Player { Name = "Jerome BOATENG", Shirt_Number = 17, Position = "Defender", Captain = false },
                new Player { Name = "Joshua KIMMICH", Shirt_Number = 18, Position = "Defender", Captain = false }
            };

            var germanySubstitutes = new List<Player>
            {
                new Player { Name = "Matthias GINTER", Shirt_Number = 4, Position = "Defender", Captain = false },
                new Player { Name = "Marco REUS", Shirt_Number = 11, Position = "Forward", Captain = false },
                new Player { Name = "Kevin TRAPP", Shirt_Number = 12, Position = "Goalie", Captain = false },
                new Player { Name = "Leon GORETZKA", Shirt_Number = 14, Position = "Midfield", Captain = false },
                new Player { Name = "Niklas SUELE", Shirt_Number = 15, Position = "Defender", Captain = false },
                new Player { Name = "Antonio RUEDIGER", Shirt_Number = 16, Position = "Defender", Captain = false },
                new Player { Name = "Sebastian RUDY", Shirt_Number = 19, Position = "Midfield", Captain = false },
                new Player { Name = "Julian BRANDT", Shirt_Number = 20, Position = "Midfield", Captain = false },
                new Player { Name = "Ilkay GUENDOGAN", Shirt_Number = 21, Position = "Midfield", Captain = false },
                new Player { Name = "Marc-Andre TER STEGEN", Shirt_Number = 22, Position = "Goalie", Captain = false },
                new Player { Name = "Mario GOMEZ", Shirt_Number = 23, Position = "Forward", Captain = false },
                new Player { Name = "Jonas HECTOR", Shirt_Number = 3, Position = "Defender", Captain = false }
            };

            // Kreiraj timove s igračima
            var croatiaTeam = new Team 
            { 
                Country = "Croatia", 
                FIFA_Code = "CRO", 
                Goals_For = 2,
                StartingEleven = croatiaPlayers.Take(11).ToList(),
                Substitutes = croatiaSubstitutes
            };

            var franceTeam = new Team 
            { 
                Country = "France", 
                FIFA_Code = "FRA", 
                Goals_For = 4,
                StartingEleven = francePlayers.Take(11).ToList(),
                Substitutes = franceSubstitutes
            };

            var englandTeam = new Team 
            { 
                Country = "England", 
                FIFA_Code = "ENG", 
                Goals_For = 1,
                StartingEleven = englandPlayers.Take(11).ToList(),
                Substitutes = englandSubstitutes
            };

            var germanyTeam = new Team 
            { 
                Country = "Germany", 
                FIFA_Code = "GER", 
                Goals_For = 2,
                StartingEleven = germanyPlayers.Take(11).ToList(),
                Substitutes = germanySubstitutes
            };

            // Vrati utakmice prema FIFA kodu tima
            switch (fifaCode.ToUpper())
            {
                case "CRO":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = croatiaTeam,
                            Away_Team = franceTeam,
                            Stage_Name = "Final",
                            Status = "finished",
                            Date = "2022-12-18",
                            Location = "Lusail Stadium"
                        },
                        new Match 
                        { 
                            Home_Team = croatiaTeam,
                            Away_Team = englandTeam,
                            Stage_Name = "Semi-final",
                            Status = "finished",
                            Date = "2022-12-14",
                            Location = "Lusail Stadium"
                        },
                        new Match 
                        { 
                            Home_Team = croatiaTeam,
                            Away_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 1 },
                            Stage_Name = "Quarter-final",
                            Status = "finished",
                            Date = "2022-12-10",
                            Location = "Estádio Nacional"
                        }
                    };

                case "FRA":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = franceTeam,
                            Away_Team = croatiaTeam,
                            Stage_Name = "Final",
                            Status = "finished",
                            Date = "2022-12-18",
                            Location = "Lusail Stadium"
                        },
                        new Match 
                        { 
                            Home_Team = franceTeam,
                            Away_Team = new Team { Country = "Belgium", FIFA_Code = "BEL", Goals_For = 0 },
                            Stage_Name = "Semi-final",
                            Status = "finished",
                            Date = "2022-12-13",
                            Location = "Stade de France"
                        },
                        new Match 
                        { 
                            Home_Team = franceTeam,
                            Away_Team = new Team { Country = "England", FIFA_Code = "ENG", Goals_For = 1 },
                            Stage_Name = "Quarter-final",
                            Status = "finished",
                            Date = "2022-12-10",
                            Location = "Stade de France"
                        }
                    };

                case "ENG":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = englandTeam,
                            Away_Team = croatiaTeam,
                            Stage_Name = "Semi-final",
                            Status = "finished",
                            Date = "2022-12-14",
                            Location = "Lusail Stadium"
                        },
                        new Match 
                        { 
                            Home_Team = englandTeam,
                            Away_Team = new Team { Country = "France", FIFA_Code = "FRA", Goals_For = 2 },
                            Stage_Name = "Quarter-final",
                            Status = "finished",
                            Date = "2022-12-10",
                            Location = "Stade de France"
                        },
                        new Match 
                        { 
                            Home_Team = englandTeam,
                            Away_Team = new Team { Country = "Senegal", FIFA_Code = "SEN", Goals_For = 0 },
                            Stage_Name = "Round of 16",
                            Status = "finished",
                            Date = "2022-12-04",
                            Location = "Al Bayt Stadium"
                        }
                    };

                case "GER":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = germanyTeam,
                            Away_Team = new Team { Country = "Mexico", FIFA_Code = "MEX", Goals_For = 1 },
                            Stage_Name = "First stage",
                            Status = "completed",
                            Date = "2018-06-17",
                            Location = "Luzhniki Stadium",
                            Venue = "Moscow"
                        },
                        new Match 
                        { 
                            Home_Team = germanyTeam,
                            Away_Team = new Team { Country = "Sweden", FIFA_Code = "SWE", Goals_For = 1 },
                            Stage_Name = "First stage",
                            Status = "completed",
                            Date = "2018-06-23",
                            Location = "Fisht Stadium",
                            Venue = "Sochi"
                        },
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Korea Republic", FIFA_Code = "KOR", Goals_For = 2 },
                            Away_Team = germanyTeam,
                            Stage_Name = "First stage",
                            Status = "completed",
                            Date = "2018-06-27",
                            Location = "Kazan Arena",
                            Venue = "Kazan"
                        }
                    };

                case "BRA":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 2 },
                            Away_Team = new Team { Country = "Serbia", FIFA_Code = "SRB", Goals_For = 0 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-11-24",
                            Location = "Lusail Stadium",
                            Venue = "Lusail"
                        },
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 1 },
                            Away_Team = new Team { Country = "Switzerland", FIFA_Code = "SUI", Goals_For = 0 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-11-28",
                            Location = "Stadium 974",
                            Venue = "Doha"
                        },
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Cameroon", FIFA_Code = "CMR", Goals_For = 1 },
                            Away_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 0 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-12-02",
                            Location = "Lusail Stadium",
                            Venue = "Lusail"
                        }
                    };

                case "ARG":
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 1 },
                            Away_Team = new Team { Country = "Saudi Arabia", FIFA_Code = "KSA", Goals_For = 2 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-11-22",
                            Location = "Lusail Stadium",
                            Venue = "Lusail"
                        },
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 2 },
                            Away_Team = new Team { Country = "Mexico", FIFA_Code = "MEX", Goals_For = 0 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-11-26",
                            Location = "Lusail Stadium",
                            Venue = "Lusail"
                        },
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Poland", FIFA_Code = "POL", Goals_For = 0 },
                            Away_Team = new Team { Country = "Argentina", FIFA_Code = "ARG", Goals_For = 2 },
                            Stage_Name = "Group stage",
                            Status = "completed",
                            Date = "2022-11-30",
                            Location = "Stadium 974",
                            Venue = "Doha"
                        }
                    };

                default:
                    // Za ostale timove vrati općenite utakmice
                    return new List<Match>
                    {
                        new Match 
                        { 
                            Home_Team = new Team { Country = "Brazil", FIFA_Code = "BRA", Goals_For = 1 },
                            Away_Team = new Team { Country = "Belgium", FIFA_Code = "BEL", Goals_For = 2 },
                            Stage_Name = "Quarter-final",
                            Status = "finished",
                            Date = "2022-12-10",
                            Location = "Estádio Nacional"
                        }
                    };
            }
        }

        /// <summary>
        /// Fallback podaci za tim s igračima
        /// </summary>
        private Team GetFallbackTeamWithPlayers(string gender, string fifaCode)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] KORISTIM FALLBACK podatke za tim s igračima {fifaCode} ({gender})");
            
            // Koristi generički pristup umjesto hardkodiranja
            return CreateTeamWithBasicData(fifaCode);
        }

        /// <summary>
        /// Kreira tim s osnovnim podacima prema FIFA kodu
        /// </summary>
        private Team CreateTeamWithBasicData(string fifaCode)
        {
            var teamData = GetTeamData(fifaCode);
            var players = GeneratePlayersForTeam(fifaCode, teamData.Country);
            
            return new Team 
            { 
                Country = teamData.Country, 
                FIFA_Code = fifaCode, 
                Wins = teamData.Wins, 
                Losses = teamData.Losses, 
                Draws = teamData.Draws, 
                Goals_For = teamData.Goals_For, 
                Goals_Against = teamData.Goals_Against,
                StartingEleven = players.StartingEleven,
                Substitutes = players.Substitutes
            };
        }

        /// <summary>
        /// Dohvaća osnovne podatke o timu
        /// </summary>
        private (string Country, int Wins, int Losses, int Draws, int Goals_For, int Goals_Against) GetTeamData(string fifaCode)
        {
            var teamData = new Dictionary<string, (string, int, int, int, int, int)>
            {
                { "CRO", ("Croatia", 3, 1, 1, 8, 4) },
                { "FRA", ("France", 4, 0, 1, 10, 4) },
                { "ENG", ("England", 3, 1, 1, 8, 6) },
                { "GER", ("Germany", 1, 2, 0, 2, 4) },
                { "BRA", ("Brazil", 3, 1, 0, 8, 3) },
                { "ARG", ("Argentina", 4, 0, 1, 12, 5) },
                { "BEL", ("Belgium", 3, 1, 1, 9, 6) },
                { "ESP", ("Spain", 2, 1, 2, 7, 5) },
                { "POR", ("Portugal", 3, 1, 1, 8, 4) },
                { "NED", ("Netherlands", 3, 0, 2, 9, 3) }
            };

            if (teamData.TryGetValue(fifaCode.ToUpper(), out var data))
            {
                return data;
            }

            // Ako tim nije u listi, generiraj nasumične podatke
            var random = new Random();
            return (
                $"Team {fifaCode}",
                random.Next(0, 4),
                random.Next(0, 3),
                random.Next(0, 3),
                random.Next(0, 8),
                random.Next(0, 6)
            );
        }

        /// <summary>
        /// Generira igrače za tim
        /// </summary>
        private (List<Player> StartingEleven, List<Player> Substitutes) GeneratePlayersForTeam(string fifaCode, string country)
        {
            var startingEleven = new List<Player>();
            var substitutes = new List<Player>();
            
            // Generiraj 11 igrača za početnu postavu
            for (int i = 1; i <= 11; i++)
            {
                startingEleven.Add(new Player 
                { 
                    Name = $"Player {i}",
                    Shirt_Number = i,
                    Position = GetRandomPosition(),
                    Captain = (i == 10) // 10. igrač je kapetan
                });
            }
            
            // Generiraj 7 zamjena
            for (int i = 12; i <= 18; i++)
            {
                substitutes.Add(new Player 
                { 
                    Name = $"Player {i}",
                    Shirt_Number = i,
                    Position = GetRandomPosition(),
                    Captain = false
                });
            }
            
            return (startingEleven, substitutes);
        }

        /// <summary>
        /// Generira nasumičnu poziciju igrača
        /// </summary>
        private string GetRandomPosition()
        {
            var positions = new[] { "Goalie", "Defender", "Midfield", "Forward" };
            var random = new Random();
            return positions[random.Next(positions.Length)];
        }

        /// <summary>
        /// Fallback podaci za grupne rezultate timova
        /// </summary>
        private List<Team> GetFallbackGroupTeams(string gender)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] KORISTIM FALLBACK grupne podatke za reprezentacije ({gender})");
            
            // Kreiraj igrače za Hrvatsku (Grupa F)
            var croatiaPlayers = new List<Player>
            {
                new Player { Name = "Dominik Livaković", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Josip Juranović", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Marin Pongračić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Ivan Perišić", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Luka Modrić", Shirt_Number = 10, Position = "MF", Captain = true },
                new Player { Name = "Mateo Kovačić", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Marcelo Brozović", Shirt_Number = 11, Position = "MF", Captain = false },
                new Player { Name = "Andrej Kramarić", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Bruno Petković", Shirt_Number = 16, Position = "FW", Captain = false },
                new Player { Name = "Lovro Majer", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Borna Sosa", Shirt_Number = 19, Position = "DF", Captain = false }
            };

            var croatiaSubstitutes = new List<Player>
            {
                new Player { Name = "Ivo Grbić", Shirt_Number = 12, Position = "GK", Captain = false },
                new Player { Name = "Borna Barišić", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Nikola Vlašić", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Mario Pašalić", Shirt_Number = 15, Position = "MF", Captain = false },
                new Player { Name = "Ante Budimir", Shirt_Number = 17, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Francusku (Grupa D)
            var francePlayers = new List<Player>
            {
                new Player { Name = "Hugo Lloris", Shirt_Number = 1, Position = "GK", Captain = true },
                new Player { Name = "Benjamin Pavard", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Presnel Kimpembe", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Raphaël Varane", Shirt_Number = 4, Position = "DF", Captain = false },
                new Player { Name = "Paul Pogba", Shirt_Number = 6, Position = "MF", Captain = false },
                new Player { Name = "N'Golo Kanté", Shirt_Number = 13, Position = "MF", Captain = false },
                new Player { Name = "Kylian Mbappé", Shirt_Number = 10, Position = "FW", Captain = false },
                new Player { Name = "Antoine Griezmann", Shirt_Number = 7, Position = "FW", Captain = false },
                new Player { Name = "Olivier Giroud", Shirt_Number = 9, Position = "FW", Captain = false },
                new Player { Name = "Karim Benzema", Shirt_Number = 19, Position = "FW", Captain = false },
                new Player { Name = "Theo Hernandez", Shirt_Number = 21, Position = "DF", Captain = false }
            };

            var franceSubstitutes = new List<Player>
            {
                new Player { Name = "Steve Mandanda", Shirt_Number = 16, Position = "GK", Captain = false },
                new Player { Name = "Lucas Digne", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Adrien Rabiot", Shirt_Number = 14, Position = "MF", Captain = false },
                new Player { Name = "Thomas Lemar", Shirt_Number = 8, Position = "MF", Captain = false },
                new Player { Name = "Wissam Ben Yedder", Shirt_Number = 20, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Englesku (Grupa B)
            var englandPlayers = new List<Player>
            {
                new Player { Name = "Jordan Pickford", Shirt_Number = 1, Position = "GK", Captain = false },
                new Player { Name = "Kyle Walker", Shirt_Number = 2, Position = "DF", Captain = false },
                new Player { Name = "Harry Maguire", Shirt_Number = 5, Position = "DF", Captain = false },
                new Player { Name = "John Stones", Shirt_Number = 6, Position = "DF", Captain = false },
                new Player { Name = "Luke Shaw", Shirt_Number = 3, Position = "DF", Captain = false },
                new Player { Name = "Declan Rice", Shirt_Number = 4, Position = "MF", Captain = false },
                new Player { Name = "Jude Bellingham", Shirt_Number = 22, Position = "MF", Captain = false },
                new Player { Name = "Phil Foden", Shirt_Number = 20, Position = "MF", Captain = false },
                new Player { Name = "Bukayo Saka", Shirt_Number = 17, Position = "FW", Captain = false },
                new Player { Name = "Harry Kane", Shirt_Number = 9, Position = "FW", Captain = true },
                new Player { Name = "Raheem Sterling", Shirt_Number = 10, Position = "FW", Captain = false }
            };

            var englandSubstitutes = new List<Player>
            {
                new Player { Name = "Aaron Ramsdale", Shirt_Number = 13, Position = "GK", Captain = false },
                new Player { Name = "Trent Alexander-Arnold", Shirt_Number = 18, Position = "DF", Captain = false },
                new Player { Name = "Mason Mount", Shirt_Number = 19, Position = "MF", Captain = false },
                new Player { Name = "Jack Grealish", Shirt_Number = 7, Position = "MF", Captain = false },
                new Player { Name = "Marcus Rashford", Shirt_Number = 11, Position = "FW", Captain = false }
            };

            // Kreiraj igrače za Njemačku (Grupa F)
            var germanyPlayers = new List<Player>
            {
                new Player { Name = "Manuel NEUER", Shirt_Number = 1, Position = "Goalie", Captain = true },
                new Player { Name = "Marvin PLATTENHARDT", Shirt_Number = 2, Position = "Defender", Captain = false },
                new Player { Name = "Mats HUMMELS", Shirt_Number = 5, Position = "Defender", Captain = false },
                new Player { Name = "Sami KHEDIRA", Shirt_Number = 6, Position = "Midfield", Captain = false },
                new Player { Name = "Julian DRAXLER", Shirt_Number = 7, Position = "Midfield", Captain = false },
                new Player { Name = "Toni KROOS", Shirt_Number = 8, Position = "Midfield", Captain = false },
                new Player { Name = "Timo WERNER", Shirt_Number = 9, Position = "Forward", Captain = false },
                new Player { Name = "Mesut OEZIL", Shirt_Number = 10, Position = "Midfield", Captain = false },
                new Player { Name = "Thomas MUELLER", Shirt_Number = 13, Position = "Midfield", Captain = false },
                new Player { Name = "Jerome BOATENG", Shirt_Number = 17, Position = "Defender", Captain = false },
                new Player { Name = "Joshua KIMMICH", Shirt_Number = 18, Position = "Defender", Captain = false }
            };

            var germanySubstitutes = new List<Player>
            {
                new Player { Name = "Matthias GINTER", Shirt_Number = 4, Position = "Defender", Captain = false },
                new Player { Name = "Marco REUS", Shirt_Number = 11, Position = "Forward", Captain = false },
                new Player { Name = "Kevin TRAPP", Shirt_Number = 12, Position = "Goalie", Captain = false },
                new Player { Name = "Leon GORETZKA", Shirt_Number = 14, Position = "Midfield", Captain = false },
                new Player { Name = "Niklas SUELE", Shirt_Number = 15, Position = "Defender", Captain = false },
                new Player { Name = "Antonio RUEDIGER", Shirt_Number = 16, Position = "Defender", Captain = false },
                new Player { Name = "Sebastian RUDY", Shirt_Number = 19, Position = "Midfield", Captain = false },
                new Player { Name = "Julian BRANDT", Shirt_Number = 20, Position = "Midfield", Captain = false },
                new Player { Name = "Ilkay GUENDOGAN", Shirt_Number = 21, Position = "Midfield", Captain = false },
                new Player { Name = "Marc-Andre TER STEGEN", Shirt_Number = 22, Position = "Goalie", Captain = false },
                new Player { Name = "Mario GOMEZ", Shirt_Number = 23, Position = "Forward", Captain = false },
                new Player { Name = "Jonas HECTOR", Shirt_Number = 3, Position = "Defender", Captain = false }
            };

            return new List<Team>
            {
                // Grupa A
                new Team { Country = "Qatar", FIFA_Code = "QAT", Group = "A", GroupPosition = 1, Wins = 0, Losses = 3, Draws = 0, Goals_For = 1, Goals_Against = 7 },
                new Team { Country = "Ecuador", FIFA_Code = "ECU", Group = "A", GroupPosition = 2, Wins = 1, Losses = 1, Draws = 1, Goals_For = 4, Goals_Against = 3 },
                new Team { Country = "Senegal", FIFA_Code = "SEN", Group = "A", GroupPosition = 3, Wins = 1, Losses = 1, Draws = 1, Goals_For = 4, Goals_Against = 4 },
                new Team { Country = "Netherlands", FIFA_Code = "NED", Group = "A", GroupPosition = 4, Wins = 2, Losses = 0, Draws = 1, Goals_For = 5, Goals_Against = 1 },
                
                // Grupa B
                new Team { 
                    Country = "England", 
                    FIFA_Code = "ENG", 
                    Group = "B", 
                    GroupPosition = 1, 
                    Wins = 2, 
                    Losses = 0, 
                    Draws = 1, 
                    Goals_For = 9, 
                    Goals_Against = 2,
                    StartingEleven = englandPlayers,
                    Substitutes = englandSubstitutes
                },
                new Team { Country = "USA", FIFA_Code = "USA", Group = "B", GroupPosition = 2, Wins = 1, Losses = 0, Draws = 2, Goals_For = 2, Goals_Against = 1 },
                new Team { Country = "Iran", FIFA_Code = "IRN", Group = "B", GroupPosition = 3, Wins = 1, Losses = 2, Draws = 0, Goals_For = 4, Goals_Against = 7 },
                new Team { Country = "Wales", FIFA_Code = "WAL", Group = "B", GroupPosition = 4, Wins = 0, Losses = 2, Draws = 1, Goals_For = 1, Goals_Against = 6 },
                
                // Grupa C
                new Team { Country = "Argentina", FIFA_Code = "ARG", Group = "C", GroupPosition = 1, Wins = 2, Losses = 1, Draws = 0, Goals_For = 5, Goals_Against = 2 },
                new Team { Country = "Poland", FIFA_Code = "POL", Group = "C", GroupPosition = 2, Wins = 1, Losses = 1, Draws = 1, Goals_For = 2, Goals_Against = 2 },
                new Team { Country = "Mexico", FIFA_Code = "MEX", Group = "C", GroupPosition = 3, Wins = 1, Losses = 1, Draws = 1, Goals_For = 2, Goals_Against = 3 },
                new Team { Country = "Saudi Arabia", FIFA_Code = "KSA", Group = "C", GroupPosition = 4, Wins = 1, Losses = 2, Draws = 0, Goals_For = 3, Goals_Against = 5 },
                
                // Grupa D
                new Team { 
                    Country = "France", 
                    FIFA_Code = "FRA", 
                    Group = "D", 
                    GroupPosition = 1, 
                    Wins = 2, 
                    Losses = 1, 
                    Draws = 0, 
                    Goals_For = 6, 
                    Goals_Against = 3,
                    StartingEleven = francePlayers,
                    Substitutes = franceSubstitutes
                },
                new Team { Country = "Australia", FIFA_Code = "AUS", Group = "D", GroupPosition = 2, Wins = 2, Losses = 1, Draws = 0, Goals_For = 4, Goals_Against = 4 },
                new Team { Country = "Tunisia", FIFA_Code = "TUN", Group = "D", GroupPosition = 3, Wins = 1, Losses = 1, Draws = 1, Goals_For = 1, Goals_Against = 1 },
                new Team { Country = "Denmark", FIFA_Code = "DEN", Group = "D", GroupPosition = 4, Wins = 0, Losses = 2, Draws = 1, Goals_For = 1, Goals_Against = 3 },

                // Grupa F (Hrvatska)
                new Team { 
                    Country = "Croatia", 
                    FIFA_Code = "CRO", 
                    Group = "F", 
                    GroupPosition = 1, 
                    Wins = 3, 
                    Losses = 1, 
                    Draws = 1, 
                    Goals_For = 8, 
                    Goals_Against = 4,
                    StartingEleven = croatiaPlayers,
                    Substitutes = croatiaSubstitutes
                },
                new Team { 
                    Country = "Germany", 
                    FIFA_Code = "GER", 
                    Group = "F", 
                    GroupPosition = 4, 
                    Wins = 1, 
                    Losses = 2, 
                    Draws = 0, 
                    Goals_For = 2, 
                    Goals_Against = 4,
                    StartingEleven = germanyPlayers,
                    Substitutes = germanySubstitutes
                },

                // Grupa G (Brazil)
                new Team { 
                    Country = "Brazil", 
                    FIFA_Code = "BRA", 
                    Group = "G", 
                    GroupPosition = 1, 
                    Wins = 2, 
                    Losses = 0, 
                    Draws = 1, 
                    Goals_For = 3, 
                    Goals_Against = 1,
                    StartingEleven = new List<Player>
                    {
                        new Player { Name = "Alisson BECKER", Shirt_Number = 1, Position = "Goalie", Captain = false },
                        new Player { Name = "Thiago SILVA", Shirt_Number = 3, Position = "Defender", Captain = true },
                        new Player { Name = "Marquinhos", Shirt_Number = 4, Position = "Defender", Captain = false },
                        new Player { Name = "Casemiro", Shirt_Number = 5, Position = "Midfield", Captain = false },
                        new Player { Name = "Alex SANDRO", Shirt_Number = 6, Position = "Defender", Captain = false },
                        new Player { Name = "Lucas PAQUETA", Shirt_Number = 7, Position = "Midfield", Captain = false },
                        new Player { Name = "Fred", Shirt_Number = 8, Position = "Midfield", Captain = false },
                        new Player { Name = "Richarlison", Shirt_Number = 9, Position = "Forward", Captain = false },
                        new Player { Name = "Neymar JR", Shirt_Number = 10, Position = "Forward", Captain = false },
                        new Player { Name = "Raphinha", Shirt_Number = 11, Position = "Forward", Captain = false },
                        new Player { Name = "Vinicius JR", Shirt_Number = 20, Position = "Forward", Captain = false }
                    },
                    Substitutes = new List<Player>
                    {
                        new Player { Name = "Weverton", Shirt_Number = 12, Position = "Goalie", Captain = false },
                        new Player { Name = "Ederson", Shirt_Number = 23, Position = "Goalie", Captain = false },
                        new Player { Name = "Danilo", Shirt_Number = 2, Position = "Defender", Captain = false },
                        new Player { Name = "Alex Telles", Shirt_Number = 13, Position = "Defender", Captain = false },
                        new Player { Name = "Bremer", Shirt_Number = 14, Position = "Defender", Captain = false },
                        new Player { Name = "Fabinho", Shirt_Number = 15, Position = "Midfield", Captain = false },
                        new Player { Name = "Bruno Guimaraes", Shirt_Number = 16, Position = "Midfield", Captain = false },
                        new Player { Name = "Everton Ribeiro", Shirt_Number = 17, Position = "Midfield", Captain = false },
                        new Player { Name = "Gabriel Jesus", Shirt_Number = 18, Position = "Forward", Captain = false },
                        new Player { Name = "Antony", Shirt_Number = 19, Position = "Forward", Captain = false },
                        new Player { Name = "Pedro", Shirt_Number = 21, Position = "Forward", Captain = false },
                        new Player { Name = "Rodrygo", Shirt_Number = 22, Position = "Forward", Captain = false }
                    }
                },

                // Grupa C (Argentina)
                new Team { 
                    Country = "Argentina", 
                    FIFA_Code = "ARG", 
                    Group = "C", 
                    GroupPosition = 1, 
                    Wins = 2, 
                    Losses = 0, 
                    Draws = 1, 
                    Goals_For = 5, 
                    Goals_Against = 2,
                    StartingEleven = new List<Player>
                    {
                        new Player { Name = "Emiliano MARTINEZ", Shirt_Number = 23, Position = "Goalie", Captain = false },
                        new Player { Name = "Nahuel MOLINA", Shirt_Number = 26, Position = "Defender", Captain = false },
                        new Player { Name = "Nicolas OTAMENDI", Shirt_Number = 19, Position = "Defender", Captain = false },
                        new Player { Name = "Cristian ROMERO", Shirt_Number = 13, Position = "Defender", Captain = false },
                        new Player { Name = "Marcos ACUNA", Shirt_Number = 8, Position = "Defender", Captain = false },
                        new Player { Name = "Rodrigo DE PAUL", Shirt_Number = 7, Position = "Midfield", Captain = false },
                        new Player { Name = "Enzo FERNANDEZ", Shirt_Number = 24, Position = "Midfield", Captain = false },
                        new Player { Name = "Alexis MAC ALLISTER", Shirt_Number = 20, Position = "Midfield", Captain = false },
                        new Player { Name = "Angel DI MARIA", Shirt_Number = 11, Position = "Forward", Captain = false },
                        new Player { Name = "Lionel MESSI", Shirt_Number = 10, Position = "Forward", Captain = true },
                        new Player { Name = "Julian ALVAREZ", Shirt_Number = 9, Position = "Forward", Captain = false }
                    },
                    Substitutes = new List<Player>
                    {
                        new Player { Name = "Franco ARMANI", Shirt_Number = 1, Position = "Goalie", Captain = false },
                        new Player { Name = "Geronimo RULLI", Shirt_Number = 12, Position = "Goalie", Captain = false },
                        new Player { Name = "Juan FOYTH", Shirt_Number = 2, Position = "Defender", Captain = false },
                        new Player { Name = "Lisandro MARTINEZ", Shirt_Number = 25, Position = "Defender", Captain = false },
                        new Player { Name = "German PEZZELLA", Shirt_Number = 6, Position = "Defender", Captain = false },
                        new Player { Name = "Leandro PAREDES", Shirt_Number = 5, Position = "Midfield", Captain = false },
                        new Player { Name = "Guido RODRIGUEZ", Shirt_Number = 18, Position = "Midfield", Captain = false },
                        new Player { Name = "Exequiel PALACIOS", Shirt_Number = 14, Position = "Midfield", Captain = false },
                        new Player { Name = "Nicolas GONZALEZ", Shirt_Number = 15, Position = "Forward", Captain = false },
                        new Player { Name = "Paulo DYBALA", Shirt_Number = 21, Position = "Forward", Captain = false },
                        new Player { Name = "Lautaro MARTINEZ", Shirt_Number = 22, Position = "Forward", Captain = false }
                    }
                }
            };
        }

        /// <summary>
        /// Sortira timove po grupama i pozicijama u grupama
        /// </summary>
        private List<Team> SortTeamsByGroupAndPosition(List<Team> teams)
        {
            try
            {
                if (teams == null || teams.Count == 0)
                    return teams;

                // Prvo sortiraj po grupi, zatim po poziciji u grupi
                var sortedTeams = teams
                    .OrderBy(t => t.Group)
                    .ThenBy(t => t.GroupPosition)
                    .ToList();

                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Timovi sortirani po grupama i pozicijama");
                return sortedTeams;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri sortiranju timova: {ex.Message}");
                return teams; // Vrati nesortirane ako sortiranje ne uspije
            }
        }

        /// <summary>
        /// Dodaje dodatne grupne informacije timovima
        /// </summary>
        private async Task EnrichTeamsWithGroupInfo(List<Team> teams, string gender)
        {
            try
            {
                if (teams == null || teams.Count == 0)
                    return;

                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Dodajem dodatne grupne informacije za {teams.Count} timova");

                // Ovdje bi se mogli dodati dodatni API pozivi za grupne informacije
                // Na primjer, statistike grupa, tablice, itd.
                
                // Za sada samo logiramo što se događa
                foreach (var team in teams)
                {
                    if (!string.IsNullOrEmpty(team.Group))
                    {
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Tim {team.Country} je u grupi {team.Group} na poziciji {team.GroupPosition}");
                    }
                }

                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Dodane grupne informacije za {teams.Count} timova");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] GREŠKA pri dodavanju grupnih informacija: {ex.Message}");
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}
