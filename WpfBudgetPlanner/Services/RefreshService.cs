using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfBudgetPlanner.Services
{
    public class RefreshService : IRefreshService
    {
        public event Action? DataChanged;

        public void NotifyDataChanged()
        {
            DataChanged?.Invoke();
        }
    }
}
