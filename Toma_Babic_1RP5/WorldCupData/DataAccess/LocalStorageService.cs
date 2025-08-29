using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using WorldCupData.Models;

namespace WorldCupData.DataAccess
{
    public class LocalStorageService
    {
        private const string TeamsFilePath = "teams.json";
        private const string TeamsBackupPath = "teams_backup.json";
        private readonly JsonSerializerOptions _jsonOptions;

        public LocalStorageService()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task SaveTeamsAsync(List<Team> teams)
        {
            try
            {
                if (teams == null || teams.Count == 0)
                {
                    throw new ArgumentException("Teams list cannot be null or empty");
                }

                // Create backup of existing file if it exists
                if (File.Exists(TeamsFilePath))
                {
                    await CreateBackupAsync();
                }

                var json = JsonSerializer.Serialize(teams, _jsonOptions);
                await File.WriteAllTextAsync(TeamsFilePath, json);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save teams: {ex.Message}", ex);
            }
        }

        public async Task<List<Team>> LoadTeamsAsync()
        {
            try
            {
                if (!File.Exists(TeamsFilePath))
                {
                    return new List<Team>();
                }

                var json = await File.ReadAllTextAsync(TeamsFilePath);
                
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Team>();
                }

                var teams = JsonSerializer.Deserialize<List<Team>>(json, _jsonOptions);
                return teams ?? new List<Team>();
            }
            catch (JsonException ex)
            {
                // Try to restore from backup if main file is corrupted
                if (File.Exists(TeamsBackupPath))
                {
                    try
                    {
                        var backupJson = await File.ReadAllTextAsync(TeamsBackupPath);
                        var teams = JsonSerializer.Deserialize<List<Team>>(backupJson, _jsonOptions);
                        return teams ?? new List<Team>();
                    }
                    catch
                    {
                        // If backup also fails, return empty list
                        return new List<Team>();
                    }
                }
                
                throw new InvalidOperationException($"Failed to load teams: Invalid JSON format - {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load teams: {ex.Message}", ex);
            }
        }

        private async Task CreateBackupAsync()
        {
            try
            {
                if (File.Exists(TeamsFilePath))
                {
                    var content = await File.ReadAllTextAsync(TeamsFilePath);
                    await File.WriteAllTextAsync(TeamsBackupPath, content);
                }
            }
            catch (Exception ex)
            {
                // Log backup failure but don't throw - this is not critical
                Console.WriteLine($"Warning: Failed to create backup: {ex.Message}");
            }
        }

        public async Task<bool> HasValidDataAsync()
        {
            try
            {
                var teams = await LoadTeamsAsync();
                return teams != null && teams.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task ClearDataAsync()
        {
            try
            {
                if (File.Exists(TeamsFilePath))
                {
                    File.Delete(TeamsFilePath);
                }
                if (File.Exists(TeamsBackupPath))
                {
                    File.Delete(TeamsBackupPath);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to clear data: {ex.Message}", ex);
            }
        }
    }
}
