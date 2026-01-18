using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{

        public interface IAbsenceRepository : IRepository<Absence>
        {
            Task<List<Absence>> GetByMonthAsync(int year, int month);
             Task<List<Absence>> GetAllAsync();
    }
}
