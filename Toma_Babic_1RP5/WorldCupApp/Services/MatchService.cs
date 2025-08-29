using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorldCupData.Models;
using WorldCupData.Services;

namespace WorldCupApp.Services
{
    public class MatchService
    {
        private readonly WorldCupService _worldCupService;

        public MatchService()
        {
            _worldCupService = new WorldCupService();
        }

        public async Task<List<Team>> GetTeamsAsync(string gender)
        {
            return await _worldCupService.GetTeamsAsync(gender);
        }

        public async Task<List<Match>> GetMatchesAsync(string gender)
        {
            return await _worldCupService.GetMatchesAsync(gender);
        }

        public async Task<List<Team>> GetTeamsResultsAsync(string gender)
        {
            return await _worldCupService.GetTeamsResultsAsync(gender);
        }

        public async Task<List<Team>> GetTeamsGroupResultsAsync(string gender)
        {
            return await _worldCupService.GetTeamsGroupResultsAsync(gender);
        }

        public async Task<List<Match>> GetMatchesByCountryAsync(string gender, string fifaCode)
        {
            return await _worldCupService.GetMatchesByCountryAsync(gender, fifaCode);
        }

        // Nova metoda: Dohvati sve protivnike za određenu reprezentaciju
        public List<Team> GetOpponentsForTeam(List<Match> matches, string teamFifaCode)
        {
            if (matches == null || string.IsNullOrEmpty(teamFifaCode))
                return new List<Team>();

            // Debug: provjeri koliko utakmica ima
            var totalMatches = matches.Count;
            var matchesForTeam = matches
                .Where(m => m.Home_Team?.FIFA_Code == teamFifaCode || m.Away_Team?.FIFA_Code == teamFifaCode)
                .ToList();

            // Debug: provjeri koliko utakmica je pronađeno za tim
            var matchesCount = matchesForTeam.Count;

            // Debug: prikaži detalje o utakmicama
            var debugMatches = matchesForTeam.Take(3).Select(m => new
            {
                HomeTeam = m.Home_Team?.Country ?? "NULL",
                HomeFifa = m.Home_Team?.FIFA_Code ?? "NULL",
                AwayTeam = m.Away_Team?.Country ?? "NULL",
                AwayFifa = m.Away_Team?.FIFA_Code ?? "NULL",
                IsHomeTeam = m.Home_Team?.FIFA_Code == teamFifaCode,
                IsAwayTeam = m.Away_Team?.FIFA_Code == teamFifaCode
            }).ToList();

            var opponents = matchesForTeam
                .Select(m => m.Home_Team?.FIFA_Code == teamFifaCode ? m.Away_Team : m.Home_Team)
                .Where(t => t != null && t.FIFA_Code != null && t.FIFA_Code != teamFifaCode)
                .Distinct()
                .OrderBy(t => t.Country)
                .ToList();

            // Debug: provjeri koliko protivnika je pronađeno
            var opponentsCount = opponents.Count;

            return opponents.Where(t => t != null).Cast<Team>().ToList();
        }

        // Nova metoda: Pronađi utakmicu između dvije reprezentacije
        public Match? GetMatchBetweenTeams(List<Match> matches, string team1FifaCode, string team2FifaCode)
        {
            if (matches == null || string.IsNullOrEmpty(team1FifaCode) || string.IsNullOrEmpty(team2FifaCode))
                return null;

            return matches.FirstOrDefault(m =>
                (m.Home_Team?.FIFA_Code == team1FifaCode && m.Away_Team?.FIFA_Code == team2FifaCode) ||
                (m.Away_Team?.FIFA_Code == team1FifaCode && m.Home_Team?.FIFA_Code == team2FifaCode));
        }

        // Nova metoda: Dohvati sve utakmice za određenu reprezentaciju
        public List<Match> GetMatchesForTeam(List<Match> matches, string teamFifaCode)
        {
            if (matches == null || string.IsNullOrEmpty(teamFifaCode))
                return new List<Match>();

            return matches
                .Where(m => m.Home_Team?.FIFA_Code == teamFifaCode || m.Away_Team?.FIFA_Code == teamFifaCode)
                .OrderBy(m => m.Date)
                .ToList();
        }

        // Nova metoda: Filtriraj reprezentacije prema tekstu pretraživanja
        public List<Team> FilterTeamsByName(List<Team>? teams, string searchText)
        {
            if (teams == null || string.IsNullOrEmpty(searchText))
                return new List<Team>();

            string lowerSearchText = searchText.ToLower().Trim();
            
            return teams
                .Where(t => t.Country?.ToLower().Contains(lowerSearchText) == true || 
                           t.FIFA_Code?.ToLower().Contains(lowerSearchText) == true)
                .OrderBy(t => t.Country ?? "")
                .ToList();
        }
    }
}
