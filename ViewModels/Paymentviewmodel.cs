using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MySql.Data.MySqlClient;
using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class PaymentViewModel : ViewModelBase
    {
        private readonly Panier _panier;
        private static int _numeroCommande = 1000;

        // Connexion base caisse
        private readonly string _connexionCaisse =
        "server=localhost;database=restaurantdb;user=root;password=;port=3306;";

        // ── Propriétés observables ─────────────────────────────────────
        private string _montantTexte;
        public string MontantTexte
        {
            get => _montantTexte;
            set => SetProperty(ref _montantTexte, value);
        }

        private Visibility _panelChoixVisibility;
        public Visibility PanelChoixVisibility
        {
            get => _panelChoixVisibility;
            set => SetProperty(ref _panelChoixVisibility, value);
        }

        private Visibility _panelTraitementVisibility;
        public Visibility PanelTraitementVisibility
        {
            get => _panelTraitementVisibility;
            set => SetProperty(ref _panelTraitementVisibility, value);
        }

        private Visibility _panelConfirmationVisibility;
        public Visibility PanelConfirmationVisibility
        {
            get => _panelConfirmationVisibility;
            set => SetProperty(ref _panelConfirmationVisibility, value);
        }

        private string _numeroCommandeTexte;
        public string NumeroCommandeTexte
        {
            get => _numeroCommandeTexte;
            set => SetProperty(ref _numeroCommandeTexte, value);
        }

        private bool _boutonAnnulerActif;
        public bool BoutonAnnulerActif
        {
            get => _boutonAnnulerActif;
            set => SetProperty(ref _boutonAnnulerActif, value);
        }

        public ICommand PayerCarteBancaireCommand { get; }
        public ICommand PayerEspecesCommand { get; }
        public ICommand AnnulerCommand { get; }

        // ── Constructeur 
        public PaymentViewModel(Panier panier)
        {
            _panier = panier;

            MontantTexte = $"{_panier.Total:F2} €";
            PanelChoixVisibility = Visibility.Visible;
            PanelTraitementVisibility = Visibility.Collapsed;
            PanelConfirmationVisibility = Visibility.Collapsed;
            BoutonAnnulerActif = true;

            PayerCarteBancaireCommand = new RelayCommand(async (param) => await PayerCarteBancaire(param));
            PayerEspecesCommand = new RelayCommand(async (param) => await PayerEspeces(param));
            AnnulerCommand = new RelayCommand(Annuler);
        }

        private async Task PayerCarteBancaire(object parameter)
        {
            await TraiterPaiement("carte", parameter);
        }

        private async Task PayerEspeces(object parameter)
        {
            await TraiterPaiement("especes", parameter);
        }

        // ── Traitement paiement 
        private async Task TraiterPaiement(string modePaiement, object parameter)
        {
            // Cacher le choix, afficher le traitement
            PanelChoixVisibility = Visibility.Collapsed;
            PanelTraitementVisibility = Visibility.Visible;
            BoutonAnnulerActif = false;

            // Simuler le traitement (3 secondes)
            await Task.Delay(3000);

            // ── Sauvegarder base caisse
            SauvegarderDansCaisse(modePaiement);

            // confirmation
            PanelTraitementVisibility = Visibility.Collapsed;
            PanelConfirmationVisibility = Visibility.Visible;

            // Générer un numéro de commande
            _numeroCommande++;
            string modeAffiche = modePaiement == "carte" ? "Carte Bancaire" : "Espèces";
            NumeroCommandeTexte = $"Commande n°{_numeroCommande} - Payé par {modeAffiche}";

            // Attendre 3 secondes puis retourner à l'écran de veille
            await Task.Delay(3000);

            // Vider le panier
            _panier.Vider();

            // Retour à l'écran de veille
            VeilleWindow veilleWindow = new VeilleWindow();
            veilleWindow.Show();

            // Fermer toutes les fenêtres ouvertes
            foreach (Window window in Application.Current.Windows)
            {
                if (window != veilleWindow)
                    window.Close();
            }
        }

        // ── Sauvegarde la commande dans la base caisse 
        private void SauvegarderDansCaisse(string modePaiement)
        {
            try
            {
                using var conn = new MySqlConnection(_connexionCaisse);
                conn.Open();

                // 1) Créer le panier dans la base caisse
                int panierId;
                using (var cmdPanier = new MySqlCommand(
                    "INSERT INTO paniers(date_creation, statut) VALUES(NOW(), 'paye')", conn))
                {
                    cmdPanier.ExecuteNonQuery();
                    panierId = (int)cmdPanier.LastInsertedId;
                }

                // 2) Insérer chaque ligne du panier dans panier_items
                foreach (var ligne in _panier.Lignes)
                {
                    using var cmdItem = new MySqlCommand(
                        @"INSERT INTO panier_items(panier_id, produit, prix, quantite, total)
                          VALUES(@panierId, @produit, @prix, @quantite, @total)", conn);
                    cmdItem.Parameters.AddWithValue("@panierId", panierId);
                    cmdItem.Parameters.AddWithValue("@produit", ligne.Produit.Nom);
                    cmdItem.Parameters.AddWithValue("@prix", ligne.Produit.Prix);
                    cmdItem.Parameters.AddWithValue("@quantite", ligne.Quantite);
                    cmdItem.Parameters.AddWithValue("@total", ligne.SousTotal);
                    cmdItem.ExecuteNonQuery();
                }

                // 3) Insérer le paiement
                using (var cmdPaiement = new MySqlCommand(
                    @"INSERT INTO paiements(panier_id, montant, mode_paiement, date_paiement, statut)
                      VALUES(@panierId, @montant, @mode, NOW(), 'valide')", conn))
                {
                    cmdPaiement.Parameters.AddWithValue("@panierId", panierId);
                    cmdPaiement.Parameters.AddWithValue("@montant", _panier.Total);
                    cmdPaiement.Parameters.AddWithValue("@mode", modePaiement);
                    cmdPaiement.ExecuteNonQuery();
                }

                // 4) Générer la facture
                string numero = Guid.NewGuid().ToString("N").ToUpper();
                using (var cmdFacture = new MySqlCommand(
                    @"INSERT INTO factures(panier_id, numero_facture, date_facture, total)
                      VALUES(@panierId, @numero, NOW(), @total)", conn))
                {
                    cmdFacture.Parameters.AddWithValue("@panierId", panierId);
                    cmdFacture.Parameters.AddWithValue("@numero", numero);
                    cmdFacture.Parameters.AddWithValue("@total", _panier.Total);
                    cmdFacture.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // pas d'erreur à l'écran client, juste en console
                Console.WriteLine($"Erreur sauvegarde caisse : {ex.Message}");
            }
        }

        // ── Annule le paiement 
        private void Annuler(object parameter)
        {
            if (parameter is Window window)
                window.Close();
        }
    }
}