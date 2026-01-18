using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Services
{
    public interface ICategoryService
    {
        event Action CategoriesChanged;

        Task<List<Category>> GetAllCategoriesAsync();
        Task<List<Category>> GetCategoriesByTypeAsync(TransactionType type);
        Task AddCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);
        Task DeleteCategoryAsync(int categoryId);
    }
}
