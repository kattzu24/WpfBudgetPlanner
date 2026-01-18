using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using WpfBudgetPlanner.Data;
using WpfBudgetPlanner.Data.Repositories;
using WpfBudgetPlanner.Data.Repositories.Interfaces;
using WpfBudgetPlanner.Services;
using WpfBudgetPlanner.ViewModels;
using WpfBudgetPlanner.Views;

namespace WpfBudgetPlanner
{
    public partial class App : Application
    {
        public static IHost AppHost { get; private set; } = null!;

        public App()
        {
            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // DbContext
                    services.AddDbContextFactory<BudgetDbContext>(options =>
                        options.UseSqlServer(
                            "Data Source=KATARINA\\SQL24;Database=BudgetPlanner;Integrated Security=True;Trust Server Certificate=True"
                        ));

                    // Repositories
                    services.AddTransient<ITransactionRepository, TransactionRepository>();
                    services.AddTransient<IMonthlySalaryRepository, MonthlySalaryRepository>();
                    services.AddTransient<IAbsenceRepository, AbsenceRepository>();
                    services.AddTransient<ICategoryRepository, CategoryRepository>();

                    // Services
                    services.AddSingleton<ITransactionService, TransactionService>();
                    services.AddSingleton<ICategoryService, CategoryService>();
                    services.AddSingleton<IRefreshService, RefreshService>();
                    services.AddSingleton<IMonthlySalaryService, MonthlySalaryService>();
                    services.AddTransient<IAbsenceService, AbsenceService>();

                    // ViewModels
                    services.AddTransient<TransactionViewModel>();
                    services.AddTransient<MonthlySalaryViewModel>();
                    services.AddTransient<AbsenceViewModel>();
                    services.AddTransient<CategoryViewModel>();
                    services.AddTransient<PrognosisViewModel>();

                    // Views
                    services.AddTransient<TransactionView>();
                    services.AddTransient<MonthlySalaryView>();
                    services.AddTransient<AbsenceView>();
                    services.AddTransient<CategoryView>();
                    services.AddTransient<PrognosisView>();

                    // MainWindow
                    services.AddSingleton<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost.StartAsync();


            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost.StopAsync();
            base.OnExit(e);
        }
    }
}
