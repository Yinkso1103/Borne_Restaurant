using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Views;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class PanierViewModel : ViewModelBase
    {
        private readonly Panier _panier;
        private bool _paiementValide = false; // true si le client a payé
        private readonly string _connexion =
            "server=localhost;user=root;database=restaurantdb;port=3306;password=;";

        // ── Propriétés 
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

        public ICommand AugmenterQuantiteCommand { get; }
        public ICommand DiminuerQuantiteCommand { get; }
        public ICommand SupprimerLigneCommand { get; }
        public ICommand RetourCommand { get; }
        public ICommand ValiderCommand { get; }

        //  Constructeur 
        public PanierViewModel(Panier panier)
        {
            _panier = panier;

            AugmenterQuantiteCommand = new RelayCommand(AugmenterQuantite);
            DiminuerQuantiteCommand = new RelayCommand(DiminuerQuantite);
            SupprimerLigneCommand = new RelayCommand(SupprimerLigne);
            RetourCommand = new RelayCommand(Retour);
            ValiderCommand = new RelayCommand(Valider);

            ActualiserAffichage();
        }

        //  Actualiser l'affichage 
        private void ActualiserAffichage()
        {
            LignesPanier = new List<LigneCommande>(_panier.Lignes);
            TotalTexte = $"{_panier.Total:F2} €";
        }

        //  Augmenter quantité (décrémente le stock en BDD) 
        private void AugmenterQuantite(object parameter)
        {
            if (parameter is not int produitId) return;

            var ligne = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produitId);
            if (ligne == null) return;

            // Vérifier qu'il reste du stock
            if (ligne.Quantite >= ligne.Produit.Quantite + ligne.Quantite)
            {
                MessageBox.Show($"Stock maximum atteint pour {ligne.Produit.Nom}.",
                    "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ModifierStock(produitId, -1)) return;

            ligne.Quantite++;
            ActualiserAffichage();
        }

        //  Diminuer quantité (remet 1 unité en stock) 
        private void DiminuerQuantite(object parameter)
        {
            if (parameter is not int produitId) return;

            var ligne = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produitId);
            if (ligne == null) return;

            // Remettre 1 unité en stock
            ModifierStock(produitId, +1);

            _panier.RetirerProduit(produitId);
            ActualiserAffichage();
        }

        //  Supprimer ligne (remet toute la quantité en stock) 
        private void SupprimerLigne(object parameter)
        {
            if (parameter is not int produitId) return;

            var ligne = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produitId);
            if (ligne != null)
                ModifierStock(produitId, +ligne.Quantite);

            _panier.Lignes.RemoveAll(l => l.Produit.Id == produitId);
            ActualiserAffichage();
        }

        //  Retour au menu (remet tout le stock si pas payé) 
        private void Retour(object parameter)
        {
            if (parameter is Window window)
                window.Close();
            // Le stock est déjà remis ligne par ligne via DiminuerQuantite/SupprimerLigne
            // Si le client ferme juste la fenêtre sans vider son panier,
            // le MenuViewModel gère la remise au stock au moment du Quitter
        }

        //  Valider : ouvre le paiement 
        private void Valider(object parameter)
        {
            if (_panier.NombreArticles == 0)
            {
                MessageBox.Show("Votre panier est vide !", "Attention",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PaymentWindow paymentWindow = new PaymentWindow(_panier);
            paymentWindow.ShowDialog();

            // Actualiser l'affichage après retour
            ActualiserAffichage();
        }

        //  Modifier le stock en BDD (+/- n unités) 
        private bool ModifierStock(int produitId, int delta)
        {
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    @"UPDATE produits 
                      SET Quantite = Quantite + @delta,
                          Statut = CASE WHEN Quantite + @delta <= 0 THEN 'Indispo' ELSE 'Dispo' END
                      WHERE id = @id", cn);
                cmd.Parameters.AddWithValue("@delta", delta);
                cmd.Parameters.AddWithValue("@id", produitId);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur modification stock : {ex.Message}");
                return false;
            }
        }
    }
}