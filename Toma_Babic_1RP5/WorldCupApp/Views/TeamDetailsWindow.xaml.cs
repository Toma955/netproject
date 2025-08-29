using System.Windows;
using WorldCupData.Models;

namespace WorldCupApp.Views
{
    public partial class TeamDetailsWindow : Window
    {
        public TeamDetailsWindow(Team team)
        {
            InitializeComponent();
            txtNaziv.Text = $"Naziv: {team.Country}";
            txtFifaKod.Text = $"FIFA kod: {team.FIFA_Code}";
            txtPobjede.Text = $"Pobjede: {team.Wins}";
        }
    }
}
