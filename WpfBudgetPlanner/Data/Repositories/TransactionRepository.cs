using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Data.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly IDbContextFactory<BudgetDbContext> _contextFactory;

        public TransactionRepository(IDbContextFactory<BudgetDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<BudgetTransaction>> GetAllAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Transactions
                .Include(t => t.TransactionCategory) // ← viktiga Include!
                .ToListAsync();
        }

        public async Task AddAsync(BudgetTransaction transaction)
        {
            System.Diagnostics.Debug.WriteLine("=== DEBUG TRANSACTION ===");
            System.Diagnostics.Debug.WriteLine("CategoryId: " + transaction.TransactionCategoryId);
            System.Diagnostics.Debug.WriteLine("Category object null? " + (transaction.TransactionCategory == null));

            using var context = _contextFactory.CreateDbContext();
            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BudgetTransaction transaction)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Transactions.Update(transaction);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();

            // Hämta transaktionen från samma context
            var transaction = await context.Transactions
                                           .FirstOrDefaultAsync(t => t.BudgetTransactionId == id);

            if (transaction == null)
                return; // Redan borttagen, ingen åtgärd behövs

            context.Transactions.Remove(transaction);
            await context.SaveChangesAsync();
        }


        public async Task<List<BudgetTransaction>> GetTransactionsByMonthAsync(int month, int year)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Transactions
                .Include(t => t.TransactionCategory) // ← Include här också
                .Where(t => t.Date.Month == month && t.Date.Year == year)
                .ToListAsync();
        }

        public async Task<List<BudgetTransaction>> GetByTypeAsync(TransactionType type)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Transactions
                .Include(t => t.TransactionCategory)
                .Where(t => t.TransactionType == type)
                .ToListAsync();
        }
        public async Task<BudgetTransaction> GetByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Transactions
                .Include(t => t.TransactionCategory)
                .FirstOrDefaultAsync(t => t.BudgetTransactionId == id);
        }

        public async Task DeleteRecurringAsync(int transactionId)
        {
            using var context = _contextFactory.CreateDbContext();

            // Hämta alla instanser av återkommande transaktionen
            var transactions = await context.Transactions
                .Where(t => t.BudgetTransactionId == transactionId || (t.IsRecurring && t.BudgetTransactionId == transactionId))
                .ToListAsync();

            if (!transactions.Any()) return;

            context.Transactions.RemoveRange(transactions);
            await context.SaveChangesAsync();
        }

    }
}
