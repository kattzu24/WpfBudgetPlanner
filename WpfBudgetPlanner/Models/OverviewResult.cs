using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBudgetPlanner.Models
{
    public class OverviewResult
    {
        public string MonthName { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Forecast { get; set; }
    }
}
