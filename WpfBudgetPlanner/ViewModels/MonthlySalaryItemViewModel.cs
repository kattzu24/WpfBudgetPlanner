using System.Globalization;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.ViewModels
{
    public class MonthlySalaryItemViewModel : BaseViewModel
    {
        public event Action? SalaryUpdated;

        public MonthlySalaryItemViewModel() { }

        public MonthlySalaryItemViewModel(MonthlySalary model)
        {
            Id = model.MonthlySalaryId;


            Amount = model.Amount / 0.68m;
            AnnualWorkingTime = model.AnnualWorkingTime;
            WageEarner = model.WageEarner;
        }

        public int? Id { get; set; }

        private decimal amount;
        public decimal Amount
        {
            get => amount;
            set
            {
                if (amount != value)
                {
                    amount = value;
                    annualIncome = amount * 12;

                    OnPropertyChanged(nameof(Amount));
                    OnPropertyChanged(nameof(AmountText));
                    OnPropertyChanged(nameof(AnnualIncome));
                    OnPropertyChanged(nameof(AnnualIncomeText));
                    OnPropertyChanged(nameof(NetSalary));
                    OnPropertyChanged(nameof(NetSalaryText));
                    OnPropertyChanged(nameof(TaxAmount));
                    OnPropertyChanged(nameof(TaxAmountText));

                    SalaryUpdated?.Invoke();
                }
            }
        }

        private decimal annualIncome;
        public decimal AnnualIncome
        {
            get => annualIncome;
            set
            {
                if (annualIncome != value)
                {
                    annualIncome = value;
                    amount = annualIncome / 12;

                    OnPropertyChanged(nameof(AnnualIncome));
                    OnPropertyChanged(nameof(AnnualIncomeText));
                    OnPropertyChanged(nameof(Amount));
                    OnPropertyChanged(nameof(AmountText));
                    OnPropertyChanged(nameof(NetSalary));
                    OnPropertyChanged(nameof(NetSalaryText));
                    OnPropertyChanged(nameof(TaxAmount));
                    OnPropertyChanged(nameof(TaxAmountText));

                    SalaryUpdated?.Invoke();
                }
            }
        }

        public int AnnualWorkingTime { get; set; }
        public string WageEarner { get; set; } = "";

        public string AmountText
        {
            get => Amount.ToString("C0", CultureInfo.GetCultureInfo("sv-SE"));
            set
            {
                if (decimal.TryParse(value, NumberStyles.Currency, CultureInfo.GetCultureInfo("sv-SE"), out var val))
                    Amount = val;
            }
        }

        public string AnnualIncomeText
        {
            get => AnnualIncome.ToString("C0", CultureInfo.GetCultureInfo("sv-SE"));
            set
            {
                if (decimal.TryParse(value, NumberStyles.Currency, CultureInfo.GetCultureInfo("sv-SE"), out var val))
                    AnnualIncome = val;
            }
        }

        public decimal NetSalary => Amount * 0.68m;
        public decimal TaxAmount => Amount - NetSalary;

        public string NetSalaryText => NetSalary.ToString("C0", CultureInfo.GetCultureInfo("sv-SE"));
        public string TaxAmountText => TaxAmount.ToString("C0", CultureInfo.GetCultureInfo("sv-SE"));

        public MonthlySalary ToEntity()
        {
            return new MonthlySalary
            {
                MonthlySalaryId = Id ?? 0,
                Amount = NetSalary,
                AnnualIncome = NetSalary * 12,
                AnnualWorkingTime = AnnualWorkingTime,
                WageEarner = WageEarner
            };
        }
    }
}
