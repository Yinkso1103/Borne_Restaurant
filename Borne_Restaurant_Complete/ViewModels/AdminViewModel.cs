using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Helpers;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        // ── Connexion BDD ──────────────────────────────────────────────
        private readonly string _connexion =
            "server=localhost;user=root;database=restaurantdb;port=3306;password=;";

        // ── Titre de la fenêtre ────────────────────────────────────────
        private string _titre = "Admin";
        public string Titre
        {
            get => _titre;
            set => SetProperty(ref _titre, value);
        }

        // ── Collections ────────────────────────────────────────────────
        public ObservableCollection<Categorie> Categories { get; } = new();
        public ObservableCollection<Produit> Produits { get; } = new();

        // ── Catégorie sélectionnée ─────────────────────────────────────
        private Categorie? _categorieSelectionnee;
        public Categorie? CategorieSelectionnee
        {
            get => _categorieSelectionnee;
            set
            {
                SetProperty(ref _categorieSelectionnee, value);
                if (value != null)
                {
                    CategoryNom = value.Nom;
                    CategoryCouleur = value.Couleur;
                }
            }
        }

        // ── Produit sélectionné ────────────────────────────────────────
        private Produit? _produitSelectionne;
        public Produit? ProduitSelectionne
        {
            get => _produitSelectionne;
            set
            {
                SetProperty(ref _produitSelectionne, value);
                if (value != null)
                {
                    ProductNom = value.Nom;
                    ProductPrix = value.Prix.ToString("F2");
                    ProductImageUrl = value.ImageUrl ?? "";
                    ProductQuantite = value.Quantite.ToString();
                    ProductCategorieId = value.CategorieId;
                }
            }
        }

        // ── Champs formulaire Catégorie ────────────────────────────────
        private string _categoryNom = string.Empty;
        public string CategoryNom
        {
            get => _categoryNom;
            set => SetProperty(ref _categoryNom, value);
        }

        private string _categoryCouleur = string.Empty;
        public string CategoryCouleur
        {
            get => _categoryCouleur;
            set => SetProperty(ref _categoryCouleur, value);
        }

        // ── Champs formulaire Produit ──────────────────────────────────
        private string _productNom = string.Empty;
        public string ProductNom
        {
            get => _productNom;
            set => SetProperty(ref _productNom, value);
        }

        private string _productPrix = string.Empty;
        public string ProductPrix
        {
            get => _productPrix;
            set => SetProperty(ref _productPrix, value);
        }

        private string _productImageUrl = string.Empty;
        public string ProductImageUrl
        {
            get => _productImageUrl;
            set => SetProperty(ref _productImageUrl, value);
        }

        private string _productQuantite = string.Empty;
        public string ProductQuantite
        {
            get => _productQuantite;
            set => SetProperty(ref _productQuantite, value);
        }

        private int _productCategorieId;
        public int ProductCategorieId
        {
            get => _productCategorieId;
            set => SetProperty(ref _productCategorieId, value);
        }

        // ── Commandes Catégories ───────────────────────────────────────
        public ICommand AddCategoryCommand { get; }
        public ICommand UpdateCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }

        // ── Commandes Produits ─────────────────────────────────────────
        public ICommand AddProductCommand { get; }
        public ICommand UpdateProductCommand { get; }
        public ICommand DeleteProductCommand { get; }

        // ── Commande Gestion Caisse ────────────────────────────────────
        public ICommand OuvrirGestionCaisseCommand { get; }

        // ── Constructeur ───────────────────────────────────────────────
        public AdminViewModel(Utilisateur utilisateur)
        {
            Titre = $"Admin - {utilisateur.NomUtilisateur}";

            AddCategoryCommand = new RelayCommand(_ => AjouterCategorie());
            UpdateCategoryCommand = new RelayCommand(_ => ModifierCategorie());
            DeleteCategoryCommand = new RelayCommand(_ => SupprimerCategorie());

            AddProductCommand = new RelayCommand(_ => AjouterProduit());
            UpdateProductCommand = new RelayCommand(_ => ModifierProduit());
            DeleteProductCommand = new RelayCommand(_ => SupprimerProduit());

            OuvrirGestionCaisseCommand = new RelayCommand(_ => new GestionCaisseWindow().Show());

            ChargerCategories();
            ChargerProduits();
        }

        // ══════════════════════════════════════════════════════════════
        // CHARGEMENT
        // ══════════════════════════════════════════════════════════════

        private void ChargerCategories()
        {
            Categories.Clear();
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT id, nom, tag, couleur FROM categories ORDER BY id", cn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Categories.Add(new Categorie
                    {
                        Id = reader.GetInt32("id"),
                        Nom = reader.GetString("nom"),
                        Tag = reader.GetString("tag"),
                        Couleur = reader.GetString("couleur")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur chargement catégories : {ex.Message}");
            }
        }

        private void ChargerProduits()
        {
            Produits.Clear();
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                string query = @"SELECT p.id, p.nom, p.prix, p.image_url, p.categorie_id,
                                        p.Quantite, p.Statut, c.nom AS categorie_nom
                                 FROM produits p
                                 LEFT JOIN categories c ON p.categorie_id = c.id
                                 ORDER BY p.id";
                using var cmd = new MySqlCommand(query, cn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Produits.Add(new Produit
                    {
                        Id = reader.GetInt32("id"),
                        Nom = reader.GetString("nom"),
                        Prix = reader.GetDecimal("prix"),
                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("image_url")) ? null : reader.GetString("image_url"),
                        CategorieId = reader.GetInt32("categorie_id"),
                        Quantite = reader.GetInt32("Quantite"),
                        Statut = reader.GetString("Statut"),
                        categorie_nom = reader.IsDBNull(reader.GetOrdinal("categorie_nom")) ? "Sans catégorie" : reader.GetString("categorie_nom")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur chargement produits : {ex.Message}");
            }
        }

        // ══════════════════════════════════════════════════════════════
        // CRUD CATÉGORIES
        // ══════════════════════════════════════════════════════════════

        private void AjouterCategorie()
        {
            if (string.IsNullOrWhiteSpace(CategoryNom)) { MessageBox.Show("Écris un nom de catégorie."); return; }
            if (string.IsNullOrWhiteSpace(CategoryCouleur)) { MessageBox.Show("Écris une couleur."); return; }

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "INSERT INTO categories(nom, tag, couleur) VALUES(@nom, @tag, @couleur)", cn);
                cmd.Parameters.AddWithValue("@nom", CategoryNom);
                cmd.Parameters.AddWithValue("@tag", CategoryNom.ToLower().Replace(" ", "_"));
                cmd.Parameters.AddWithValue("@couleur", CategoryCouleur);
                cmd.ExecuteNonQuery();
                ViderFormulaireCategorie();
                ChargerCategories();
                MessageBox.Show("Catégorie ajoutée avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur ajout : {ex.Message}"); }
        }

        private void ModifierCategorie()
        {
            if (CategorieSelectionnee == null) { MessageBox.Show("Clique sur une catégorie dans le tableau."); return; }
            if (string.IsNullOrWhiteSpace(CategoryNom)) { MessageBox.Show("Écris un nom de catégorie."); return; }

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "UPDATE categories SET nom=@nom, tag=@tag, couleur=@couleur WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@nom", CategoryNom);
                cmd.Parameters.AddWithValue("@tag", CategoryNom.ToLower().Replace(" ", "_"));
                cmd.Parameters.AddWithValue("@couleur", CategoryCouleur);
                cmd.Parameters.AddWithValue("@id", CategorieSelectionnee.Id);
                cmd.ExecuteNonQuery();
                ViderFormulaireCategorie();
                ChargerCategories();
                ChargerProduits();
                MessageBox.Show("Catégorie modifiée avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur modification : {ex.Message}"); }
        }

        private void SupprimerCategorie()
        {
            if (CategorieSelectionnee == null) { MessageBox.Show("Clique sur une catégorie dans le tableau."); return; }
            if (CategorieAProduits(CategorieSelectionnee.Id)) { MessageBox.Show("Impossible : des produits utilisent cette catégorie."); return; }
            if (MessageBox.Show("Supprimer cette catégorie ?", "Confirmation",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand("DELETE FROM categories WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@id", CategorieSelectionnee.Id);
                cmd.ExecuteNonQuery();
                ViderFormulaireCategorie();
                ChargerCategories();
                MessageBox.Show("Catégorie supprimée avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur suppression : {ex.Message}"); }
        }

        private bool CategorieAProduits(int categorieId)
        {
            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM produits WHERE categorie_id=@id", cn);
                cmd.Parameters.AddWithValue("@id", categorieId);
                return (long)cmd.ExecuteScalar() > 0;
            }
            catch { return false; }
        }

        private void ViderFormulaireCategorie()
        {
            CategorieSelectionnee = null;
            CategoryNom = string.Empty;
            CategoryCouleur = string.Empty;
        }

        // ══════════════════════════════════════════════════════════════
        // CRUD PRODUITS
        // ══════════════════════════════════════════════════════════════

        private bool TryLireFormulaireProduit(out string nom, out decimal prix,
            out string imageUrl, out int categorieId, out int quantite)
        {
            nom = ProductNom.Trim();
            imageUrl = ProductImageUrl.Trim();
            prix = 0m;
            categorieId = 0;
            quantite = 0;

            if (string.IsNullOrWhiteSpace(nom)) { MessageBox.Show("Écris un nom de produit."); return false; }

            string raw = ProductPrix.Trim();
            if (!decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out prix) &&
                !decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out prix))
            { MessageBox.Show("Prix invalide. Exemple : 12,50 ou 12.50"); return false; }

            if (prix <= 0) { MessageBox.Show("Le prix doit être supérieur à 0."); return false; }

            if (ProductCategorieId == 0) { MessageBox.Show("Choisis une catégorie."); return false; }

            if (!int.TryParse(ProductQuantite.Trim(), out quantite) || quantite < 0)
            { MessageBox.Show("Quantité invalide."); return false; }

            categorieId = ProductCategorieId;
            return true;
        }

        private void AjouterProduit()
        {
            if (!TryLireFormulaireProduit(out string nom, out decimal prix,
                out string imageUrl, out int categorieId, out int quantite)) return;

            string statut = quantite > 0 ? "Dispo" : "Indispo";

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "INSERT INTO produits(nom, prix, image_url, categorie_id, Quantite, Statut) VALUES(@nom,@prix,@img,@cat,@quantite,@statut)", cn);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@img", string.IsNullOrWhiteSpace(imageUrl) ? (object)DBNull.Value : imageUrl);
                cmd.Parameters.AddWithValue("@cat", categorieId);
                cmd.Parameters.AddWithValue("@quantite", quantite);
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.ExecuteNonQuery();
                ViderFormulaireProduit();
                ChargerProduits();
                MessageBox.Show("Produit ajouté avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur ajout : {ex.Message}"); }
        }

        private void ModifierProduit()
        {
            if (ProduitSelectionne == null) { MessageBox.Show("Clique sur un produit dans le tableau."); return; }
            if (!TryLireFormulaireProduit(out string nom, out decimal prix,
                out string imageUrl, out int categorieId, out int quantite)) return;

            string statut = quantite > 0 ? "Dispo" : "Indispo";

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand(
                    "UPDATE produits SET nom=@nom,prix=@prix,image_url=@img,categorie_id=@cat,Quantite=@quantite,Statut=@statut WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@img", string.IsNullOrWhiteSpace(imageUrl) ? (object)DBNull.Value : imageUrl);
                cmd.Parameters.AddWithValue("@cat", categorieId);
                cmd.Parameters.AddWithValue("@quantite", quantite);
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.Parameters.AddWithValue("@id", ProduitSelectionne.Id);
                cmd.ExecuteNonQuery();
                ViderFormulaireProduit();
                ChargerProduits();
                MessageBox.Show("Produit modifié avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur modification : {ex.Message}"); }
        }

        private void SupprimerProduit()
        {
            if (ProduitSelectionne == null) { MessageBox.Show("Clique sur un produit dans le tableau."); return; }
            if (MessageBox.Show("Supprimer ce produit ?", "Confirmation",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            try
            {
                using var cn = new MySqlConnection(_connexion);
                cn.Open();
                using var cmd = new MySqlCommand("DELETE FROM produits WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@id", ProduitSelectionne.Id);
                cmd.ExecuteNonQuery();
                ViderFormulaireProduit();
                ChargerProduits();
                MessageBox.Show("Produit supprimé avec succès !");
            }
            catch (Exception ex) { MessageBox.Show($"Erreur suppression : {ex.Message}"); }
        }

        private void ViderFormulaireProduit()
        {
            ProduitSelectionne = null;
            ProductNom = string.Empty;
            ProductPrix = string.Empty;
            ProductImageUrl = string.Empty;
            ProductQuantite = string.Empty;
            ProductCategorieId = 0;
        }
    }
}