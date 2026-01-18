using System.Collections.ObjectModel;
using System.Globalization;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Services;
using WpfBudgetPlanner.ViewModels;

public class PrognosisViewModel : BaseViewModel
{
    private readonly IRefreshService _refreshService;

    private readonly IMonthlySalaryService _salaryService;
    private readonly ITransactionService _transactionService;

    public ObservableCollection<MonthlySalaryItemViewModel> Salaries { get; } = new();
    public ObservableCollection<BudgetTransaction> Transactions { get; } = new();
    public ObservableCollection<OverviewResult> MonthlyPrognosis { get; } = new();

    public decimal TotalIncome { get; private set; }
    public decimal TotalExpenses { get; private set; }
    public decimal MonthlyBalance { get; private set; }

    public bool UseNetSalary { get; set; } = true;

    public PrognosisViewModel(
        IMonthlySalaryService salaryService,
        ITransactionService transactionService,
        IRefreshService refreshService)
    {
        _salaryService = salaryService;
        _transactionService = transactionService;
        _refreshService = refreshService;

        _refreshService.DataChanged += OnDataChanged;

        _ = RefreshPrognosisAsync();
    }
    private async void OnDataChanged()
    {
        await RefreshPrognosisAsync();
    }


    public async Task RefreshPrognosisAsync()
    {

        Salaries.Clear();
        var salaries = await _salaryService.GetAllSalariesAsync();
        foreach (var s in salaries)
        {
            Salaries.Add(new MonthlySalaryItemViewModel(s));
        }


        Transactions.Clear();
        var transactions = await _transactionService.GetAllTransactionsAsync();
        foreach (var t in transactions)
        {
            Transactions.Add(t);
        }

        await UpdatePrognosisAsync();
    }

    private Task UpdatePrognosisAsync()
    {
        MonthlyPrognosis.Clear();
        int currentYear = DateTime.Today.Year;

        var culture = CultureInfo.CurrentCulture;

        for (int month = 1; month <= 12; month++)
        {
            decimal monthlySalarySum = UseNetSalary
                ? Salaries.Sum(s => s.NetSalary)
                : Salaries.Sum(s => s.Amount);

            decimal monthlyIncome = Transactions
                .Where(t => t.TransactionType == TransactionType.Income && OccursInMonth(t, month, currentYear))
                .Sum(t => t.Amount);

            decimal monthlyExpenses = Transactions
                .Where(t => t.TransactionType == TransactionType.Expense && OccursInMonth(t, month, currentYear))
                .Sum(t => t.Amount);

            var monthName = culture.DateTimeFormat.GetMonthName(month);
            monthName = culture.TextInfo.ToTitleCase(monthName.ToLower());

            MonthlyPrognosis.Add(new OverviewResult
            {
                MonthName = monthName,
                TotalIncome = monthlySalarySum + monthlyIncome,
                TotalExpenses = monthlyExpenses,
                Forecast = monthlySalarySum + monthlyIncome - monthlyExpenses
            });
        }

        TotalIncome = MonthlyPrognosis.Sum(m => m.TotalIncome);
        TotalExpenses = MonthlyPrognosis.Sum(m => m.TotalExpenses);
        MonthlyBalance = TotalIncome - TotalExpenses;

        OnPropertyChanged(nameof(MonthlyPrognosis));
        OnPropertyChanged(nameof(TotalIncome));
        OnPropertyChanged(nameof(TotalExpenses));
        OnPropertyChanged(nameof(MonthlyBalance));

        return Task.CompletedTask;
    }


    private bool OccursInMonth(BudgetTransaction t, int month, int year)
    {
        var firstOfMonth = DateOnly.FromDateTime(new DateTime(year, month, 1));

        switch (t.RecurringType)
        {
            case RecurringType.None:
                return t.Date.Year == year && t.Date.Month == month;

            case RecurringType.Monthly:
                return t.Date <= firstOfMonth;

            case RecurringType.Yearly:
                return t.RecurringMonth.HasValue
                       && (int)t.RecurringMonth.Value == month
                       && t.Date.Year <= year;

            default:
                return false;
        }
    }
}



