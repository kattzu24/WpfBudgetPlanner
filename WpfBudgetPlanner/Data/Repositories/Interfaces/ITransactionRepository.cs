using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        Task<BudgetTransaction> GetByIdAsync(int id);
        Task<List<BudgetTransaction>> GetAllAsync();
        Task AddAsync(BudgetTransaction transaction);
        Task UpdateAsync(BudgetTransaction transaction);
        Task DeleteAsync(int id);
        Task<List<BudgetTransaction>> GetTransactionsByMonthAsync(int month, int year);

        Task<List<BudgetTransaction>> GetByTypeAsync(TransactionType type);
        Task DeleteRecurringAsync(int transactionId);
    }
}
