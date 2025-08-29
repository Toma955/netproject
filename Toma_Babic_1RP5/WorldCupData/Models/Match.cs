using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace WorldCupData.Models
{
    public class Match : INotifyPropertyChanged
    {
        private string _location;
        private Team _homeTeam;
        private Team _awayTeam;
        private int _attendance;
        private string _date;
        private string _stageName;
        private string _status;
        private string _winner;
        private string _venue;
        private string _datetime;
        private string _winnerCode;
        private TeamStatistics _homeTeamStatistics;
        private TeamStatistics _awayTeamStatistics;

        public string Location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("home_team")]
        public Team Home_Team
        {
            get => _homeTeam;
            set
            {
                if (_homeTeam != value)
                {
                    _homeTeam = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("away_team")]
        public Team Away_Team
        {
            get => _awayTeam;
            set
            {
                if (_awayTeam != value)
                {
                    _awayTeam = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Attendance
        {
            get => _attendance;
            set
            {
                if (_attendance != value)
                {
                    _attendance = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("stage_name")]
        public string Stage_Name
        {
            get => _stageName;
            set
            {
                if (_stageName != value)
                {
                    _stageName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Winner
        {
            get => _winner;
            set
            {
                if (_winner != value)
                {
                    _winner = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Venue
        {
            get => _venue;
            set
            {
                if (_venue != value)
                {
                    _venue = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Datetime
        {
            get => _datetime;
            set
            {
                if (_datetime != value)
                {
                    _datetime = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("winner_code")]
        public string Winner_Code
        {
            get => _winnerCode;
            set
            {
                if (_winnerCode != value)
                {
                    _winnerCode = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("home_team_statistics")]
        public TeamStatistics Home_Team_Statistics
        {
            get => _homeTeamStatistics;
            set
            {
                if (_homeTeamStatistics != value)
                {
                    _homeTeamStatistics = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("away_team_statistics")]
        public TeamStatistics Away_Team_Statistics
        {
            get => _awayTeamStatistics;
            set
            {
                if (_awayTeamStatistics != value)
                {
                    _awayTeamStatistics = value;
                    OnPropertyChanged();
                }
            }
        }

        // Computed properties
        public string MatchTitle => $"{Home_Team?.Country ?? "TBD"} vs {Away_Team?.Country ?? "TBD"}";
        public bool IsFinished => Status?.ToLower() == "finished";
        public bool IsLive => Status?.ToLower() == "live";

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{MatchTitle} - {Stage_Name}";
        }
    }
}
