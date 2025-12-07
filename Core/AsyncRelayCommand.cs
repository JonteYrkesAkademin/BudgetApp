using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BudgetApp.Core
{
    // Simple ICommand implementation for async handlers (wraps Func<object, Task>).
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<object, Task> _execute;
        private readonly Func<object, bool> _canExecute;

        public AsyncRelayCommand(Func<object, Task> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;

        // ICommand.Execute must be void — use async void but catch exceptions so they don't crash the app silently.
        public async void Execute(object parameter)
        {
            try
            {
                await _execute(parameter).ConfigureAwait(false);
            }
            catch (Exception)
            {
                // Optionally log or rethrow on UI thread. Swallowing here keeps behavior consistent with existing try/catch in callers.
                // If you want global error handling, add logging or rethrow to a dispatcher.
                throw;
            }
        }

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}