using System.Windows;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete
{
    /// <summary>
    /// Logique d'interaction pour PanierWindow.xaml
    /// </summary>
    public partial class PanierWindow : Window
    {
        public PanierWindow(Panier panier)
        {
            InitializeComponent();
            // Liaison du ViewModel au DataContext
            DataContext = new PanierViewModel(panier);
        }
    }
}