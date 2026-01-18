using System.Windows.Controls;
using WpfBudgetPlanner.Models.Enums;
using WpfBudgetPlanner.ViewModels;

namespace WpfBudgetPlanner.Views
{
    public partial class TransactionView : UserControl
    {
        public TransactionView()
        {
            InitializeComponent();
        }

        public TransactionView(TransactionViewModel vm, TransactionType type) : this()
        {
            DataContext = vm;

            Loaded += async (_, __) =>
            {
                await vm.InitializeAsync(type);
            };
        }
    }
}
