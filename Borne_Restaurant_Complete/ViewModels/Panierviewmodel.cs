using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Views;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class PanierViewModel : ViewModelBase
    {
        private readonly Panier _panier;

        // Propriétés observables
        private List<LigneCommande> _lignesPanier;
        public List<LigneCommande> LignesPanier
        {
            get => _lignesPanier;
            set => SetProperty(ref _lignesPanier, value);
        }

        private string _totalTexte;
        public string TotalTexte
        {
            get => _totalTexte;
            set => SetProperty(ref _totalTexte, value);
        }

        // Commandes ICommand
        public ICommand AugmenterQuantiteCommand { get; }
        public ICommand DiminuerQuantiteCommand { get; }
        public ICommand SupprimerLigneCommand { get; }
        public ICommand RetourCommand { get; }
        public ICommand ValiderCommand { get; }

        /// <summary>
        /// Constructeur du ViewModel
        /// </summary>
        public PanierViewModel(Panier panier)
        {
            _panier = panier;

            // Initialisation des commandes
            AugmenterQuantiteCommand = new RelayCommand(AugmenterQuantite);
            DiminuerQuantiteCommand = new RelayCommand(DiminuerQuantite);
            SupprimerLigneCommand = new RelayCommand(SupprimerLigne);
            RetourCommand = new RelayCommand(Retour);
            ValiderCommand = new RelayCommand(Valider);

            // Chargement initial
            ActualiserAffichage();
        }

        /// <summary>
        /// Actualise l'affichage du panier
        /// </summary>
        private void ActualiserAffichage()
        {
            LignesPanier = new List<LigneCommande>(_panier.Lignes);
            TotalTexte = $"{_panier.Total:F2} €";
        }

        /// <summary>
        /// Augmente la quantité d'un produit
        /// </summary>
        private void AugmenterQuantite(object parameter)
        {
            if (parameter is int produitId)
            {
                var ligne = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produitId);
                if (ligne != null)
                {
                    ligne.Quantite++;
                    ActualiserAffichage();
                }
            }
        }

        /// Diminue la quantité d'un produit
        
        private void DiminuerQuantite(object parameter)
        {
            if (parameter is int produitId)
            {
                _panier.RetirerProduit(produitId);
                ActualiserAffichage();
            }
        }

        /// Supprime complètement une ligne du panier
        private void SupprimerLigne(object parameter)
        {
            if (parameter is int produitId)
            {
                _panier.Lignes.RemoveAll(l => l.Produit.Id == produitId);
                ActualiserAffichage();
            }
        }

        /// Ferme la fenêtre du panier
        private void Retour(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        /// Valide la commande et ouvre le paiement
        private void Valider(object parameter)
        {
            if (_panier.NombreArticles == 0)
            {
                MessageBox.Show("Votre panier est vide !", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ouvrir la fenêtre de paiement
            PaymentWindow paymentWindow = new PaymentWindow(_panier);
            paymentWindow.ShowDialog();

            // Actualiser l'affichage après retour
            ActualiserAffichage();
        }
    }
}