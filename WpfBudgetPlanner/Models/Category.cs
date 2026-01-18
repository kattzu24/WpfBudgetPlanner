using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.ViewModels;

namespace WpfBudgetPlanner.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public TransactionType TransactionType { get; set; } = TransactionType.Expense;
        public string TransactionTypeName => CategoryViewModel.TransactionTypeNames[TransactionType];
    }
}
