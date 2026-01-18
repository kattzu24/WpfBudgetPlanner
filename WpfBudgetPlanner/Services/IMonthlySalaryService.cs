using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Services
{
    public interface IMonthlySalaryService
    {

        Task<List<MonthlySalary>> GetAllSalariesAsync();
        Task AddSalaryAsync(MonthlySalary salary);
        Task DeleteSalaryAsync(int id);
        Task UpdateSalaryAsync(MonthlySalary salary);
    }

}
