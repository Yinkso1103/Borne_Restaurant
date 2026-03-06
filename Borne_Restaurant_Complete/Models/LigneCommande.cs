using System;
using System.Collections.Generic;
using System.Text;

namespace Borne_Restaurant_Complete.Models
{
    public class LigneCommande
    {
        public Produit Produit { get; set; }
        public int Quantite { get; set; }

        // calcul automatique du total
        public decimal SousTotal => Produit.Prix * Quantite;
    }
}