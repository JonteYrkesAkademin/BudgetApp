using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Data;

namespace BudgetApp.Core
{
    public class IntToMonthNameSvConverter : IValueConverter
    {
        private static readonly string[] Names = CultureInfo.GetCultureInfo("sv-SE")
            .DateTimeFormat.MonthNames
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .ToArray();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int v && v >= 1 && v <= 12) return Names[v - 1];
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s)
            {
                var idx = Array.FindIndex(Names, n => string.Equals(n, s, StringComparison.OrdinalIgnoreCase));
                return idx >= 0 ? idx + 1 : null;
            }
            return null;
        }
    }
}
