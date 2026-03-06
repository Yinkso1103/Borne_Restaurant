using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Services;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class PanierCaisseViewModel : ViewModelBase
    {
        // ── Service de connexion à la base caisse ──────────────────────
        private readonly DatabaseCaisseService _db = new DatabaseCaisseService();

        // ── Collections observables (binding XAML) ─────────────────────
        public ObservableCollection<PanierCaisse> Paniers { get; }
            = new ObservableCollection<PanierCaisse>();

        public ObservableCollection<PanierItemCaisse> PanierItems { get; }
            = new ObservableCollection<PanierItemCaisse>();

        // ── Panier sélectionné dans le DataGrid de gauche ──────────────
        private PanierCaisse? _panierSelectionne;
        public PanierCaisse? PanierSelectionne
        {
            get => _panierSelectionne;
            set
            {
                _panierSelectionne = value;
                OnPropertyChanged();
                ChargerPanierItems();
                OnPropertyChanged(nameof(TotalPanier));
                RaiseCanExecute();
            }
        }

        // ── Total calculé automatiquement depuis les items ─────────────
        public decimal TotalPanier => PanierItems.Sum(i => i.Total);

        // ── Commandes ICommand ─────────────────────────────────────────
        public RelayCommand RafraichirCommand { get; }
        public RelayCommand PayerEspecesCommand { get; }
        public RelayCommand PayerCarteCommand { get; }

        // ── Constructeur ───────────────────────────────────────────────
        public PanierCaisseViewModel()
        {
            RafraichirCommand = new RelayCommand(_ => ChargerPaniers());
            PayerEspecesCommand = new RelayCommand(_ => Payer("especes"), _ => PeutPayer());
            PayerCarteCommand = new RelayCommand(_ => Payer("carte"), _ => PeutPayer());

            ChargerPaniers();
        }

        // ── Notifie les commandes que CanExecute doit être réévalué ────
        private void RaiseCanExecute()
        {
            // On force WPF à rappeler CanExecute sur les deux boutons Payer
            CommandManager.InvalidateRequerySuggested();
        }

        // ── Condition pour activer les boutons Payer ───────────────────
        private bool PeutPayer()
        {
            return PanierSelectionne != null
                && PanierSelectionne.Statut != "paye"
                && PanierItems.Count > 0
                && TotalPanier > 0;
        }

        // ── Charge la liste des paniers depuis la BDD ──────────────────
        private void ChargerPaniers()
        {
            Paniers.Clear();
            PanierItems.Clear();
            PanierSelectionne = null;

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = "SELECT id, date_creation, statut FROM paniers ORDER BY id DESC";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Paniers.Add(new PanierCaisse
                    {
                        Id = reader.GetInt32("id"),
                        DateCreation = reader.GetDateTime("date_creation"),
                        Statut = reader.GetString("statut")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur chargement paniers : {ex.Message}",
                    "Erreur BDD", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            RaiseCanExecute();
        }

        // ── Charge le détail (items) du panier sélectionné ─────────────
        private void ChargerPanierItems()
        {
            PanierItems.Clear();
            if (PanierSelectionne == null) return;

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                string sql = @"SELECT id, panier_id, produit, prix, quantite, total
                               FROM panier_items
                               WHERE panier_id = @id
                               ORDER BY id";

                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", PanierSelectionne.Id);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    PanierItems.Add(new PanierItemCaisse
                    {
                        Id = reader.GetInt32("id"),
                        PanierId = reader.GetInt32("panier_id"),
                        Produit = reader.GetString("produit"),
                        Prix = reader.GetDecimal("prix"),
                        Quantite = reader.GetInt32("quantite"),
                        Total = reader.GetDecimal("total")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur chargement items : {ex.Message}",
                    "Erreur BDD", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            OnPropertyChanged(nameof(TotalPanier));
            RaiseCanExecute();
        }

        // ── Traitement du paiement ─────────────────────────────────────
        private void Payer(string modePaiement)
        {
            if (!PeutPayer()) return;

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                // 1) Insérer le paiement
                using (var cmdPaiement = new MySqlCommand(
                    @"INSERT INTO paiements (panier_id, montant, mode_paiement, date_paiement, statut)
                      VALUES (@panierId, @montant, @mode, NOW(), 'valide')", conn))
                {
                    cmdPaiement.Parameters.AddWithValue("@panierId", PanierSelectionne!.Id);
                    cmdPaiement.Parameters.AddWithValue("@montant", TotalPanier);
                    cmdPaiement.Parameters.AddWithValue("@mode", modePaiement);
                    cmdPaiement.ExecuteNonQuery();
                }

                // 2) Marquer le panier comme payé
                using (var cmdUpdate = new MySqlCommand(
                    "UPDATE paniers SET statut='paye' WHERE id=@id", conn))
                {
                    cmdUpdate.Parameters.AddWithValue("@id", PanierSelectionne!.Id);
                    cmdUpdate.ExecuteNonQuery();
                }

                // 3) Générer et insérer la facture
                string numero = Guid.NewGuid().ToString("N").ToUpper();
                using (var cmdFacture = new MySqlCommand(
                    @"INSERT INTO factures (panier_id, numero_facture, date_facture, total)
                      VALUES (@panierId, @numero, NOW(), @total)", conn))
                {
                    cmdFacture.Parameters.AddWithValue("@panierId", PanierSelectionne!.Id);
                    cmdFacture.Parameters.AddWithValue("@numero", numero);
                    cmdFacture.Parameters.AddWithValue("@total", TotalPanier);
                    cmdFacture.ExecuteNonQuery();
                }

                // 4) Créer un nouveau panier ouvert automatiquement
                using (var cmdNew = new MySqlCommand(
                    "INSERT INTO paniers(date_creation, statut) VALUES (NOW(), 'ouvert')", conn))
                {
                    cmdNew.ExecuteNonQuery();
                }

                MessageBox.Show(
                    $"✅ Paiement validé !\nMode : {modePaiement}\nMontant : {TotalPanier:F2} €\nFacture n° {numero[..8]}...",
                    "Paiement accepté", MessageBoxButton.OK, MessageBoxImage.Information);

                // 5) Rafraîchir la liste
                ChargerPaniers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur paiement : {ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}