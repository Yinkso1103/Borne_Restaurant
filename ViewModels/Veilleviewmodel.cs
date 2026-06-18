using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;


namespace Borne_Restaurant_Complete.ViewModels
{
    public class VeilleViewModel : ViewModelBase
    {
        // Commandes ICommand
        public ICommand DemarrerCommand { get; }

        // Constructeur du ViewModel
        public VeilleViewModel()
        {
            // Initialisation de la commande
            DemarrerCommand = new RelayCommand(Demarrer);
        }

        // Ouvre la fenêtre de choix (Sur place / À emporter)
        private void Demarrer(object parameter)
        {
            ChoixWindow pageChoix = new ChoixWindow();
            pageChoix.Show();

            // Fermer la fenêtre de veille
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}