using System.Windows;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete.Views
{
    /// <summary>
    /// Logique d'interaction pour PaymentWindow.xaml
    /// </summary>
    public partial class PaymentWindow : Window
    {
        public PaymentWindow(Panier panier)
        {
            InitializeComponent();
            // Liaison du ViewModel au DataContext
            DataContext = new PaymentViewModel(panier);
        }
    }
}