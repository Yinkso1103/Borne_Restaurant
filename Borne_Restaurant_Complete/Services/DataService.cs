using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Borne_Restaurant_Complete.Models;
using Org.BouncyCastle.Tls;

namespace Borne_Restaurant_Complete.Services
{
    /// <summary>
    /// Service de gestion de la base de données MySQL
    /// Ce fichier remplace DatabaseService.cs et l'ancien DataService.cs
    /// </summary>
    public class DataService
    {
        // Chaîne de connexion à la base de données
        private readonly string connect = "server=localhost;user=root;database=restaurantdb;port=3306;password=;";

        /// <summary>
        /// Teste la connexion à la base de données
        /// </summary>
        /// <returns>true si la connexion réussit, false sinon</returns>
        public bool TesterConnexion()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur de connexion : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Récupère toutes les catégories depuis la base de données
        /// </summary>
        public List<Categorie> ObtenirCategories()
        {
            List<Categorie> categories = new List<Categorie>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = "SELECT id, nom, tag, couleur FROM categories ORDER BY id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Categorie
                            {
                                Id = reader.GetInt32("id"),
                                Nom = reader.GetString("nom"),
                                Tag = reader.GetString("tag"),
                                Couleur = reader.GetString("couleur")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des catégories : {ex.Message}");
            }

            return categories;
        }

        /// <summary>
        /// Récupère tous les produits d'une catégorie spécifique
        /// </summary>
        public List<Produit> ObtenirProduitsParCategorie(int categorieId)
        {
            List<Produit> produits = new List<Produit>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = @"SELECT id, nom, prix, image_url, categorie_id, Statut, Quantite
                                   FROM produits 
                                   WHERE categorie_id = @categorieId and statut = @statut
                                   ORDER BY nom";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@categorieId", categorieId);
                        cmd.Parameters.AddWithValue("@statut", "dispo");
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                produits.Add(new Produit
                                {
                                    Id = reader.GetInt32("id"),
                                    Nom = reader.GetString("nom"),
                                    Prix = reader.GetDecimal("prix"),
                                    Statut = reader.GetString("Statut"),
                                    Quantite = reader.GetInt32("Quantite"),
                                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("image_url"))
                                        ? null
                                        : reader.GetString("image_url"),
                                    CategorieId = reader.GetInt32("categorie_id")
                                   


                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des produits : {ex.Message}");
            }

            return produits;
        }

        /// <summary>
        /// Récupère tous les produits (toutes catégories confondues)
        /// </summary>
        public List<Produit> ObtenirTousLesProduits()
        {
            List<Produit> produits = new List<Produit>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = "SELECT id, nom, prix, image_url, categorie_id FROM produits ORDER BY categorie_id, nom";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            produits.Add(new Produit
                            {
                                Id = reader.GetInt32("id"),
                                Nom = reader.GetString("nom"),
                                Prix = reader.GetDecimal("prix"),
                                ImageUrl = reader.IsDBNull(reader.GetOrdinal("image_url"))
                                    ? null
                                    : reader.GetString("image_url"),
                                CategorieId = reader.GetInt32("categorie_id")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de tous les produits : {ex.Message}");
            }

            return produits;
        }

        /// <summary>
        /// Ajoute une nouvelle catégorie dans la base de données
        /// </summary>
        public bool AjouterCategorie(Categorie categorie)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = @"INSERT INTO categories (nom, tag, couleur) 
                                   VALUES (@nom, @tag, @couleur)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nom", categorie.Nom);
                        cmd.Parameters.AddWithValue("@tag", categorie.Tag);
                        cmd.Parameters.AddWithValue("@couleur", categorie.Couleur);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout de la catégorie : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Ajoute un nouveau produit dans la base de données
        /// </summary>
        public bool AjouterProduit(Produit produit)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = @"INSERT INTO produits (nom, prix, image_url, categorie_id) 
                                   VALUES (@nom, @prix, @imageUrl, @categorieId)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nom", produit.Nom);
                        cmd.Parameters.AddWithValue("@prix", produit.Prix);
                        cmd.Parameters.AddWithValue("@imageUrl", produit.ImageUrl ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@categorieId", produit.CategorieId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout du produit : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Supprime un produit de la base de données
        /// </summary>
        public bool SupprimerProduit(int produitId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = "DELETE FROM produits WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", produitId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression du produit : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Supprime une catégorie de la base de données
        /// ATTENTION : Tous les produits de cette catégorie seront aussi supprimés (CASCADE)
        /// </summary>
        public bool SupprimerCategorie(int categorieId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = "DELETE FROM categories WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", categorieId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression de la catégorie : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Met à jour un produit existant
        /// </summary>
        public bool ModifierProduit(Produit produit)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = @"UPDATE produits 
                                   SET nom = @nom, 
                                       prix = @prix, 
                                       image_url = @imageUrl, 
                                       categorie_id = @categorieId 
                                   WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", produit.Id);
                        cmd.Parameters.AddWithValue("@nom", produit.Nom);
                        cmd.Parameters.AddWithValue("@prix", produit.Prix);
                        cmd.Parameters.AddWithValue("@imageUrl", produit.ImageUrl ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@categorieId", produit.CategorieId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la modification du produit : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Met à jour une catégorie existante
        /// </summary>
        public bool ModifierCategorie(Categorie categorie)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();

                    string query = @"UPDATE categories 
                                   SET nom = @nom, 
                                       tag = @tag, 
                                       couleur = @couleur 
                                   WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", categorie.Id);
                        cmd.Parameters.AddWithValue("@nom", categorie.Nom);
                        cmd.Parameters.AddWithValue("@tag", categorie.Tag);
                        cmd.Parameters.AddWithValue("@couleur", categorie.Couleur);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la modification de la catégorie : {ex.Message}");
                return false;
            }
        }
        public Utilisateur? ObtenirUtilisateur(string nomUtilisateur)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connect))
                {
                    conn.Open();
                    string query = @"SELECT Id, NomUtilisateur, MotDePasseHash, Role
                             FROM Utilisateurs
                             WHERE NomUtilisateur = @nomUtilisateur";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Utilisateur
                                {
                                    Id = reader.GetInt32("Id"),
                                    NomUtilisateur = reader.GetString("NomUtilisateur"),
                                    MotDePasseHash = reader.GetString("MotDePasseHash"),
                                    Role = reader.GetString("Role")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
            return null;
        }
    }
}  
