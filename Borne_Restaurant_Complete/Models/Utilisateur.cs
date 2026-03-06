using System;
using System.Collections.Generic;
using System.Text;

namespace Borne_Restaurant_Complete.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string NomUtilisateur { get; set; } = string.Empty;
        public string MotDePasseHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Admin" ou "Employe"
    }
}