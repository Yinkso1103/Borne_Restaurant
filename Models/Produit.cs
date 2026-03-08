using System;
using System.Collections.Generic;
using System.Text;

namespace Borne_Restaurant_Complete.Models
{
    public class Produit
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public string? ImageUrl { get; set; }
        public int CategorieId { get; set; }

        // Propriété pour afficher le nom de la catégorie dans AdminWindow (rempli par jointure SQL)
        public string categorie_nom { get; set; } = string.Empty;

        // Navigation property
        public Categorie? Categorie { get; set; }


        public int Quantite { get; set; }
        public string Statut { get; set; } = "Indispo";
    }
}
