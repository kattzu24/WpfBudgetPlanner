using Microsoft.EntityFrameworkCore;
using WpfBudgetPlanner.Models;
using WpfBudgetPlanner.Models.Enums;

namespace WpfBudgetPlanner.Data
{
    public class BudgetDbContext : DbContext
    {
        public BudgetDbContext(DbContextOptions<BudgetDbContext> options)
            : base(options)
        {
        }

        public DbSet<BudgetTransaction> Transactions { get; set; }
        public DbSet<Absence> Absences { get; set; }
        public DbSet<MonthlySalary> MonthlySalaries { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Absence>()
                .HasMany(a => a.Transactions)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetTransaction>()
                .HasOne(t => t.TransactionCategory)
                .WithMany()
                .HasForeignKey(t => t.TransactionCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BudgetTransaction>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MonthlySalary>()
                .Property(x => x.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<MonthlySalary>()
                .Property(x => x.AnnualIncome)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Absence>()
                .Property(x => x.CalculatedBenefit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Absence>()
                .Property(x => x.CalculatedDeduction)
                .HasPrecision(18, 2);
            modelBuilder.Entity<BudgetTransaction>()
                 .Property(t => t.Date)
                 .HasConversion(
                       d => d.ToDateTime(TimeOnly.MinValue),
                       d => DateOnly.FromDateTime(d)
    );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Mat", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 2, Name = "Hus & drift", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 3, Name = "Transport", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 4, Name = "Fritid", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 5, Name = "Barn", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 6, Name = "Streaming-tjänster", TransactionType = TransactionType.Expense },
                new Category { CategoryId = 7, Name = "SaaS-produkter", TransactionType = TransactionType.Expense },

                new Category { CategoryId = 100, Name = "Lön", TransactionType = TransactionType.Income },
                new Category { CategoryId = 101, Name = "Bidrag", TransactionType = TransactionType.Income },
                new Category { CategoryId = 102, Name = "Hobbyverksamhet", TransactionType = TransactionType.Income }
            );
        }
    }
}

