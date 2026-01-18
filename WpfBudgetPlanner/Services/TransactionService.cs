using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;
        private readonly IRefreshService _refresh;

        public TransactionService(ITransactionRepository repository, IRefreshService refresh)
        {
            _repository = repository;
            _refresh = refresh;
        }

        public async Task<List<BudgetTransaction>> GetAllTransactionsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AddTransactionAsync(BudgetTransaction transaction)
        {
            await _repository.AddAsync(transaction);
            _refresh.NotifyDataChanged();
        }

        public async Task UpdateTransactionAsync(BudgetTransaction transaction)
        {
            await _repository.UpdateAsync(transaction);
            _refresh.NotifyDataChanged();
        }

        public async Task DeleteTransactionAsync(int transactionId)
        {
            await _repository.DeleteAsync(transactionId);
            _refresh.NotifyDataChanged();
        }

        public async Task<List<BudgetTransaction>> GetIncomesAsync()
        {
            return await _repository.GetByTypeAsync(TransactionType.Income);
        }

        public async Task<List<BudgetTransaction>> GetExpensesAsync()
        {
            return await _repository.GetByTypeAsync(TransactionType.Expense);
        }

        public Task<List<BudgetTransaction>> GetTransactionsByMonthAsync(int month, int year)
        {
            throw new NotImplementedException();
        }
    }
}
