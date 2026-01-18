using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Services
{
    public class AbsenceService : IAbsenceService

    {
        private readonly IAbsenceRepository _repository;

        public AbsenceService(IAbsenceRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Absence>> GetAllAbsencesAsync() => _repository.GetAllAsync();
        public Task AddAbsenceAsync(Absence absence) => _repository.AddAsync(absence);
        public Task UpdateAbsenceAsync(Absence absence) => _repository.UpdateAsync(absence);
        public Task DeleteAbsenceAsync(int absenceId) => _repository.DeleteAsync(absenceId);

        public Task CalculateDeductionAndBenefitAsync(Absence absence)
        {
            return Task.CompletedTask;
        }
    }
}
