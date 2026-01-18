namespace WpfBudgetPlanner.Services
{
    public interface IRefreshService
    {

        event Action? DataChanged;
        void NotifyDataChanged();

    }
}
