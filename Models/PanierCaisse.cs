using System;
using System.Collections.Generic;
using System.Text;

namespace Borne_Restaurant_Complete.Models
{
    /// <summary>
    /// Représente une commande dans la base 'caisse'
    /// Table : paniers
    /// </summary>
    public class PanierCaisse
    {
        public int Id { get; set; }
        public DateTime DateCreation { get; set; }
        public string Statut { get; set; } = string.Empty;  // "ouvert" ou "paye"
    }

    /// <summary>
    /// Représente un produit dans un panier de la base 'caisse'
    /// Table : panier_items
    /// </summary>
    public class PanierItemCaisse
    {
        public int Id { get; set; }
        public int PanierId { get; set; }
        public string Produit { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Quantite { get; set; }
        public decimal Total { get; set; }
    }
}






