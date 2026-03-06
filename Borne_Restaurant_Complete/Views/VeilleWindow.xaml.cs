using System.Windows;
using Borne_Restaurant_Complete.ViewModels;

namespace Borne_Restaurant_Complete
{
    /// <summary>
    /// Logique d'interaction pour VeilleWindow.xaml
    /// </summary>
    public partial class VeilleWindow : Window
    {
        public VeilleWindow()
        {
            InitializeComponent();
            // Liaison du ViewModel au DataContext
            DataContext = new VeilleViewModel();
        }
    }
}