using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Data.Repositories.Interfaces
{
    public class AbsenceRepository : IAbsenceRepository
    {
        private readonly IDbContextFactory<BudgetDbContext> _contextFactory;

        public AbsenceRepository(IDbContextFactory<BudgetDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Absence>> GetAllAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Absences
                .Include(a => a.Transactions)
                .ToListAsync();
        }

        public async Task<List<Absence>> GetByMonthAsync(int year, int month)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Absences
                .Where(a => a.DayOfAbsence.Year == year &&
                            a.DayOfAbsence.Month == month)
                .ToListAsync();
        }

        public async Task AddAsync(Absence entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Absences.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Absence entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Absences.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var absence = await context.Absences.FindAsync(id);
            if (absence != null)
            {
                context.Absences.Remove(absence);
                await context.SaveChangesAsync();
            }
        }

        public async Task<Absence?> GetByIdAsync(int id)
        {
            {
                using var context = _contextFactory.CreateDbContext();
                return await context.Absences.FindAsync(id);
            }
        }
    }
}
