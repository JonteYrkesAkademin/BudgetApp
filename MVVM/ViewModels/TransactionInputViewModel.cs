using BudgetApp.Core;
using BudgetApp.Models;
using System;

namespace BudgetApp.MVVM.ViewModels
{
    public class TransactionInputViewModel : ObservableObject
    {
        private string _description;
        private decimal _amount;
        private RecurrenceType _recurrence = RecurrenceType.OneTime;

        private DateTime? _date = DateTime.Today;

        private DateTime _startDate = DateTime.Today;
        private EndOption _endOption = EndOption.UntilFurtherNotice;
        private int? _endYear;
        private int? _endMonth;

        private SalaryMode _salaryMode = SalaryMode.Amount;
        private decimal? _annualIncome;
        private decimal _hourlyWage;
        private decimal _annualHours;

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public decimal Amount
        {
            get => _amount;
            set => SetProperty(ref _amount, value);
        }

        public RecurrenceType Recurrence
        {
            get => _recurrence;
            set => SetProperty(ref _recurrence, value);
        }

        public DateTime? Date
        {
            get => _date;
            set => SetProperty(ref _date, value);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public EndOption EndOption
        {
            get => _endOption;
            set => SetProperty(ref _endOption, value);
        }

        public int? EndYear
        {
            get => _endYear;
            set => SetProperty(ref _endYear, value);
        }

        public int? EndMonth
        {
            get => _endMonth;
            set => SetProperty(ref _endMonth, value);
        }

        // Bestämmer hur användaren matar in lönetransaktioner
        public SalaryMode SalaryMode
        {
            get => _salaryMode;
            set
            {
                if (SetProperty(ref _salaryMode, value))
                {
                    // Tvinga månadsvis intervall för AnnualSalary och AnnualHours
                    if (_salaryMode == SalaryMode.AnnualSalary || _salaryMode == SalaryMode.AnnualHours)
                        Recurrence = RecurrenceType.Monthly;

                    RecalculateAmount();
                    OnPropertyChanged(nameof(IsAmountEditable));
                }
            }
        }

        // För AnnualSalary mode: årslön
        public decimal? AnnualIncome
        {
            get => _annualIncome;
            set
            {
                if (SetProperty(ref _annualIncome, value))
                    RecalculateAmount();
            }
        }

        // För AnnualHours mode: timlön
        public decimal HourlyWage
        {
            get => _hourlyWage;
            set
            {
                if (SetProperty(ref _hourlyWage, value))
                    RecalculateAmount();
            }
        }

        // För AnnualHours mode: årliga arbetstimmar
        public decimal AnnualHours
        {
            get => _annualHours;
            set
            {
                if (SetProperty(ref _annualHours, value))
                    RecalculateAmount();
            }
        }

        // Helper used by XAML to make Amount textbox editable only in Amount mode
        public bool IsAmountEditable => SalaryMode == SalaryMode.Amount;

        private void RecalculateAmount()
        {
            // Only compute when required
            switch (SalaryMode)
            {
                case SalaryMode.AnnualSalary:
                    if (AnnualIncome.HasValue)
                        Amount = Math.Round(AnnualIncome.Value / 12m, 2);
                    break;

                case SalaryMode.AnnualHours:
                    if (HourlyWage > 0 && AnnualHours > 0)
                        Amount = Math.Round((HourlyWage * AnnualHours) / 12m, 2);
                    break;

                case SalaryMode.Amount:
                default:
                    // leave Amount as entered by user
                    break;
            }

            // notify that Amount changed (SetProperty already does this when actual set executed)
            OnPropertyChanged(nameof(Amount));
        }
    }
}
