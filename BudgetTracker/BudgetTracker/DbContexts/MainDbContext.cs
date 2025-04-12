using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.DatabaseModels;
using BudgetTracker.Models.DatabaseModels.Payment;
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

            modelBuilder.Entity<PaymentBase>(p =>
            {
                p.HasKey(e => e.Id);
                p.Property(e => e.Name).IsRequired().HasMaxLength(150);
                p.Property(e => e.DateUpdated).IsRequired();
                p.Property(e => e.IsPaid).IsRequired().HasColumnType("bit");
                p.Property(e => e.Comment).HasMaxLength(512);
            });

            modelBuilder.Entity<Payment>(p =>
            {
                p.Property(e => e.Price).IsRequired().HasColumnType("money");
                p.Property(e => e.Refund).IsRequired().HasColumnType("money");
            });

            modelBuilder.Entity<PlannedPayment>(p =>
            {
                p.Property(e => e.Estimated).IsRequired().HasColumnType("money");
                p.Property(e => e.RealPrice).IsRequired().HasColumnType("money");
            });

            modelBuilder.Entity<CategoryBase>(c =>
            {
                c.HasKey(e => e.Id);
                c.Property(e => e.Name).IsRequired().HasMaxLength(30);
                c.Property(e => e.DateUpdated).IsRequired();
                c.Property(e => e.Description).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<PaymentCategory>(pc =>
            {
                pc.Property(e => e.IsNeeds).IsRequired();
                pc.Property(e => e.IsWants).IsRequired();
                pc.Property(e => e.IsSavings).IsRequired();
            });

            modelBuilder.Entity<PaymentCategoryAssignment>(pca =>
            {
                pca.HasKey(e => e.Id);
                pca.Property(e => e.DateUpdated).IsRequired();
                pca.Property(e => e.Comment).HasMaxLength(255);
            });


            Guid budgetGuid = DbSeed.Budget.Jan;
            modelBuilder.Entity<PaymentCategory>(pc =>
            {
                pc.HasData(new PaymentCategory
                {
                    Id = DbSeed.PaymentCategory.Motorization,
                    Name = "Motoryzacja",
                    IsNeeds = false,
                    IsWants = true,
                    IsSavings = false,
                    DateUpdated = DateTime.Parse("02/03/2024"),
                    Description = "Np: akumulator, płyny do felg, serwis, chemikalia, wycieraczki itp."
                });

                pc.HasData(new PaymentCategory
                {
                    Id = DbSeed.PaymentCategory.Health,
                    Name = "Zdrowie",
                    IsNeeds = true,
                    IsWants = false,
                    IsSavings = false,
                    DateUpdated = DateTime.Parse("03/03/2024"),
                    Description = "Np: prywatne wizyty u lekarza, zdrowie psychiczne/fizyczne."
                });

                pc.HasData(new PaymentCategory
                {
                    Id = DbSeed.PaymentCategory.Vet,
                    Name = "Weterynarz",
                    IsNeeds = true,
                    IsWants = false,
                    IsSavings = false,
                    DateUpdated = DateTime.Parse("03/03/2024"),
                    Description = "Np: wizyty u weterynarza, operacje, leki dla zwierząt, jedzenie."
                });

                pc.HasData(new PaymentCategory
                {
                    Id = DbSeed.PaymentCategory.Food,
                    Name = "Jedzenie",
                    IsNeeds = true,
                    IsWants = false,
                    IsSavings = false,
                    DateUpdated = DateTime.Parse("03/03/2024"),
                    Description = "Np: jedzenie."
                });

                pc.HasData(new PaymentCategory
                {
                    Id = DbSeed.PaymentCategory.Savings,
                    Name = "Oszczędności",
                    IsNeeds = false,
                    IsWants = false,
                    IsSavings = true,
                    DateUpdated = DateTime.Parse("03/03/2024"),
                    Description = "Np: reguralne oszczędzanie, dedykowane przelewy."
                });
            });

            modelBuilder.Entity<PaymentCategoryAssignment>(pca =>
            {
                pca.HasData(new PaymentCategoryAssignment
                {
                    Id = DbSeed.PaymentCategoryAssignment.Motorization,
                    DateUpdated = DateTime.Parse("01/01/2025"),
                    Comment = "Serwis",
                    IdPaymentBase = DbSeed.PlannedPayment.Motobike,
                    IdPaymentCategory = DbSeed.PaymentCategory.Motorization
                });

                pca.HasData(new PaymentCategoryAssignment
                {
                    Id = DbSeed.PaymentCategoryAssignment.Health,
                    DateUpdated = DateTime.Parse("01/01/2025"),
                    Comment = "Wizyta",
                    IdPaymentBase = DbSeed.PlannedPayment.Healt,
                    IdPaymentCategory = DbSeed.PaymentCategory.Health
                });

                pca.HasData(new PaymentCategoryAssignment
                {
                    Id = DbSeed.PaymentCategoryAssignment.Vet,
                    DateUpdated = DateTime.Parse("03/01/2025"),
                    Comment = "Wizyta u psiego ortopedy",
                    IdPaymentBase = DbSeed.PlannedPayment.Vet,
                    IdPaymentCategory = DbSeed.PaymentCategory.Vet
                });

                pca.HasData(new PaymentCategoryAssignment
                {
                    Id = DbSeed.PaymentCategoryAssignment.DogsFood,
                    DateUpdated = DateTime.Parse("12/01/2025"),
                    Comment = "Psie puchy",
                    IdPaymentBase = DbSeed.Payment.DogsFood,
                    IdPaymentCategory = DbSeed.PaymentCategory.Vet
                });

                pca.HasData(new PaymentCategoryAssignment
                {
                    Id = DbSeed.PaymentCategoryAssignment.Food,
                    DateUpdated = DateTime.Parse("13/01/2025"),
                    Comment = "",
                    IdPaymentBase = DbSeed.Payment.Food,
                    IdPaymentCategory = DbSeed.PaymentCategory.Food
                });
            });

            modelBuilder.Entity<PlannedPayment>(p =>
            {
                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.Motobike,
                    Name = "Serwis motocykla",
                    Estimated = 254.01m,
                    RealPrice = 300.01m,
                    DateUpdated = DateTime.Parse("01/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid,
                    IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.Motorization
                });

                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.Healt,
                    Name = "Lekarz",
                    Estimated = 600.00m,
                    RealPrice = 200.00m,
                    DateUpdated = DateTime.Parse("02/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid,
                    IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.Health
                });

                p.HasData(new PlannedPayment
                {
                    Id = DbSeed.PlannedPayment.Vet,
                    Name = "Weterynarz",
                    Estimated = 400.00m,
                    RealPrice = 339.00m,
                    DateUpdated = DateTime.Parse("03/01/2025"),
                    IsPaid = true,
                    IdBudget = budgetGuid,
                    IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.Vet
                });
            });

            modelBuilder.Entity<Payment>(p =>
            {
                p.HasData(new Payment
                {
                    Id = DbSeed.Payment.DogsFood,
                    Name = "Nelka",
                    Price = 180.00m,
                    Refund = 95.00m,
                    DateUpdated = DateTime.Parse("12/01/2025"),
                    IsPaid = false,
                    IdBudget = budgetGuid,
                    IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.DogsFood
                });

                p.HasData(new Payment
                {
                    Id = DbSeed.Payment.Food,
                    Name = "Jedzenie",
                    Price = 210.00m,
                    Refund = 0.00m,
                    DateUpdated = DateTime.Parse("13/01/2025"),
                    IsPaid = true,
                    IdBudget = budgetGuid,
                    IdCategoryAssignment = DbSeed.PaymentCategoryAssignment.Food
                });
            });

            modelBuilder.Entity<Income>(i =>
            {
                i.HasData(new Income
                {
                    Id = DbSeed.Income.Surplus,
                    Name = "Nadwyżka",
                    Wage = 121.22m,
                    DateUpdated = DateTime.Parse("29/12/2024"),
                    IsSurplus = true,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = DbSeed.Income.Paycheck,
                    Name = "Wypłata",
                    Wage = 2355,
                    DateUpdated = DateTime.Parse("11/01/2025"),
                    IsSurplus = false,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = DbSeed.Income.Savings,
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
                    Id = DbSeed.Budget.Feb,
                    Name = "February",
                    DateStart = DbSeed.BudgetDate.FebStartDate,
                    DateEnd = DbSeed.BudgetDate.FebEndDate
                });
            });
        }

        public DbSet<CategoryBase> Categories { get; set; }
        public DbSet<Budget> Budget { get; set; }
        public DbSet<Income> Income { get; set; }
        public DbSet<PaymentBase> Payments { get; set; }
        public DbSet<PaymentCategoryAssignment> PaymentCategoryAssignments { get; set; }
    }
}
