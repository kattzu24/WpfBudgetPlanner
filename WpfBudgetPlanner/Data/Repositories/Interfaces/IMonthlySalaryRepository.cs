using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
        public interface IMonthlySalaryRepository : IRepository<MonthlySalary>
        {
            Task<MonthlySalary?> GetCurrentAsync();
            Task<List<MonthlySalary>> GetAllAsync();
    }
    
}
