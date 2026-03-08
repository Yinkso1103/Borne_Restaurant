using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Services;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class MenuViewModel : ViewModelBase
    {
        private readonly DataService _dataService;
        private readonly Panier _panier;
        private readonly string _typeCommande;
        private readonly string _connexion =
            "server=localhost;user=root;database=restaurantdb;port=3306;password=;";

        // ── Propriétés 
        private List<Categorie> _categories;
        public List<Categorie> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        private List<Produit> _produits;
        public List<Produit> Produits
        {
            get => _produits;
            set => SetProperty(ref _produits, value);
        }

        private string _categorieActuelle;
        public string CategorieActuelle
        {
            get => _categorieActuelle;
            set => SetProperty(ref _categorieActuelle, value);
        }

        private string _affichagePanier;
        public string AffichagePanier
        {
            get => _affichagePanier;
            set => SetProperty(ref _affichagePanier, value);
        }

        private string _typeCommandeTexte;
        public string TypeCommandeTexte
        {
            get => _typeCommandeTexte;
            set => SetProperty(ref _typeCommandeTexte, value);
        }

        private Visibility _panelImageFondVisibility;
        public Visibility PanelImageFondVisibility
        {
            get => _panelImageFondVisibility;
            set => SetProperty(ref _panelImageFondVisibility, value);
        }

        private Visibility _panelProduitsVisibility;
        public Visibility PanelProduitsVisibility
        {
            get => _panelProduitsVisibility;
            set => SetProperty(ref _panelProduitsVisibility, value);
        }

        public ICommand ChargerCategorieCommand { get; }
        public ICommand AjouterAuPanierCommand { get; }
        public ICommand VoirPanierCommand { get; }
        public ICommand QuitterCommand { get; }

        //  Constructeur 
        public MenuViewModel(string typeCommande)
        {
            _dataService = new DataService();
            _panier = new Panier();
            _typeCommande = typeCommande;

            TypeCommandeTexte = $"Commande : {_typeCommande}";
            PanelImageFondVisibility = Visibility.Visible;
            PanelProduitsVisibility = Visibility.Collapsed;

            ChargerCategorieCommand = new RelayCommand(ChargerCategorie);
            AjouterAuPanierCommand = new RelayCommand(AjouterAuPanier);
            VoirPanierCommand = new RelayCommand(VoirPanier);
            QuitterCommand = new RelayCommand(Quitter);

            ChargerCategories();
            ActualiserAffichagePanier();
            ChargerProduits();
        }

        //  Chargement 
        private void ChargerCategories()
        {
            Categories = _dataService.ObtenirCategories();
        }

        private void ChargerProduits()
        {
            var cat = Categories?.FirstOrDefault(c => c.Nom == CategorieActuelle);
            Produits = cat != null
                ? _dataService.ObtenirProduitsParCategorie(cat.Id)
                : new List<Produit>();
        }

        private void ChargerCategorie(object parameter)
        {
            if (parameter is Categorie categorie)
            {
                CategorieActuelle = categorie.Nom;
                Produits = _dataService.ObtenirProduitsParCategorie(categorie.Id);
                PanelImageFondVisibility = Visibility.Collapsed;
                PanelProduitsVisibility = Visibility.Visible;
            }
        }

        //  Ajouter au panier + décrémenter stock en BDD 
        private void AjouterAuPanier(object parameter)
        {
            if (parameter is not Produit produit) return;

            // Vérifier disponibilité
            if (produit.Statut == "Indispo" || produit.Quantite == 0)
            {
                MessageBox.Show($"{produit.Nom} n'est pas disponible !",
                    "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Vérifier stock vs quantité déjà dans le panier
            var ligneExistante = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produit.Id);
            int dejaAuPanier = ligneExistante?.Quantite ?? 0;

            if (dejaAuPanier >= produit.Quantite)
            {
                MessageBox.Show($"Stock maximum atteint pour {produit.Nom} ({produit.Quantite} disponible(s)).",
                    "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Décrémenter le stock en base de données
            if (!DecrementerStock(produit.Id)) return;

            // Mettre à jour la quantité locale du produit
            produit.Quantite--;
            if (produit.Quantite == 0)
                produit.Statut = "Indispo";

            // Ajouter au panier
            _panier.AjouterProduit(produit);
            ActualiserAffichagePanier();

            // Rafraîchir l'affichage des produits
            ChargerProduits();
        }

        //  Décrémente le stock d'1 unité en BDD 
        private bool DecrementerStock(int produitId)
        {
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    @"UPDATE produits 
                      SET Quantite = Quantite - 1,
                          Statut = CASE WHEN Quantite - 1 <= 0 THEN 'Indispo' ELSE 'Dispo' END
                      WHERE id = @id AND Quantite > 0", cn);
                cmd.Parameters.AddWithValue("@id", produitId);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    MessageBox.Show("Ce produit n'est plus disponible !",
                        "Stock épuisé", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur stock : {ex.Message}");
                return false;
            }
        }

        //  Remet le stock en BDD pour tous les produits du panier 
        private void RemettreStockPanier()
        {
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                foreach (var ligne in _panier.Lignes)
                {
                    using var cmd = new MySqlCommand(
                        @"UPDATE produits 
                          SET Quantite = Quantite + @quantite,
                              Statut = 'Dispo'
                          WHERE id = @id", cn);
                    cmd.Parameters.AddWithValue("@quantite", ligne.Quantite);
                    cmd.Parameters.AddWithValue("@id", ligne.Produit.Id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur remise en stock : {ex.Message}");
            }
        }

        // Affichage panier 
        private void ActualiserAffichagePanier()
        {
            AffichagePanier = $"🛒 Panier: {_panier.NombreArticles} article(s) - {_panier.Total:F2} €";
        }

        // Voir panier 
        private void VoirPanier(object parameter)
        {
            if (_panier.NombreArticles == 0)
            {
                MessageBox.Show("Votre panier est vide !", "Panier",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            PanierWindow panierWindow = new PanierWindow(_panier);
            panierWindow.ShowDialog();

            // Rafraîchir l'affichage après retour du panier
            ActualiserAffichagePanier();
            ChargerProduits();
        }

        // Quitter : remet le stock et retourne à la veille 
        private void Quitter(object parameter)
        {
            // Si le panier n'est pas vide on remet le stock
            if (_panier.NombreArticles > 0)
                RemettreStockPanier();

            VeilleWindow veilleWindow = new VeilleWindow();
            veilleWindow.Show();

            if (parameter is Window window)
                window.Close();
        }

        public Panier ObtenirPanier() => _panier;
    }
}