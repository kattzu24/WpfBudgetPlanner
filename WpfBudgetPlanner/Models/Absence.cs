using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Models
{
    public class Absence
    {
        public int AbsenceId { get; set; }
        public AbsenceType Type { get; set; }
        public DateOnly DayOfAbsence { get; set; }
        public decimal CalculatedDeduction { get; set; }
        public decimal CalculatedBenefit { get; set; }
        public string AbsentPerson { get; set; } = string.Empty;
        public List<BudgetTransaction> Transactions { get; set; } = new List<BudgetTransaction>();
    }
}
