using Borne_Restaurant_Complete.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Borne_Restaurant_Complete  
{
    /// <summary>
    /// Logique d'interaction pour GestionCaisseWindow.xaml
    /// </summary>
    public partial class GestionCaisseWindow : Window
    {
        public GestionCaisseWindow()
        {
            InitializeComponent();
            // On branche le ViewModel au DataContext — c'est tout !
            DataContext = new PanierCaisseViewModel();
        }
    }
}
