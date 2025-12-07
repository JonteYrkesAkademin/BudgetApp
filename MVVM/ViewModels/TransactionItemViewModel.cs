using BudgetApp.Core;
using BudgetApp.Models;
using System.Globalization;

namespace BudgetApp.MVVM.ViewModels
{
    public class TransactionItemViewModel : ObservableObject
    {
        public int Id { get; }
        public string Description { get; }
        public decimal Amount { get; }
        public RecurrenceType Recurrence { get; }

        public DateTime? Date { get; }
        public DateTime StartDate { get; }
        public EndOption EndOption { get; }
        public int? EndYear { get; }
        public int? EndMonth { get; }

        public string CategoryName { get; }
        public bool IsIncome { get; }

        public string AmountFormatted => Amount.ToString("C", CultureInfo.GetCultureInfo("sv-SE"));

        public string StartDateFormatted
        {
            get
            {
                if (Recurrence == RecurrenceType.OneTime && Date.HasValue)
                    return Date.Value.ToString("yyyy-MM-dd");
                if (StartDate != DateTime.MinValue)
                    return StartDate.ToString("yyyy-MM-dd");
                return "";
            }
        }

        public string DateFormatted
        {
            get
            {
                if (Recurrence == RecurrenceType.OneTime && Date.HasValue)
                    return Date.Value.ToString("yyyy-MM-dd");
                if (StartDate != DateTime.MinValue)
                    return StartDate.ToString("yyyy-MM-dd");
                return "";
            }
        }

        public string EndDateFormatted
        {
            get
            {
                // Tom cell vid engångstransaktioner
                if (Recurrence == RecurrenceType.OneTime)
                    return "";

                if (EndOption == EndOption.UntilFurtherNotice) return "Tillsvidare";
                if (EndYear.HasValue && EndMonth.HasValue)
                    return $"{EndYear.Value}-{EndMonth.Value:D2}";
                return "";
            }
        }

        public TransactionItemViewModel(Transaction t)
        {
            Id = t.Id;
            Description = t.Description;
            Amount = t.Amount;
            Recurrence = t.Recurrence;
            Date = t.Date;
            StartDate = t.StartDate;
            EndOption = t.EndOption;
            EndYear = t.EndYear;
            EndMonth = t.EndMonth;
            CategoryName = t.Category?.Name ?? "";
            IsIncome = t.Category?.IsIncome ?? false;
        }
    }
}
