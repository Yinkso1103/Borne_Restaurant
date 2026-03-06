using System;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class PaymentViewModel : ViewModelBase
    {
        private readonly Panier _panier;
        private static int _numeroCommande = 1000;

        // Propriétés observables
        private string _montantTexte;
        public string MontantTexte
        {
            get => _montantTexte;
            set => SetProperty(ref _montantTexte, value);
        }

        private Visibility _panelChoixVisibility;
        public Visibility PanelChoixVisibility
        {
            get => _panelChoixVisibility;
            set => SetProperty(ref _panelChoixVisibility, value);
        }

        private Visibility _panelTraitementVisibility;
        public Visibility PanelTraitementVisibility
        {
            get => _panelTraitementVisibility;
            set => SetProperty(ref _panelTraitementVisibility, value);
        }

        private Visibility _panelConfirmationVisibility;
        public Visibility PanelConfirmationVisibility
        {
            get => _panelConfirmationVisibility;
            set => SetProperty(ref _panelConfirmationVisibility, value);
        }

        private string _numeroCommandeTexte;
        public string NumeroCommandeTexte
        {
            get => _numeroCommandeTexte;
            set => SetProperty(ref _numeroCommandeTexte, value);
        }

        private bool _boutonAnnulerActif;
        public bool BoutonAnnulerActif
        {
            get => _boutonAnnulerActif;
            set => SetProperty(ref _boutonAnnulerActif, value);
        }

        // Commandes ICommand
        public ICommand PayerCarteBancaireCommand { get; }
        public ICommand PayerEspecesCommand { get; }
        public ICommand AnnulerCommand { get; }

        /// Constructeur du ViewModel
        public PaymentViewModel(Panier panier)
        {
            _panier = panier;

            // Initialisation des propriétés
            MontantTexte = $"{_panier.Total:F2} €";
            PanelChoixVisibility = Visibility.Visible;
            PanelTraitementVisibility = Visibility.Collapsed;
            PanelConfirmationVisibility = Visibility.Collapsed;
            BoutonAnnulerActif = true;

            // Initialisation des commandes
            PayerCarteBancaireCommand = new RelayCommand(async (param) => await PayerCarteBancaire(param));
            PayerEspecesCommand = new RelayCommand(async (param) => await PayerEspeces(param));
            AnnulerCommand = new RelayCommand(Annuler);
        }

        /// Paiement par carte bancaire
        private async Task PayerCarteBancaire(object parameter)
        {
            await TraiterPaiement("Carte Bancaire", parameter);
        }

        /// Paiement en espèces
        private async Task PayerEspeces(object parameter)
        {
            await TraiterPaiement("Espèces", parameter);
        }

        /// Traite le paiement (simulation)
        private async Task TraiterPaiement(string modePaiement, object parameter)
        {
            // Cacher le choix, afficher le traitement
            PanelChoixVisibility = Visibility.Collapsed;
            PanelTraitementVisibility = Visibility.Visible;
            BoutonAnnulerActif = false;

            // Simuler le traitement (3 secondes)
            await Task.Delay(3000);

            // Afficher la confirmation
            PanelTraitementVisibility = Visibility.Collapsed;
            PanelConfirmationVisibility = Visibility.Visible;

            // Générer un numéro de commande
            _numeroCommande++;
            NumeroCommandeTexte = $"Commande n°{_numeroCommande} - Payé par {modePaiement}";

            // Attendre 3 secondes puis retourner à l'écran de veille
            await Task.Delay(3000);

            // Vider le panier
            _panier.Vider();

            // Retour à l'écran de veille
            VeilleWindow veilleWindow = new VeilleWindow();
            veilleWindow.Show();

            // Fermer toutes les fenêtres ouvertes
            foreach (Window window in Application.Current.Windows)
            {
                if (window != veilleWindow)
                {
                    window.Close();
                }
            }
        }

        /// Annule le paiement
        private void Annuler(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}