using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.DbContexts
{
    public class MainDbContext : DbContext
    {
        public MainDbContext()
        {
        }

        public MainDbContext(DbContextOptions opt) : base(opt)
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Budget>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Name).IsRequired().HasMaxLength(150);
                b.Property(e => e.DateStart).IsRequired();
                b.Property(e => e.DateEnd).IsRequired();
            });

            modelBuilder.Entity<Income>(i =>
            {
                i.HasKey(e => e.Id);
                i.Property(e => e.Name).IsRequired().HasMaxLength(150);
                i.Property(e => e.Wage).IsRequired().HasColumnType("money");
                i.Property(e => e.DateUpdated).IsRequired();
                i.Property(e => e.IsSurplus).IsRequired().HasColumnType("bit");
            });

            modelBuilder.Entity<Payment>(p =>
            {
                p.HasKey(e => e.Id);
                p.Property(e => e.Name).IsRequired().HasMaxLength(150);
                p.Property(e => e.Price).IsRequired().HasColumnType("money");
                p.Property(e => e.Refund).IsRequired().HasColumnType("money");
                p.Property(e => e.DateUpdated).IsRequired();
                p.Property(e => e.IsPaid).IsRequired().HasColumnType("bit");
                p.Property(e => e.Comment).HasMaxLength(512);
            });

            modelBuilder.Entity<PlannedPayment>(p =>
            {
                p.HasKey(e => e.Id);
                p.Property(e => e.Name).IsRequired().HasMaxLength(150);
                p.Property(e => e.Estimated).IsRequired().HasColumnType("money");
                p.Property(e => e.RealPrice).IsRequired().HasColumnType("money");
                p.Property(e => e.DateUpdated).IsRequired();
                p.Property(e => e.IsPaid).IsRequired().HasColumnType("bit");
                p.Property(e => e.Comment).HasMaxLength(512);
            });

            Guid budgetGuid = DbSeed.Budget.JanGuid;
            modelBuilder.Entity<PlannedPayment>(p =>
            {
                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.MotobikeGuid,
                    Name = "Serwis motocykla",
                    Estimated = 254.01m,
                    RealPrice = 300.01m,
                    DateUpdated = DateTime.Parse("02/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid
                });

                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.HealtGuid,
                    Name = "Lekarz",
                    Estimated = 600.00m,
                    RealPrice = 200.00m,
                    DateUpdated = DateTime.Parse("02/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid
                });

                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.VetGuid,
                    Name = "Weterynarz",
                    Estimated = 400.00m,
                    RealPrice = 339.00m,
                    DateUpdated = DateTime.Parse("02/01/2025"),
                    IsPaid = true,
                    IdBudget = budgetGuid
                });
            });

            modelBuilder.Entity<Payment>(p =>
            {
                p.HasData(new Payment
                {
                    Id = DbSeed.Payment.DogGuid,
                    Name = "Nelka",
                    Price = 180.00m,
                    Refund = 95.00m,
                    DateUpdated = DateTime.Parse("12/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid
                });

                p.HasData(new Payment
                {
                    Id = DbSeed.Payment.FoodGuid,
                    Name = "Jedzenie",
                    Price = 210.00m,
                    Refund = 0.00m,
                    DateUpdated = DateTime.Parse("13/01/2025"),
                    IsPaid = true,
                    IdBudget = budgetGuid
                });
            });

            modelBuilder.Entity<Income>(i =>
            {
                i.HasData(new Income
                {
                    Id = DbSeed.Income.SurplusGuid,
                    Name = "Nadwyżka",
                    Wage = 121.22m,
                    DateUpdated = DateTime.Parse("29/12/2024"),
                    IsSurplus = true,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = DbSeed.Income.PaycheckGuid,
                    Name = "Wypłata",
                    Wage = 2355,
                    DateUpdated = DateTime.Parse("10/01/2025"),
                    IsSurplus = false,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = DbSeed.Income.SavingsGuid,
                    Name = "Oszczednosci",
                    Wage = 2055,
                    DateUpdated = DateTime.Parse("10/01/2025"),
                    IsSurplus = false,
                    IdBudget = budgetGuid
                });
            });

            modelBuilder.Entity<Budget>(b =>
            {
                b.HasData(new Budget
                {
                    Id = budgetGuid,
                    Name = "January",
                    DateStart = DbSeed.BudgetDate.JanStartDate,
                    DateEnd = DbSeed.BudgetDate.JanEndDate
                });
            });

            modelBuilder.Entity<Budget>(b =>
            {
                b.HasData(new Budget
                {
                    Id = DbSeed.Budget.FebGuid,
                    Name = "February",
                    DateStart = DbSeed.BudgetDate.FebStartDate,
                    DateEnd = DbSeed.BudgetDate.FebEndDate
                });
            });
        }

        public DbSet<Budget> Budget { get; set; }
        public DbSet<Income> Income { get; set; }
        public DbSet<Payment> Payment { get; set; }
        public DbSet<PlannedPayment> PlannedPayment { get; set; }
    }
}
