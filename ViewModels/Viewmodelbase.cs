using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;


namespace Borne_Restaurant_Complete.ViewModels
{
    
    /// Classe de base pour tous les ViewModels
    /// Implémente INotifyPropertyChanged pour notifier l'interface des changements
    
    public class ViewModelBase : INotifyPropertyChanged
    {
        /// Événement déclenché quand une propriété change
        public event PropertyChangedEventHandler? PropertyChanged;

        /// Notifie l'interface qu'une propriété a changé
        /// <param name="propertyName">Nom de la propriété (automatique avec CallerMemberName)</param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// Met à jour une propriété et notifie le changement
        /// <typeparam name="T">Type de la propriété</typeparam>
        /// <param name="field">Champ de stockage</param>
        /// <param name="value">Nouvelle valeur</param>
        /// <param name="propertyName">Nom de la propriété</param>
        /// <returns>True si la valeur a changé</returns>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}