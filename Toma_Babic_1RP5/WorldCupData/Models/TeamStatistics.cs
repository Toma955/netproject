using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace WorldCupData.Models
{
    public class TeamStatistics : INotifyPropertyChanged
    {
        private string _country;
        private int _attemptsOnGoal;
        private int _onTarget;
        private int _offTarget;
        private int _blocked;
        private int _woodwork;
        private int _corners;
        private int _offsides;
        private int _ballPossession;
        private int _passAccuracy;
        private int _numPasses;
        private int _passesCompleted;
        private int _distanceCovered;
        private int _ballsRecovered;
        private int _tackles;
        private int _clearances;
        private int _yellowCards;
        private int _redCards;
        private int _foulsCommitted;
        private string _tactics;
        private List<Player> _startingEleven;
        private List<Player> _substitutes;

        public TeamStatistics()
        {
            StartingEleven = new List<Player>();
            Substitutes = new List<Player>();
        }

        public string Country
        {
            get => _country;
            set
            {
                if (_country != value)
                {
                    _country = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("attempts_on_goal")]
        public int Attempts_On_Goal
        {
            get => _attemptsOnGoal;
            set
            {
                if (_attemptsOnGoal != value)
                {
                    _attemptsOnGoal = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("on_target")]
        public int On_Target
        {
            get => _onTarget;
            set
            {
                if (_onTarget != value)
                {
                    _onTarget = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("off_target")]
        public int Off_Target
        {
            get => _offTarget;
            set
            {
                if (_offTarget != value)
                {
                    _offTarget = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("blocked")]
        public int Blocked
        {
            get => _blocked;
            set
            {
                if (_blocked != value)
                {
                    _blocked = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("woodwork")]
        public int Woodwork
        {
            get => _woodwork;
            set
            {
                if (_woodwork != value)
                {
                    _woodwork = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("corners")]
        public int Corners
        {
            get => _corners;
            set
            {
                if (_corners != value)
                {
                    _corners = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("offsides")]
        public int Offsides
        {
            get => _offsides;
            set
            {
                if (_offsides != value)
                {
                    _offsides = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("ball_possession")]
        public int Ball_Possession
        {
            get => _ballPossession;
            set
            {
                if (_ballPossession != value)
                {
                    _ballPossession = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("pass_accuracy")]
        public int Pass_Accuracy
        {
            get => _passAccuracy;
            set
            {
                if (_passAccuracy != value)
                {
                    _passAccuracy = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("num_passes")]
        public int Num_Passes
        {
            get => _numPasses;
            set
            {
                if (_numPasses != value)
                {
                    _numPasses = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("passes_completed")]
        public int Passes_Completed
        {
            get => _passesCompleted;
            set
            {
                if (_passesCompleted != value)
                {
                    _passesCompleted = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("distance_covered")]
        public int Distance_Covered
        {
            get => _distanceCovered;
            set
            {
                if (_distanceCovered != value)
                {
                    _distanceCovered = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("balls_recovered")]
        public int Balls_Recovered
        {
            get => _ballsRecovered;
            set
            {
                if (_ballsRecovered != value)
                {
                    _ballsRecovered = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Tackles
        {
            get => _tackles;
            set
            {
                if (_tackles != value)
                {
                    _tackles = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Clearances
        {
            get => _clearances;
            set
            {
                if (_clearances != value)
                {
                    _clearances = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("yellow_cards")]
        public int Yellow_Cards
        {
            get => _yellowCards;
            set
            {
                if (_yellowCards != value)
                {
                    _yellowCards = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("red_cards")]
        public int Red_Cards
        {
            get => _redCards;
            set
            {
                if (_redCards != value)
                {
                    _redCards = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("fouls_committed")]
        public int Fouls_Committed
        {
            get => _foulsCommitted;
            set
            {
                if (_foulsCommitted != value)
                {
                    _foulsCommitted = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Tactics
        {
            get => _tactics;
            set
            {
                if (_tactics != value)
                {
                    _tactics = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("starting_eleven")]
        public List<Player> StartingEleven
        {
            get => _startingEleven;
            set
            {
                if (_startingEleven != value)
                {
                    _startingEleven = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonProperty("substitutes")]
        public List<Player> Substitutes
        {
            get => _substitutes;
            set
            {
                if (_substitutes != value)
                {
                    _substitutes = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{Country} - Starting: {StartingEleven?.Count ?? 0}, Substitutes: {Substitutes?.Count ?? 0}";
        }
    }
}
