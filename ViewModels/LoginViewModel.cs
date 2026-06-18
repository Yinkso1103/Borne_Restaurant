using Borne_Restaurant_Complete.Helpers;
using Borne_Restaurant_Complete.Models;
using Borne_Restaurant_Complete.Services;
using MySqlX.XDevAPI;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Windows.Input;

namespace Borne_Restaurant_Complete.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly DataService _dataService = new DataService();
        private int _tentatives = 0;

        private string _nomUtilisateur = string.Empty;
        public string NomUtilisateur
        {
            get => _nomUtilisateur;
            set => SetProperty(ref _nomUtilisateur, value);
        }

        private string _messageErreur = string.Empty;
        public string MessageErreur
        {
            get => _messageErreur;
            set => SetProperty(ref _messageErreur, value);
        }

        private bool _erreurVisible = false;
        public bool ErreurVisible
        {
            get => _erreurVisible;
            set => SetProperty(ref _erreurVisible, value);
        }

        private bool _boutonActif = true;
        public bool BoutonActif
        {
            get => _boutonActif;
            set => SetProperty(ref _boutonActif, value);
        }

        public Action<Utilisateur>? ConnexionReussie { get; set; }
        public ICommand ConnecterCommand { get; }

        public LoginViewModel()
        {
            ConnecterCommand = new RelayCommand(Connecter);
        }

        private void Connecter(object? parameter)
        {
            string motDePasse = parameter as string ?? string.Empty;
            ErreurVisible = false;

            if (string.IsNullOrWhiteSpace(NomUtilisateur) || string.IsNullOrWhiteSpace(motDePasse))
            {
                AfficherErreur("Veuillez remplir tous les champs.");
                return;
            }

            if (_tentatives >= 5)
            {
                AfficherErreur("Trop de tentatives. Réessayez dans quelques minutes.");
                BoutonActif = false;
                return;
            }

            var utilisateur = _dataService.ObtenirUtilisateur(NomUtilisateur);

            if (utilisateur == null ||
                !BCrypt.Net.BCrypt.Verify(motDePasse, utilisateur.MotDePasseHash))
            {
                _tentatives++;
                AfficherErreur("Nom d'utilisateur ou mot de passe incorrect.");
                return;
            }

            ConnexionReussie?.Invoke(utilisateur);
        }

        private void AfficherErreur(string message)
        {
            MessageErreur = message;
            ErreurVisible = true;
        }
    }
}