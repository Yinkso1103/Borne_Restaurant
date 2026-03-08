using System;
using System.Collections.Generic;
using System.Text;


namespace Borne_Restaurant_Complete.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string Couleur { get; set; } = string.Empty;

        // Navigation property
        public List<Produit> Produits { get; set; } = new List<Produit>();
    }
}