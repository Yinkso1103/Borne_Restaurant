using System.Windows;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete
{
    /// <summary>
    /// Logique d'interaction pour ChoixWindow.xaml
    /// </summary>
    public partial class ChoixWindow : Window
    {
        public ChoixWindow()
        {
            InitializeComponent();
            // Liaison du ViewModel au DataContext
            DataContext = new ChoixViewModel();
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}