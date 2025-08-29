using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using WorldCupData.Models;
using WorldCupData.Services;
using WorldCupData.DataAccess;

namespace WorldCupData
{
    public class WorldCupDataManager : IDisposable
    {
        private readonly WorldCupService _service;
        private readonly LocalStorageService _localStorage;
        private bool _disposed = false;

        public WorldCupDataManager()
        {
            _service = new WorldCupService();
            _localStorage = new LocalStorageService();
        }

        public async Task<List<Team>> GetTeamsAsync(string gender)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                var teams = await _service.GetTeamsAsync(gender);
                
                if (teams != null && teams.Count > 0)
                {
                    await _localStorage.SaveTeamsAsync(teams);
                    return teams;
                }
                else
                {
                    // Try to load from local storage if API fails
                    var localTeams = await _localStorage.LoadTeamsAsync();
                    if (localTeams.Count > 0)
                    {
                        return localTeams;
                    }
                }

                return teams ?? new List<Team>();
            }
            catch (Exception ex)
            {
                // Try to load from local storage as fallback
                try
                {
                    var localTeams = await _localStorage.LoadTeamsAsync();
                    if (localTeams.Count > 0)
                    {
                        return localTeams;
                    }
                }
                catch
                {
                    // If local storage also fails, return empty list
                }

                throw new InvalidOperationException($"Failed to get teams: {ex.Message}", ex);
            }
        }

        public async Task<List<Match>> GetMatchesAsync(string gender)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                return await _service.GetMatchesAsync(gender) ?? new List<Match>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get matches: {ex.Message}", ex);
            }
        }

        public async Task<List<Match>> GetMatchesByCountryAsync(string gender, string fifaCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                if (string.IsNullOrWhiteSpace(fifaCode))
                {
                    throw new ArgumentException("FIFA code parameter cannot be null or empty");
                }

                return await _service.GetMatchesByCountryAsync(gender, fifaCode) ?? new List<Match>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get matches by country: {ex.Message}", ex);
            }
        }

        public async Task<Team> GetTeamByFifaCodeAsync(string gender, string fifaCode)
        {
            try
            {
                var teams = await GetTeamsAsync(gender);
                return teams.FirstOrDefault(t => t.FIFA_Code == fifaCode);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get team by FIFA code: {ex.Message}", ex);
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
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                if (string.IsNullOrWhiteSpace(fifaCode))
                {
                    throw new ArgumentException("FIFA code parameter cannot be null or empty");
                }

                return await _service.GetTeamWithPlayersAsync(gender, fifaCode);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get team with players: {ex.Message}", ex);
            }
        }

        public async Task<List<Team>> GetTopTeamsAsync(string gender, int count = 10)
        {
            try
            {
                var teams = await GetTeamsAsync(gender);
                return teams.OrderByDescending(t => t.Points)
                           .ThenByDescending(t => t.GoalDifference)
                           .ThenByDescending(t => t.Goals_For)
                           .Take(count)
                           .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get top teams: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dohvaća grupne rezultate timova
        /// </summary>
        public async Task<List<Team>> GetTeamsGroupResultsAsync(string gender)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                return await _service.GetTeamsGroupResultsAsync(gender) ?? new List<Team>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get teams group results: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dohvaća detaljne grupne rezultate timova
        /// </summary>
        public async Task<List<Team>> GetTeamsGroupResultsDetailedAsync(string gender, bool includeGroupInfo = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                return await _service.GetTeamsGroupResultsDetailedAsync(gender, includeGroupInfo) ?? new List<Team>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get detailed teams group results: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dohvaća timove iz specifične grupe
        /// </summary>
        public async Task<List<Team>> GetTeamsByGroupAsync(string gender, string groupName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                if (string.IsNullOrWhiteSpace(groupName))
                {
                    throw new ArgumentException("Group name parameter cannot be null or empty");
                }

                return await _service.GetTeamsByGroupAsync(gender, groupName) ?? new List<Team>();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get teams by group: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Dohvaća sve dostupne grupe za odabrani spol
        /// </summary>
        public async Task<List<string>> GetAvailableGroupsAsync(string gender)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(gender))
                {
                    throw new ArgumentException("Gender parameter cannot be null or empty");
                }

                var teams = await GetTeamsGroupResultsAsync(gender);
                return teams.Where(t => !string.IsNullOrEmpty(t.Group))
                           .Select(t => t.Group)
                           .Distinct()
                           .OrderBy(g => g)
                           .ToList();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get available groups: {ex.Message}", ex);
            }
        }

        public async Task<bool> HasLocalDataAsync()
        {
            return await _localStorage.HasValidDataAsync();
        }

        public async Task ClearLocalDataAsync()
        {
            await _localStorage.ClearDataAsync();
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
                _service?.Dispose();
                _disposed = true;
            }
        }
    }
}
