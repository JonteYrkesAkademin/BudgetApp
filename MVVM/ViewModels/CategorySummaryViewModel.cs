using BudgetApp.Core;
using System.Globalization;

namespace BudgetApp.MVVM.ViewModels
{
    public class CategorySummaryViewModel : ObservableObject
    {
        public string CategoryName { get; }
        public decimal TotalAmount { get; }
        public bool IsIncome { get; }

        public string TotalAmountFormatted => TotalAmount.ToString("C", CultureInfo.GetCultureInfo("sv-SE"));

        public string SignedAmountFormatted
            => (IsIncome ? "+" : "-") + TotalAmount.ToString("C", CultureInfo.GetCultureInfo("sv-SE"));

        public CategorySummaryViewModel(string categoryName, decimal totalAmount, bool isIncome)
        {
            CategoryName = categoryName;
            TotalAmount = totalAmount;
            IsIncome = isIncome;
        }
    }
}
