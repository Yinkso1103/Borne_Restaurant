using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;


namespace Borne_Restaurant_Complete.Helpers
{
    /// Implémentation de ICommand pour le pattern MVVM
    /// Permet d'exécuter des actions depuis le XAML via le binding
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        /// Crée une nouvelle commande
        /// <param name="execute">Action à exécuter</param>
        /// <param name="canExecute">Condition pour savoir si la commande peut s'exécuter (optionnel)</param>
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// Détermine si la commande peut s'exécuter
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// Exécute la commande
        public void Execute(object? parameter)
        {
            _execute(parameter!);
        }

        /// Événement déclenché quand CanExecute change
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}