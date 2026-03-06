using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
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

        // Propriétés observables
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

        // Commandes ICommand
        public ICommand ChargerCategorieCommand { get; }
        public ICommand AjouterAuPanierCommand { get; }
        public ICommand VoirPanierCommand { get; }
        public ICommand QuitterCommand { get; }

        /// Constructeur du ViewModel
        public MenuViewModel(string typeCommande)
        {
            _dataService = new DataService();
            _panier = new Panier();
            _typeCommande = typeCommande;

            // Initialisation des propriétés
            TypeCommandeTexte = $"Commande : {_typeCommande}";
            PanelImageFondVisibility = Visibility.Visible;
            PanelProduitsVisibility = Visibility.Collapsed;

            // Initialisation des commandes
            ChargerCategorieCommand = new RelayCommand(ChargerCategorie);
            AjouterAuPanierCommand = new RelayCommand(AjouterAuPanier);
            VoirPanierCommand = new RelayCommand(VoirPanier);
            QuitterCommand = new RelayCommand(Quitter);

            // Chargement initial
            ChargerCategories();
            ActualiserAffichagePanier();
            ChargerProduits();
        }

        /// Charge toutes les catégories depuis la base de données
        private void ChargerCategories()
        {
            Categories = _dataService.ObtenirCategories();
        }

        // Correction de l'erreur CS0103 : Utiliser la catégorie actuelle pour charger les produits
        private void ChargerProduits()
        {
            // Vérifier si une catégorie actuelle est sélectionnée
            var categorieSelectionnee = Categories?.FirstOrDefault(c => c.Nom == CategorieActuelle);
            if (categorieSelectionnee != null)
            {
                Produits = _dataService.ObtenirProduitsParCategorie(categorieSelectionnee.Id);
            }
            else
            {
                Produits = new List<Produit>();
            }
        }

        /// Charge les produits d'une catégorie spécifique
        private void ChargerCategorie(object parameter)
        {
            if (parameter is Categorie categorie)
            {
                // Mettre à jour le titre de la catégorie
                CategorieActuelle = categorie.Nom;

                // Charger les produits de cette catégorie
                Produits = _dataService.ObtenirProduitsParCategorie(categorie.Id);

                // Masquer l'image de fond, afficher les produits
                PanelImageFondVisibility = Visibility.Collapsed;
                PanelProduitsVisibility = Visibility.Visible;
            }
        }

        /// Ajoute un produit au panier
        private void AjouterAuPanier(object parameter)
        {


            if (parameter is Produit produit)
            {

                  foreach (var produitItem in Produits)
                {

                    MessageBox.Show(produitItem.Nom);
                    MessageBox.Show(produitItem.Statut);
                    MessageBox.Show(produitItem.Quantite.ToString());
                    MessageBox.Show(produitItem.Prix.ToString());

                    if (produitItem.Statut == "Indispo" || produitItem.Quantite == 0)
                    {
                        MessageBox.Show($"{produitItem.Nom} n'est pas disponible !",
                            "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var ligneExistante = _panier.Lignes.FirstOrDefault(l => l.Produit.Id == produitItem.Id);
                    int dejaAuPanier = ligneExistante?.Quantite ?? 0;

                    if (dejaAuPanier >= produitItem.Quantite)
                    {
                        MessageBox.Show($"Stock maximum atteint pour {produitItem.Nom} ({produitItem.Quantite} disponible(s)).",
                            "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    _panier.AjouterProduit(produit);
                    ActualiserAffichagePanier();


                }
                // Vérifier si le produit est disponible
                /*  if (produit.Statut != "dispo" || produit.Quantite < 0)
                  {
                      MessageBox.Show($"{produit.Nom} n'est pas disponible !",
                          "Stock insuffisant", MessageBoxButton.OK, MessageBoxImage.Warning);
                      return;
                  }
                */
                // Vérifier la quantité déjà dans le panier
             
            }
        }

        /// Actualise l'affichage du panier
        private void ActualiserAffichagePanier()
        {
            AffichagePanier = $"🛒 Panier: {_panier.NombreArticles} article(s) - {_panier.Total:F2} €";
        }

        /// Ouvre la fenêtre du panier
        private void VoirPanier(object parameter)
        {
            if (_panier.NombreArticles == 0)
            {
                MessageBox.Show("Votre panier est vide !", "Panier", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            PanierWindow panierWindow = new PanierWindow(_panier);
            panierWindow.ShowDialog();

            // Actualiser l'affichage quand on revient
            ActualiserAffichagePanier();
        }

        /// Retourne à l'écran de veille
        private void Quitter(object parameter)
        {
            VeilleWindow veilleWindow = new VeilleWindow();
            veilleWindow.Show();

            // Fermer la fenêtre actuelle
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        /// Accès au panier (pour passer à d'autres fenêtres si nécessaire)
        public Panier ObtenirPanier() => _panier;
    }
}