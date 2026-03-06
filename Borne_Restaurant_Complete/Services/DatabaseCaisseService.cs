using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace Borne_Restaurant_Complete.Services
{
    public class DatabaseCaisseService
    {
        // Chaîne de connexion vers la BASE CAISSE (pas restaurantdb !)
        private readonly string _cs =
            "server=localhost;database=caisse;user=root;password=;port=3306;";

        /// <summary>
        /// Renvoie une connexion MySql prête à être ouverte (non encore ouverte)
        /// Utiliser dans un bloc using : using var conn = _db.GetConnection();
        /// </summary>
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_cs);
        }
    }
}






