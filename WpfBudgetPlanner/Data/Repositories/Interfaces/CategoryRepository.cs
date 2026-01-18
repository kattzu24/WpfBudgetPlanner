using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbContextFactory<BudgetDbContext> _contextFactory;

        public CategoryRepository(IDbContextFactory<BudgetDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.ToListAsync();
        }

        public async Task<List<Category>> GetByTypeAsync(TransactionType type)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories
                .Where(c => c.TransactionType == type)
                .ToListAsync();
        }

        public async Task AddAsync(Category entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Categories.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Categories.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var category = await context.Categories.FindAsync(id);

            if (category == null)
                return;

            // Kolla om det finns transaktioner kopplade
            bool hasTransactions = await context.Transactions
                .AnyAsync(t => t.TransactionCategoryId == id);

            if (hasTransactions)
                throw new InvalidOperationException("Kan inte ta bort kategorin eftersom det finns transaktioner kopplade.");

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Categories.FindAsync(id);
        }
    }
}
