using Borne_Restaurant_Complete.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Borne_Restaurant_Complete
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            VeilleWindow veilleWindow = new VeilleWindow();
            veilleWindow.Show();

            //new GestionCaisseWindow().Show();

            //LoginWindow loginWindow = new LoginWindow();
            //loginWindow.Show();
        }
    }
}