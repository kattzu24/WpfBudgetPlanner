using WpfBudgetPlanner.Models;

namespace WpfBudgetPlanner.Services
{
    public interface IAbsenceService
    {
        Task<List<Absence>> GetAllAbsencesAsync();
        Task AddAbsenceAsync(Absence absence);
        Task UpdateAbsenceAsync(Absence absence);
        Task DeleteAbsenceAsync(int absenceId);
        Task CalculateDeductionAndBenefitAsync(Absence absence);
    }
}
