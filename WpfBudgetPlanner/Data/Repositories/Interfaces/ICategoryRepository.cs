using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetByTypeAsync(TransactionType type);
        Task<List<Category>> GetAllAsync();
    }
}
