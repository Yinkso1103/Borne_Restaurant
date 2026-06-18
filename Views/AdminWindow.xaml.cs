
using System.Windows;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete
{
    public partial class AdminWindow : Window
    {
        public AdminWindow(Utilisateur utilisateur)
        {
            InitializeComponent();
            DataContext = new AdminViewModel(utilisateur);
        }
    }
}