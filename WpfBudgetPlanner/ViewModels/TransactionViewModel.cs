using System.Collections.ObjectModel;
using System.Windows.Input;
using WpfBudgetPlanner.Command;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Services;

namespace WpfBudgetPlanner.ViewModels
{
    public class TransactionViewModel : BaseViewModel
    {
        private readonly ITransactionService _transactionService;
        private readonly ICategoryService _categoryService;

        public TransactionType TransactionType { get; private set; }

        public ObservableCollection<BudgetTransaction> Transactions { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        private BudgetTransaction _newTransaction = new();
        public BudgetTransaction NewTransaction
        {
            get => _newTransaction;
            set
            {
                _newTransaction = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DateProxy));
                OnPropertyChanged(nameof(AmountProxy));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public decimal AmountProxy
        {
            get => NewTransaction.Amount;
            set
            {
                if (NewTransaction.Amount != value)
                {
                    NewTransaction.Amount = value;
                    OnPropertyChanged();
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private BudgetTransaction _selectedTransaction;
        public BudgetTransaction SelectedTransaction
        {
            get => _selectedTransaction;
            set
            {
                _selectedTransaction = value;
                OnPropertyChanged();
            }
        }

        private Category _selectedCategory;
        public Category SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();

                if (value != null)
                {
                    NewTransaction.TransactionCategoryId = value.CategoryId;
                    NewTransaction.TransactionType = value.TransactionType;
                }

                CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? DateProxy
        {
            get => NewTransaction.Date == default ? null : NewTransaction.Date.ToDateTime(TimeOnly.MinValue);
            set
            {
                if (value.HasValue)
                    NewTransaction.Date = DateOnly.FromDateTime(value.Value);

                OnPropertyChanged();
            }
        }

        public ICommand AddTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }

        public TransactionViewModel(
            ITransactionService transactionService,
            ICategoryService categoryService)
        {
            _transactionService = transactionService;
            _categoryService = categoryService;

            AddTransactionCommand = new RelayCommand(
                async _ => await AddTransactionAsync(),
                _ => CanAddTransaction()
            );

            DeleteTransactionCommand = new RelayCommand(async _ => await DeleteTransactionAsync());

            _categoryService.CategoriesChanged += async () => await LoadCategoriesAsync();
        }


        public async Task InitializeAsync(TransactionType type)
        {
            TransactionType = type;

            await LoadCategoriesAsync();
            await LoadTransactionsAsync();
        }


        private async Task LoadCategoriesAsync()
        {
            Categories.Clear();

            var cats = await _categoryService.GetAllCategoriesAsync();

            {
                foreach (var c in cats.Where(c => c.TransactionType == TransactionType))
                    Categories.Add(c);
            }
        }


        private async Task LoadTransactionsAsync()
        {
            Transactions.Clear();

            var all = await _transactionService.GetAllTransactionsAsync();
            var filtered = all.Where(t => t.TransactionType == TransactionType);

            {
                foreach (var t in filtered.OrderBy(t => t.Date))
                    Transactions.Add(t);
            }
        }


        private bool CanAddTransaction()
        {
            return SelectedCategory != null && NewTransaction.Amount > 0m;
        }


        private async Task AddTransactionAsync()
        {
            if (SelectedCategory == null)
                return;

            if (NewTransaction.Date == default)
                NewTransaction.Date = DateOnly.FromDateTime(DateTime.Today);

            NewTransaction.TransactionType = TransactionType;

            await _transactionService.AddTransactionAsync(NewTransaction);
            await LoadTransactionsAsync();

            NewTransaction = new BudgetTransaction();
            SelectedCategory = null;
        }


        private async Task DeleteTransactionAsync()
        {
            if (SelectedTransaction == null)
                return;

            await _transactionService.DeleteTransactionAsync(SelectedTransaction.BudgetTransactionId);
            await LoadTransactionsAsync();
        }
    }
}
