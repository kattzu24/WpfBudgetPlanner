using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public event Action? CategoriesChanged;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Category>> GetAllCategoriesAsync()
            => _repository.GetAllAsync();

        public Task<List<Category>> GetCategoriesByTypeAsync(TransactionType type)
            => _repository.GetByTypeAsync(type);

        public async Task AddCategoryAsync(Category category)
        {
            await _repository.AddAsync(category);
            CategoriesChanged?.Invoke();
        }

        public async Task UpdateCategoryAsync(Category category)
        {
            await _repository.UpdateAsync(category);
            CategoriesChanged?.Invoke();
        }

        public async Task DeleteCategoryAsync(int categoryId)
        {
            await _repository.DeleteAsync(categoryId);
            CategoriesChanged?.Invoke();
        }
    }
}
