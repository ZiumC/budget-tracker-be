using BudgetTracker.Models.DatabaseModel;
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

            Guid budgetGuid = Guid.NewGuid();
            modelBuilder.Entity<Payment>(p =>
            {
                p.HasData(new Payment
                {
                    Id = Guid.NewGuid(),
                    Name = "Nelka",
                    Price = 180.00m,
                    Refund = 95.00m,
                    DateUpdated = DateTime.Parse("12/01/2024"),
                    IsPaid = false,
                    IdBudget = budgetGuid
                });

                p.HasData(new Payment
                {
                    Id = Guid.NewGuid(),
                    Name = "Jedzenie",
                    Price = 210.00m,
                    Refund = 0.00m,
                    DateUpdated = DateTime.Parse("13/01/2024"),
                    IsPaid = true,
                    IdBudget = budgetGuid
                });
            });

            modelBuilder.Entity<Income>(i =>
            {
                i.HasData(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Nadwyżka",
                    Wage = 121.22m,
                    DateUpdated = DateTime.Parse("29/12/2023"),
                    IsSurplus = true,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Wypłata",
                    Wage = 2355,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = budgetGuid
                });
                i.HasData(new Income
                {
                    Id = Guid.NewGuid(),
                    Name = "Oszczednosci",
                    Wage = 2055,
                    DateUpdated = DateTime.Parse("10/01/2024"),
                    IsSurplus = false,
                    IdBudget = budgetGuid
                });
            });

            modelBuilder.Entity<Budget>(b =>
            {
                b.HasData(new Budget
                {
                    Id = budgetGuid,
                    Name = "Styczeń",
                    DateStart = DateTime.Parse("01/01/2024"),
                    DateEnd = DateTime.Parse("31/01/2024")
                });
            });
        }

        public DbSet<Budget> Budget { get; set; }
        public DbSet<Income> Income { get; set; }
        public DbSet<Payment> Payment { get; set; }
    }
}
