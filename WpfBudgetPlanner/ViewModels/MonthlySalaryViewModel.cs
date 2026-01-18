using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfBudgetPlanner.Command;
using WpfBudgetPlanner.Services;
using WpfBudgetPlanner.ViewModels;

public class MonthlySalaryViewModel : BaseViewModel
{
    private readonly IMonthlySalaryService _salaryService;

    public ObservableCollection<MonthlySalaryItemViewModel> Salaries { get; } = new();

    private MonthlySalaryItemViewModel? selectedSalary;
    public MonthlySalaryItemViewModel? SelectedSalary
    {
        get => selectedSalary;
        set { selectedSalary = value; OnPropertyChanged(); }
    }

    private MonthlySalaryItemViewModel newSalary = new();
    public MonthlySalaryItemViewModel NewSalary
    {
        get => newSalary;
        set { newSalary = value; OnPropertyChanged(); }
    }
    public Visibility FormVisibility => IsAddVisible ? Visibility.Visible : Visibility.Collapsed;
    private bool isAddVisible;
    public bool IsAddVisible
    {
        get => isAddVisible;
        set { isAddVisible = value; OnPropertyChanged();
            OnPropertyChanged(nameof(FormVisibility));
        }
    }

    public ICommand ShowAddCommand { get; }
    public ICommand SaveNewSalaryCommand { get; }
    public ICommand CancelAddCommand { get; }
    public ICommand DeleteCommand { get; }

    public MonthlySalaryViewModel(IMonthlySalaryService salaryService)
    {
        _salaryService = salaryService;

        ShowAddCommand = new RelayCommand(_ => ShowAdd());
        SaveNewSalaryCommand = new RelayCommand(async _ => await SaveNewSalary());
        CancelAddCommand = new RelayCommand(_ => CancelAdd());
        DeleteCommand = new RelayCommand(async _ => await DeleteAsync());

        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        Salaries.Clear();
        var list = await _salaryService.GetAllSalariesAsync();
        foreach (var s in list)
            Salaries.Add(new MonthlySalaryItemViewModel(s));
    }

    private void ShowAdd() => IsAddVisible = true;
    private void CancelAdd() => IsAddVisible = false;

    private async Task SaveNewSalary()
    {
        await _salaryService.AddSalaryAsync(NewSalary.ToEntity());
        NewSalary = new MonthlySalaryItemViewModel();
        IsAddVisible = false;
        await LoadAsync(); 
    }

    private async Task DeleteAsync()
    {
        if (SelectedSalary == null) return;
        await _salaryService.DeleteSalaryAsync(SelectedSalary.Id!.Value);
        await LoadAsync();
    }
}
