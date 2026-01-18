using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
    public class MonthlySalaryRepository : IMonthlySalaryRepository
    {
        private readonly IDbContextFactory<BudgetDbContext> _contextFactory;

        public MonthlySalaryRepository(IDbContextFactory<BudgetDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<MonthlySalary>> GetAllAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.MonthlySalaries.ToListAsync();
        }

        public async Task<MonthlySalary?> GetCurrentAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.MonthlySalaries.FirstOrDefaultAsync();
        }

        public async Task AddAsync(MonthlySalary entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.MonthlySalaries.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MonthlySalary entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.MonthlySalaries.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var salary = await context.MonthlySalaries.FindAsync(id);
            if (salary != null)
            {
                context.MonthlySalaries.Remove(salary);
                await context.SaveChangesAsync();
            }
        }

        public async Task<MonthlySalary?> GetByIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.MonthlySalaries.FindAsync(id);
        }
    }
}
