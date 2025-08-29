using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WorldCupData.Models
{
    public class Player : INotifyPropertyChanged
    {
        private string _name;
        private int _shirtNumber;
        private string _position;
        private bool _captain;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Shirt_Number
        {
            get => _shirtNumber;
            set
            {
                if (_shirtNumber != value)
                {
                    _shirtNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    _position = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool Captain
        {
            get => _captain;
            set
            {
                if (_captain != value)
                {
                    _captain = value;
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
            return $"{Name} ({Shirt_Number}) - {Position}";
        }
    }
}

