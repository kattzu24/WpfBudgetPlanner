using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Services
{
    public interface ITransactionService
    {
        Task<List<BudgetTransaction>> GetAllTransactionsAsync();
        Task AddTransactionAsync(BudgetTransaction transaction);
        Task UpdateTransactionAsync(BudgetTransaction transaction);
        Task DeleteTransactionAsync(int transactionId);
        Task<List<BudgetTransaction>> GetTransactionsByMonthAsync(int month, int year);
        Task<List<BudgetTransaction>> GetIncomesAsync();
        Task<List<BudgetTransaction>> GetExpensesAsync();
    }
}
