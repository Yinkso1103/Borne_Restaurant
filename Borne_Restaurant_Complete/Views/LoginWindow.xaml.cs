using System.Windows;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Services;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm;

        public LoginWindow()
        {
            InitializeComponent();

            _vm = new LoginViewModel();

            // Navigation après connexion réussie (reste dans la View, c'est normal)
            _vm.ConnexionReussie += (utilisateur) =>
            {
                if (utilisateur.Role == "Admin")
                {
                    new AdminWindow(utilisateur).Show();
                }
                else
                {
                    new VeilleWindow().Show();
                }
                this.Close();
            };

            DataContext = _vm;
        }

        private void BtnConnecter_Click(object sender, RoutedEventArgs e)
        {
            // On passe le mot de passe manuellement car PasswordBox
            // ne supporte pas le binding pour des raisons de sécurité
            _vm.ConnecterCommand.Execute(TxtMotDePasse.Password);
        }
    }
}