using System.Collections.Generic;
using System.Threading.Tasks;
using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Services
{
    public class MonthlySalaryService : IMonthlySalaryService
    {
        private readonly IMonthlySalaryRepository _repository;
        private readonly IRefreshService _refresh;

        public MonthlySalaryService(IMonthlySalaryRepository repository, IRefreshService refresh)
        {
            _repository = repository;
            _refresh = refresh;
        }

        public async Task<List<MonthlySalary>> GetAllSalariesAsync()
            => await _repository.GetAllAsync();

        public async Task AddSalaryAsync(MonthlySalary salary)
        {
            await _repository.AddAsync(salary);
            _refresh.NotifyDataChanged();
        }

        public async Task DeleteSalaryAsync(int id)
        {
            await _repository.DeleteAsync(id);
            _refresh.NotifyDataChanged();
        }

        public async Task UpdateSalaryAsync(MonthlySalary salary)
        {
            await _repository.UpdateAsync(salary);
            _refresh.NotifyDataChanged();
        }
    }
}
