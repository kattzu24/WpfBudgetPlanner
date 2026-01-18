using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using WpfBudgetPlanner.Command;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Services;

namespace WpfBudgetPlanner.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        private readonly ICategoryService _categoryService;

        public ObservableCollection<Category> Categories { get; set; } = new();

        private Category? _selectedCategory;
        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
            }
        }
        public static readonly Dictionary<TransactionType, string> TransactionTypeNames = new()
        {
               { TransactionType.Income, "Inkomst" },
               { TransactionType.Expense, "Utgift" }
        };


        private Category _newCategory = new();
        public Category NewCategory
        {
            get => _newCategory;
            set
            {
                _newCategory = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadCategoriesCommand { get; }
        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }

        public CategoryViewModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;

            LoadCategoriesCommand = new RelayCommand(async _ => await LoadCategoriesAsync());
            AddCategoryCommand = new RelayCommand(async _ => await AddCategoryAsync());
            DeleteCategoryCommand = new RelayCommand(async _ => await DeleteCategoryAsync());

            _ = LoadCategoriesAsync();
        }

        public async Task LoadCategoriesAsync()
        {
            var list = await _categoryService.GetAllCategoriesAsync();
            Categories.Clear();
            foreach (var c in list)
                Categories.Add(c);
        }

        public async Task AddCategoryAsync()
        {
            if (string.IsNullOrWhiteSpace(NewCategory.Name))
            {
                MessageBox.Show("Fyll i ett namn för kategorin.", "Fel", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _categoryService.AddCategoryAsync(NewCategory);
                Categories.Add(NewCategory);      
                NewCategory = new Category();     
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kunde inte lägga till kategorin:\n" + ex.Message, "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task DeleteCategoryAsync()
        {
            if (SelectedCategory == null)
                return;

            try
            {
                await _categoryService.DeleteCategoryAsync(SelectedCategory.CategoryId);
                Categories.Remove(SelectedCategory);
                SelectedCategory = null; // reset selection
            }
            catch (InvalidOperationException ex)
            {
                // Visa användarvänligt felmeddelande om kategorin används
                MessageBox.Show(ex.Message, "Kan inte ta bort kategori", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ett oväntat fel inträffade:\n" + ex.Message, "Fel", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
