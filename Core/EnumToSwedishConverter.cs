using BudgetApp.Models;
using BudgetApp.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace BudgetApp.Core
{
    public class EnumToSwedishConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is RecurrenceType recurrence)
            {
                return recurrence switch
                {
                    RecurrenceType.OneTime => "Enskild",
                    RecurrenceType.Monthly => "Månadsvis",
                    RecurrenceType.Yearly => "Årsvis",
                    _ => recurrence.ToString()
                };
            }

            if (value is EndOption endOption)
            {
                return endOption switch
                {
                    EndOption.UntilFurtherNotice => "Tillsvidare",
                    EndOption.EndDate => "Slutdatum",
                    _ => endOption.ToString()
                };
            }

            if (value is SalaryMode salaryMode)
            {
                return salaryMode switch
                {
                    SalaryMode.Amount => "Belopp",
                    SalaryMode.AnnualSalary => "Årslön",
                    SalaryMode.AnnualHours => "Timlön",
                    _ => salaryMode.ToString()

                };
            }

            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType == typeof(RecurrenceType))
            {
                return value switch
                {
                    "Engångs" => RecurrenceType.OneTime,
                    "Månadsvis" => RecurrenceType.Monthly,
                    "Årsvis" => RecurrenceType.Yearly,
                    _ => RecurrenceType.OneTime
                };
            }

            if (targetType == typeof(EndOption))
            {
                return value switch
                {
                    "Tillsvidare" => EndOption.UntilFurtherNotice,
                    "Slutdatum" => EndOption.EndDate,
                    _ => EndOption.UntilFurtherNotice
                };
            }

            return null;
        }
    }
}
