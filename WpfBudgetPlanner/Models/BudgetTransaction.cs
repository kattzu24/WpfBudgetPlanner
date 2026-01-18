using System;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Models
{
    public class BudgetTransaction
    {
        public int BudgetTransactionId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public bool IsRecurring { get; set; } = false;
        public RecurringType RecurringType { get; set; } = RecurringType.None;
        public Month? RecurringMonth { get; set; } = null;
        public string Description { get; set; } = string.Empty;

        public int TransactionCategoryId { get; set; }
        public Category TransactionCategory { get; set; }

        public TransactionType TransactionType { get; set; } = TransactionType.Expense;
        public bool ShouldOnlyShowInPrognosis { get; set; } = false;

    }
}
