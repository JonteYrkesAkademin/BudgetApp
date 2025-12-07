using BudgetApp.Core;
using BudgetApp.Models;
using BudgetApp.MVVM.ViewModels;
using BudgetApp.MVVM.Views;
using BudgetApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BudgetApp.MVVM.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IDataService _data;

        public ObservableCollection<User> Users { get; } = new();
        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value))
                    _ = LoadUserDataAsync();
            }
        }

        private string _newUserName;
        public string NewUserName
        {
            get => _newUserName;
            set => SetProperty(ref _newUserName, value);
        }

        public ObservableCollection<CategoryInputViewModel> IncomeCategoryInputs { get; } = new();
        public ObservableCollection<CategoryInputViewModel> ExpenseCategoryInputs { get; } = new();

        // Kept for compatibility but right-panel now uses the separated collections below.
        public ObservableCollection<CategorySummaryViewModel> CategorySummaries { get; } = new();

        // New separate collections for presentation
        public ObservableCollection<CategorySummaryViewModel> IncomeCategorySummaries { get; } = new();
        public ObservableCollection<CategorySummaryViewModel> ExpenseCategorySummaries { get; } = new();

        public ObservableCollection<MonthOption> MonthOptions { get; } = new();
        public ObservableCollection<int> YearOptions { get; } = new();
        public EndOption[] EndOptions { get; } = new[] { EndOption.UntilFurtherNotice, EndOption.EndDate };

        private decimal _totalIncome;
        public decimal TotalIncome
        {
            get => _totalIncome;
            set => SetProperty(ref _totalIncome, value);
        }

        private decimal _totalExpenses;
        public decimal TotalExpenses
        {
            get => _totalExpenses;
            set => SetProperty(ref _totalExpenses, value);
        }

        private decimal _totalAmount;
        public decimal TotalAmount
        {
            get => _totalAmount;
            set => SetProperty(ref _totalAmount, value);
        }

        private decimal _balance;
        public decimal Balance
        {
            get => _balance;
            set => SetProperty(ref _balance, value);
        }

        public string TotalIncomeFormatted => TotalIncome.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("sv-SE"));
        public string TotalExpensesFormatted => TotalExpenses.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("sv-SE"));
        public string TotalAmountFormatted => TotalAmount.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("sv-SE"));
        public string BalanceFormatted => Balance.ToString("C", System.Globalization.CultureInfo.GetCultureInfo("sv-SE"));

        public ObservableCollection<int> Years { get; } = new();
        public ObservableCollection<string> Months { get; } = new();

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set => SetProperty(ref _selectedYear, value);
        }

        private string _selectedMonth;
        public string SelectedMonth
        {
            get => _selectedMonth;
            set => SetProperty(ref _selectedMonth, value);
        }

        public ICommand AddTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }
        public ICommand LoadSummaryCommand { get; }
        public ICommand AddUserCommand { get; }

        public MainViewModel(IDataService data)
        {
            _data = data;

            // Använd svensk kultur för att få svenska månadsnamn
            var sv = System.Globalization.CultureInfo.GetCultureInfo("sv-SE");
            var monthNamesArray = sv.DateTimeFormat.MonthNames
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToArray();

            // Periodval för högerpanelen 
            foreach (var m in monthNamesArray) Months.Add(m);
            SelectedMonth = monthNamesArray[DateTime.Now.Month - 1];

            // Slutdatum-val för vänsterpanelen
            MonthOptions.Clear();
            for (int i = 0; i < monthNamesArray.Length; i++)
            {
                MonthOptions.Add(new MonthOption { Value = i + 1, Name = monthNamesArray[i] });
            }

            // Årval för slutdatum: -1 till +10 år från nuvarande år
            var currentYear = DateTime.Now.Year;
            for (int y = currentYear - 1; y <= currentYear + 10; y++) YearOptions.Add(y);

            // Årval för högerpanelen +/- 5 år från nuvarande år
            for (int y = currentYear - 5; y <= currentYear + 5; y++) Years.Add(y);
            SelectedYear = currentYear;

            AddTransactionCommand = new AsyncRelayCommand(async p => await AddTransactionAsync(p));
            DeleteTransactionCommand = new AsyncRelayCommand(async p => await DeleteTransactionAsync(p));
            LoadSummaryCommand = new AsyncRelayCommand(async _ => await LoadSummaryAsync());
            AddUserCommand = new AsyncRelayCommand(async _ => await AddUserAsync());

            _ = InitializeAsync();
        }

        private async Task InitializeAsync()
        {
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                Users.Clear();
                foreach (var u in await _data.GetUsersAsync())
                    Users.Add(u);

                var categories = await _data.GetCategoriesAsync();

                IncomeCategoryInputs.Clear();
                ExpenseCategoryInputs.Clear();

                foreach (var c in categories.Where(c => c.IsIncome))
                    IncomeCategoryInputs.Add(new CategoryInputViewModel(c));

                foreach (var c in categories.Where(c => !c.IsIncome))
                    ExpenseCategoryInputs.Add(new CategoryInputViewModel(c));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte ladda grunddata: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadUserDataAsync()
        {
            if (SelectedUser is null) return;

            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var transactions = await _data.GetTransactionsAsync(SelectedUser.Id);
                var items = transactions.Select(t => new TransactionItemViewModel(t)).ToList();

                foreach (var vm in IncomeCategoryInputs)
                    vm.LoadTransactionsForCategory(items);

                foreach (var vm in ExpenseCategoryInputs)
                    vm.LoadTransactionsForCategory(items);

                await LoadSummaryAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte ladda användardata: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddTransactionAsync(object parameter)
        {
            ErrorMessage = null;  //Globalt felmeddelande

            if (SelectedUser is null)
            {
                ErrorMessage = "Välj användare.";
                return;
            }

            if (parameter is not CategoryInputViewModel catVm)
            {
                ErrorMessage = "Internt fel: ogiltig parameter.";
                return;
            }

            // rensar per-component error
            catVm.ErrorMessage = null;

            var input = catVm.Input;

            var validationError = GetValidationError(input);
            if (validationError is not null)
            {
                catVm.ErrorMessage = validationError;
                return;
            }

            var model = new Transaction
            {
                UserId = SelectedUser.Id,
                CategoryId = catVm.CategoryId,
                Description = input.Description.Trim(),
                Amount = input.Amount,
                Recurrence = input.Recurrence,

                // Datumlogik:
                Date = input.Recurrence == RecurrenceType.OneTime ? input.Date : null,
                StartDate = input.Recurrence == RecurrenceType.OneTime ? DateTime.MinValue : input.StartDate,
                EndOption = input.Recurrence == RecurrenceType.OneTime ? EndOption.UntilFurtherNotice : input.EndOption,
                EndYear = input.Recurrence == RecurrenceType.OneTime ? null : input.EndYear,
                EndMonth = input.Recurrence == RecurrenceType.OneTime ? null : input.EndMonth
            };

            try
            {
                var saved = await _data.AddTransactionAsync(model);
                catVm.Transactions.Add(new TransactionItemViewModel(saved));

                // Nollställ input
                input.Description = "";
                input.Amount = 0;
                input.Recurrence = RecurrenceType.OneTime;
                input.Date = DateTime.Today;
                input.StartDate = DateTime.Today;
                input.EndOption = EndOption.UntilFurtherNotice;
                input.EndYear = null;
                input.EndMonth = null;

                // rensa per-component error
                catVm.ErrorMessage = null;

                await LoadSummaryAsync();
            }
            catch (Exception ex)
            {
                // visar endast error meddelande på berörd komponent
                catVm.ErrorMessage = $"Kunde inte spara transaktionen: {ex.Message}";
            }
        }

        // Validerings och felmeddelanden för transaktionsinput
        private string GetValidationError(TransactionInputViewModel input)
        {
            if (string.IsNullOrWhiteSpace(input.Description)) return "Beskrivning måste fyllas i.";
            if (input.Amount <= 0) return "Belopp måste vara större än noll.";

            switch (input.Recurrence)
            {
                case RecurrenceType.OneTime:
                    if (!input.Date.HasValue) return "Välj datum för enskild transaktion.";
                    break;

                case RecurrenceType.Monthly:
                case RecurrenceType.Yearly:
                    if (input.StartDate == default) return "Startdatum måste anges.";
                    if (input.EndOption == EndOption.EndDate)
                    {
                        if (input.EndYear is null || input.EndMonth is null) return "Välj både slutår och slutmånad.";
                        var endFirstDay = new DateTime(input.EndYear.Value, input.EndMonth.Value, 1);
                        if (endFirstDay < new DateTime(input.StartDate.Year, input.StartDate.Month, 1))
                            return "Slutdatum kan inte vara före startdatum.";
                    }
                    break;
            }

            return null;
        }

        private async Task AddUserAsync()
        {
            ErrorMessage = null;

            var name = (NewUserName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorMessage = "Ange ett namn för ny användare.";
                return;
            }

            // kontroll av dubbletter
            if (Users.Any(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                ErrorMessage = "En användare med det namnet finns redan.";
                return;
            }

            try
            {
                var user = new User { Name = name };
                var saved = await _data.AddUserAsync(user);
                Users.Add(saved);
                SelectedUser = saved;

                NewUserName = string.Empty;
                ErrorMessage = null;

                await LoadUserDataAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte skapa användare: {ex.Message}";
            }
        }

        private async Task DeleteTransactionAsync(object parameter)
        {
            if (parameter is not TransactionItemViewModel item) return;

            try
            {
                await _data.DeleteTransactionAsync(item.Id);

                var targetList = item.IsIncome ? IncomeCategoryInputs : ExpenseCategoryInputs;
                var catVm = targetList.FirstOrDefault(c => c.CategoryName == item.CategoryName);
                catVm?.Transactions.Remove(item);

                await LoadSummaryAsync();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Kunde inte radera transaktionen: {ex.Message}";
            }
        }

        private Task LoadSummaryAsync()
        {
            var monthIndex = Months.IndexOf(SelectedMonth) + 1;
            if (monthIndex < 1 || monthIndex > 12) monthIndex = DateTime.Now.Month;
            var year = SelectedYear;

            decimal incomeTotal = 0m;
            decimal expenseTotal = 0m;

            bool AppliesInMonth(TransactionItemViewModel t, int month, int year)
            {
                var periodStart = new DateTime(year, month, 1);

                switch (t.Recurrence)
                {
                    case RecurrenceType.OneTime:
                        if (!t.Date.HasValue) return false;
                        return t.Date.Value.Year == year && t.Date.Value.Month == month;

                    case RecurrenceType.Monthly:
                        var start = new DateTime(t.StartDate.Year, t.StartDate.Month, 1);
                        var end = t.EndOption == EndOption.EndDate && t.EndYear.HasValue && t.EndMonth.HasValue
                            ? new DateTime(t.EndYear.Value, t.EndMonth.Value, 1)
                            : DateTime.MaxValue;

                        return periodStart >= start && periodStart <= end;

                    case RecurrenceType.Yearly:
                        var startY = new DateTime(t.StartDate.Year, t.StartDate.Month, 1);
                        var endY = t.EndOption == EndOption.EndDate && t.EndYear.HasValue && t.EndMonth.HasValue
                            ? new DateTime(t.EndYear.Value, t.EndMonth.Value, 1)
                            : DateTime.MaxValue;

                        var inRange = periodStart >= startY && periodStart <= endY;
                        var sameMonth = periodStart.Month == t.StartDate.Month;
                        return inRange && sameMonth;

                    default:
                        return false;
                }
            }

            // Rensa och laddar om summeringar
            CategorySummaries.Clear();
            IncomeCategorySummaries.Clear();
            ExpenseCategorySummaries.Clear();

            foreach (var vm in IncomeCategoryInputs)
            {
                var sum = vm.Transactions.Where(t => AppliesInMonth(t, monthIndex, year)).Sum(t => t.Amount);
                if (sum > 0)
                {
                    var cs = new CategorySummaryViewModel(vm.CategoryName, sum, true);
                    CategorySummaries.Add(cs);
                    IncomeCategorySummaries.Add(cs);
                }
                incomeTotal += sum;
            }

            foreach (var vm in ExpenseCategoryInputs)
            {
                var sum = vm.Transactions.Where(t => AppliesInMonth(t, monthIndex, year)).Sum(t => t.Amount);
                if (sum > 0)
                {
                    var cs = new CategorySummaryViewModel(vm.CategoryName, sum, false);
                    CategorySummaries.Add(cs);
                    ExpenseCategorySummaries.Add(cs);
                }
                expenseTotal += sum;
            }

            TotalIncome = incomeTotal;
            TotalExpenses = expenseTotal;
            TotalAmount = incomeTotal + expenseTotal;
            Balance = incomeTotal - expenseTotal;

            OnPropertyChanged(nameof(TotalIncomeFormatted));
            OnPropertyChanged(nameof(TotalExpensesFormatted));
            OnPropertyChanged(nameof(TotalAmountFormatted));
            OnPropertyChanged(nameof(BalanceFormatted));

            return Task.CompletedTask;
        }
    }
}
