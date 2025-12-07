using BudgetApp.Core;
using BudgetApp.Models;
using BudgetApp.MVVM.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace BudgetApp.MVVM.ViewModels
{
    public class CategoryInputViewModel : ViewModelBase
    {
        public int CategoryId { get; }
        public string CategoryName { get; }
        public bool IsIncome { get; }

        public TransactionInputViewModel Input { get; } = new TransactionInputViewModel();

        // Per-komponent felmeddelande (visas endast i denna kategori)
        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        // Recurrence alternativ (binds till ComboBox)
        public RecurrenceType[] RecurrenceOptions { get; } =
            new[] { RecurrenceType.OneTime, RecurrenceType.Monthly, RecurrenceType.Yearly };

        // Salary modes för Lön kategorin
        public SalaryMode[] SalaryModes { get; } = (SalaryMode[])Enum.GetValues(typeof(SalaryMode));

        // Lista av existerande transaktioner i denna kategori (för vald användare)
        public ObservableCollection<TransactionItemViewModel> Transactions { get; } =
            new ObservableCollection<TransactionItemViewModel>();

        public CategoryInputViewModel(Category category)
        {
            CategoryId = category.Id;
            CategoryName = category.Name;
            IsIncome = category.IsIncome;
        }

        public void LoadTransactionsForCategory(IEnumerable<TransactionItemViewModel> allTransactions)
        {
            Transactions.Clear();
            foreach (var t in allTransactions.Where(x => x.CategoryName == CategoryName))
                Transactions.Add(t);
        }
    }
}

