using System.Windows;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete
{
    /// <summary>
    /// Logique d'interaction pour MenuWindow.xaml
    /// </summary>
    public partial class MenuWindow : Window
    {
        public MenuWindow(string typeCommande)
        {
            InitializeComponent();
            // Liaison du ViewModel au DataContext
            DataContext = new MenuViewModel(typeCommande);
        }
    }
}