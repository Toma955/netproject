using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WorldCupData.Models
{
    public class Team : INotifyPropertyChanged
    {
        private string _country;
        private string _fifaCode;
        private int _wins;
        private int _losses;
        private int _draws;
        private int _goalsFor;
        private int _goalsAgainst;
        private List<Player> _startingEleven;
        private List<Player> _substitutes;
        private string _group;
        private int _groupPosition;

        public Team()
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

        public string FIFA_Code
        {
            get => _fifaCode;
            set
            {
                if (_fifaCode != value)
                {
                    _fifaCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Wins
        {
            get => _wins;
            set
            {
                if (_wins != value)
                {
                    _wins = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalMatches));
                    OnPropertyChanged(nameof(Points));
                }
            }
        }

        public int Losses
        {
            get => _losses;
            set
            {
                if (_losses != value)
                {
                    _losses = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalMatches));
                }
            }
        }

        public int Draws
        {
            get => _draws;
            set
            {
                if (_draws != value)
                {
                    _draws = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalMatches));
                    OnPropertyChanged(nameof(Points));
                }
            }
        }

        public int Goals_For
        {
            get => _goalsFor;
            set
            {
                if (_goalsFor != value)
                {
                    _goalsFor = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(GoalDifference));
                }
            }
        }

        public int Goals_Against
        {
            get => _goalsAgainst;
            set
            {
                if (_goalsAgainst != value)
                {
                    _goalsAgainst = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(GoalDifference));
                }
            }
        }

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

        public string Group
        {
            get => _group;
            set
            {
                if (_group != value)
                {
                    _group = value;
                    OnPropertyChanged();
                }
            }
        }

        public int GroupPosition
        {
            get => _groupPosition;
            set
            {
                if (_groupPosition != value)
                {
                    _groupPosition = value;
                    OnPropertyChanged();
                }
            }
        }

        // Computed properties
        public int TotalMatches => Wins + Losses + Draws;
        public int Points => (Wins * 3) + Draws;
        public int GoalDifference => Goals_For - Goals_Against;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{Country} ({FIFA_Code})";
        }
    }
}

