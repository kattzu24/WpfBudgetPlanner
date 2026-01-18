using System.Windows;
using System.Windows.Controls;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Services;
using WpfBudgetPlanner.ViewModels;

namespace WpfBudgetPlanner.Views
{
    public partial class MainWindow : Window
    {
        private readonly MonthlySalaryViewModel _monthlySalaryVM;
        private readonly TransactionViewModel _transactionVM;
        private readonly AbsenceViewModel _absenceVM;
        private readonly CategoryViewModel _categoryVM;
        private readonly PrognosisViewModel _prognosisVM;

        private bool _isLoaded = false;

        public MainWindow(
            MonthlySalaryViewModel monthlySalaryVM,
            AbsenceViewModel absenceVM,
            CategoryViewModel categoryVM,
            PrognosisViewModel prognosisVM,
            ITransactionService transactionService,
            ICategoryService categoryService)
        {
            InitializeComponent();

            _monthlySalaryVM = monthlySalaryVM;
            _absenceVM = absenceVM;
            _categoryVM = categoryVM;
            _prognosisVM = prognosisVM;


            _transactionVM = new TransactionViewModel(transactionService, categoryService);

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;


            await _transactionVM.InitializeAsync(TransactionType.Expense);


            MonthlySalaryControl.DataContext = _monthlySalaryVM;
            TransactionControl.DataContext = _transactionVM;
            AbsenceControl.DataContext = _absenceVM;
            CategoryControl.DataContext = _categoryVM;
            PrognosisControl.DataContext = _prognosisVM;


            var tasks = new List<Task>
    {
        _monthlySalaryVM.LoadAsync(),
        _absenceVM.LoadAbsencesAsync(),
        _categoryVM.LoadCategoriesAsync(),
        _prognosisVM.RefreshPrognosisAsync()
    };

            await Task.WhenAll(tasks);
        }


        private void NavigationTab_Checked(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded) return;

            if (sender is not RadioButton rb || rb.Tag is null) return;

            MonthlySalaryControl.Visibility = Visibility.Collapsed;
            TransactionControl.Visibility = Visibility.Collapsed;
            AbsenceControl.Visibility = Visibility.Collapsed;
            CategoryControl.Visibility = Visibility.Collapsed;
            PrognosisControl.Visibility = Visibility.Collapsed;

            switch (rb.Tag.ToString())
            {
                case "MonthlySalary": MonthlySalaryControl.Visibility = Visibility.Visible; break;
                case "Transactions": TransactionControl.Visibility = Visibility.Visible; break;
                case "Absence": AbsenceControl.Visibility = Visibility.Visible; break;
                case "Category": CategoryControl.Visibility = Visibility.Visible; break;
                case "Prognosis": PrognosisControl.Visibility = Visibility.Visible; break;
            }
        }
    }
}
