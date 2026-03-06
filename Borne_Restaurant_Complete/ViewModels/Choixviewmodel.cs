using Borne_Restaurant_Complete.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class ChoixViewModel : ViewModelBase
    {
        private string _typeCommande = string.Empty;

        // Commandes ICommand
        public ICommand SurPlaceCommand { get; }
        public ICommand AEmporterCommand { get; }

        /// Constructeur du ViewModel
        public ChoixViewModel()
        {
            // Initialisation des commandes
            SurPlaceCommand = new RelayCommand(ChoisirSurPlace);
            AEmporterCommand = new RelayCommand(ChoisirAEmporter);
        }

        /// Choix "Sur place"
        private void ChoisirSurPlace(object parameter)
        {
            _typeCommande = "Sur place";
            OuvrirMenu(parameter);
        }


        /// Choix "À emporter"
        private void ChoisirAEmporter(object parameter)
        {
            _typeCommande = "À emporter";
            OuvrirMenu(parameter);
        }

        /// Ouvre la fenêtre du menu
        private void OuvrirMenu(object parameter)
        {
            MenuWindow pageMenu = new MenuWindow(_typeCommande);
            pageMenu.Show();

            // Fermer la fenêtre actuelle
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}