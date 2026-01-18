using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBudgetPlanner.Models
{
    public class MonthlySalary
    {
        public int MonthlySalaryId { get; set; }
        public decimal AnnualIncome { get; set; }
        public int AnnualWorkingTime { get; set; }
        public decimal Amount { get; set; }
        public string? WageEarner { get; set; }
        public int? BudgetTransactionId { get; set; }
        public BudgetTransaction? Transaction { get; set; }
    }
}
