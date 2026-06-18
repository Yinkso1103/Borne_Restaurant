using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Borne_Restaurant_Complete.Models
{
    public class Panier
    {
        public List<LigneCommande> Lignes { get; set; } = new List<LigneCommande>();

        // Calcul du total
        public decimal Total => Lignes.Sum(l => l.SousTotal);

        // Nombre total d'articles
        public int NombreArticles => Lignes.Sum(l => l.Quantite);

        // Ajouter un produit au panier
        public void AjouterProduit(Produit produit)
        {
            // Chercher si le produit existe déjà dans le panier
            var ligne = Lignes.FirstOrDefault(l => l.Produit.Id == produit.Id);

            if (ligne != null)
            {
                // Si le produit existe, on augmente la quantité
                ligne.Quantite++;
            }
            else
            {
                // Sinon on crée une nouvelle ligne
                Lignes.Add(new LigneCommande
                {
                    Produit = produit,
                    Quantite = 1
                });
            }
        }

        // Retirer un produit du panier
        public void RetirerProduit(int produitId)
        {
            var ligne = Lignes.FirstOrDefault(l => l.Produit.Id == produitId);
            if (ligne != null)
            {
                ligne.Quantite--;
                if (ligne.Quantite <= 0)
                {
                    Lignes.Remove(ligne);
                }
            }
        }

        // Vider le panier
        public void Vider()
        {
            Lignes.Clear();
        }
    }
}