using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Models.DatabaseModels.MainDb.Income;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Services.AuthServices.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.DbContexts
{
    public class MainDbContext : DbContext
    {
        private readonly ICurrentUserService _currentUser;
        private readonly IConfiguration _config;
        public MainDbContext
            (DbContextOptions<MainDbContext> opt,
            ICurrentUserService currentUser,
            IConfiguration config) : base(opt)
        {
            _currentUser = currentUser;
            _config = config;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserModel>(u =>
            {
                u.HasKey(u => u.Id);
                u.Property(u => u.Email).IsRequired().HasMaxLength(150);
                u.HasIndex(u => u.Email).IsUnique(true);
                u.Property(u => u.Login).IsRequired().HasMaxLength(150);
                u.Property(u => u.Login).UseCollation("SQL_Latin1_General_CP1_CS_AS");
                u.HasIndex(u => u.Login).IsUnique(true);
                u.Property(u => u.LoginAttempts).IsRequired();
                u.Property(u => u.ChangeAttempts).IsRequired();
                u.Property(u => u.Password).IsRequired().HasMaxLength(255);
                u.Property(u => u.PasswordSalt).IsRequired().HasMaxLength(255);
                u.Property(u => u.RefreshToken).HasMaxLength(500);
                u.Property(u => u.TotpSecret).HasMaxLength(255);
                u.Property(u => u.IsEmailConfirmed).IsRequired().HasColumnType("bit");
                u.Property(u => u.IsEnabled2Fa).IsRequired().HasColumnType("bit");
            });

            modelBuilder.Entity<BudgetModel>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Name).IsRequired().HasMaxLength(150);
                b.Property(e => e.DateStart).IsRequired();
                b.Property(e => e.DateEnd).IsRequired();
            });

            modelBuilder.Entity<BudgetModel>()
                .HasQueryFilter(b => !string.IsNullOrEmpty(_currentUser.UserId) ? b.OwnerId == Guid.Parse(_currentUser.UserId) : false);

            modelBuilder.Entity<IncomeModel>()
                .HasQueryFilter(b => !string.IsNullOrEmpty(_currentUser.UserId) ? b.OwnerId == Guid.Parse(_currentUser.UserId) : false);

            modelBuilder.Entity<PaymentBase>()
                .HasQueryFilter(b => !string.IsNullOrEmpty(_currentUser.UserId) ? b.OwnerId == Guid.Parse(_currentUser.UserId) : false);

            modelBuilder.Entity<CategoryModel>()
                .HasQueryFilter(b => !string.IsNullOrEmpty(_currentUser.UserId) ? b.OwnerId == Guid.Parse(_currentUser.UserId) : false);

            modelBuilder.Entity<IncomeModel>(i =>
            {
                i.HasKey(e => e.Id);
                i.Property(e => e.Name).IsRequired().HasMaxLength(150);
                i.Property(e => e.Earnings).IsRequired().HasColumnType("money");
                i.Property(e => e.Savings).IsRequired().HasColumnType("money");
                i.Property(e => e.DateUpdated).IsRequired();
                i.Property(e => e.IsSurplus).IsRequired().HasColumnType("bit");
                i.Property(e => e.ForSavings).IsRequired().HasColumnType("bit");
            });

            modelBuilder.Entity<PaymentBase>(p =>
            {
                p.HasKey(e => e.Id);
                p.Property(e => e.Name).IsRequired().HasMaxLength(150);
                p.Property(e => e.DateUpdated).IsRequired();
                p.Property(e => e.IsPaid).IsRequired().HasColumnType("bit");
            });

            modelBuilder.Entity<RegularPaymentModel>(p =>
            {
                p.Property(e => e.Price).IsRequired().HasColumnType("money");
                p.Property(e => e.Split).IsRequired().HasColumnType("money");
            });

            modelBuilder.Entity<PlannedPaymentModel>(p =>
            {
                p.Property(e => e.Estimated).IsRequired().HasColumnType("money");
                p.Property(e => e.Actual).IsRequired().HasColumnType("money");
            });

            modelBuilder.Entity<CategoryModel>(c =>
            {
                c.HasKey(e => e.Id);
                c.Property(e => e.Name).IsRequired().HasMaxLength(30);
                c.Property(e => e.DateUpdated).IsRequired();
                c.Property(e => e.Description).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<PaymentCategoryModel>(pc =>
            {
                pc.Property(e => e.IsNeeds).IsRequired();
                pc.Property(e => e.IsWants).IsRequired();
                pc.Property(e => e.IsSavings).IsRequired();
            });

            modelBuilder.Entity<PaymentCategoryAssignmentModel>(pca =>
            {
                pca.HasKey(e => e.Id);
                pca.Property(e => e.DateUpdated).IsRequired();
                pca.Property(e => e.Comment).HasMaxLength(255);
                pca.HasIndex(e => e.IdCategory).IsUnique(false);
                pca.HasIndex(e => e.IdPayment).IsUnique(true);
                pca.Property(e => e.IdPayment).IsRequired(false);
            });

            modelBuilder.Entity<IncomeCategoryModel>();

            modelBuilder.Entity<IncomeCategoryAssignmentModel>(ica =>
            {
                ica.HasKey(e => e.Id);
                ica.Property(e => e.DateUpdated).IsRequired();
                ica.Property(e => e.Comment).HasMaxLength(255);
                ica.HasIndex(e => e.IdCategory).IsUnique(false);
                ica.HasIndex(e => e.IdIncome).IsUnique(true);
                ica.Property(e => e.IdIncome).IsRequired(false);
            });


            if (_config.GetValue<bool>("Application:IsDev"))
            {
                Guid budgetGuid = DbSeed.Budget.Jan;
                modelBuilder.Entity<PaymentCategoryModel>(pc =>
                {
                    pc.HasData(new PaymentCategoryModel
                    {
                        Id = DbSeed.PaymentCategory.Motorization,
                        Name = "Motoryzacja",
                        IsNeeds = false,
                        IsWants = true,
                        IsSavings = false,
                        DateUpdated = DateTime.Parse("02/03/2024"),
                        Description = "Np: akumulator, płyny do felg, serwis, chemikalia, wycieraczki itp.",
                        OwnerId = DbSeed.User.User1.Id
                    });

                    pc.HasData(new PaymentCategoryModel
                    {
                        Id = DbSeed.PaymentCategory.Health,
                        Name = "Zdrowie",
                        IsNeeds = true,
                        IsWants = false,
                        IsSavings = false,
                        DateUpdated = DateTime.Parse("03/03/2024"),
                        Description = "Np: prywatne wizyty u lekarza, zdrowie psychiczne/fizyczne.",
                        OwnerId = DbSeed.User.User1.Id
                    });

                    pc.HasData(new PaymentCategoryModel
                    {
                        Id = DbSeed.PaymentCategory.Vet,
                        Name = "Weterynarz",
                        IsNeeds = true,
                        IsWants = false,
                        IsSavings = false,
                        DateUpdated = DateTime.Parse("01/03/2024"),
                        Description = "Np: wizyty u weterynarza, operacje, leki dla zwierząt, jedzenie.",
                        OwnerId = DbSeed.User.User1.Id
                    });

                    pc.HasData(new PaymentCategoryModel
                    {
                        Id = DbSeed.PaymentCategory.Food,
                        Name = "Jedzenie",
                        IsNeeds = true,
                        IsWants = false,
                        IsSavings = false,
                        DateUpdated = DateTime.Parse("02/03/2024"),
                        Description = "Np: jedzenie.",
                        OwnerId = DbSeed.User.User1.Id
                    });

                    pc.HasData(new PaymentCategoryModel
                    {
                        Id = DbSeed.PaymentCategory.Savings,
                        Name = "Oszczędzanie",
                        IsNeeds = false,
                        IsWants = false,
                        IsSavings = true,
                        DateUpdated = DateTime.Parse("03/02/2024"),
                        Description = "Np: reguralne oszczędzanie, dedykowane przelewy.",
                        OwnerId = DbSeed.User.User1.Id
                    });
                });

                modelBuilder.Entity<PlannedPaymentModel>(p =>
                {
                    p.HasData(new PlannedPaymentModel
                    {
                        Id = DbSeed.PlannedPayment.Motobike,
                        Name = "Serwis motocykla",
                        Estimated = 254.01m,
                        Actual = 300.01m,
                        DateUpdated = DateTime.Parse("01/01/2025"),
                        IsPaid = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    p.HasData(new PlannedPaymentModel
                    {
                        Id = DbSeed.PlannedPayment.Health,
                        Name = "Lekarz",
                        Estimated = 600.00m,
                        Actual = 200.00m,
                        DateUpdated = DateTime.Parse("02/01/2025"),
                        IsPaid = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    p.HasData(new PlannedPaymentModel
                    {
                        Id = DbSeed.PlannedPayment.Vet,
                        Name = "Weterynarz",
                        Estimated = 400.00m,
                        Actual = 339.00m,
                        DateUpdated = DateTime.Parse("03/01/2025"),
                        IsPaid = true,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    p.HasData(new PlannedPaymentModel
                    {
                        Id = DbSeed.PlannedPayment.Electronic,
                        Name = "Klawiatura",
                        Estimated = 123.00m,
                        Actual = 123.00m,
                        DateUpdated = DateTime.Parse("04/01/2025"),
                        IsPaid = true,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });
                });

                modelBuilder.Entity<RegularPaymentModel>(p =>
                {
                    p.HasData(new RegularPaymentModel
                    {
                        Id = DbSeed.Payment.DogsFood,
                        Name = "Nelka",
                        Price = 180.00m,
                        Split = 95.00m,
                        DateUpdated = DateTime.Parse("12/01/2025"),
                        IsPaid = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    p.HasData(new RegularPaymentModel
                    {
                        Id = DbSeed.Payment.Food,
                        Name = "Jedzenie",
                        Price = 210.00m,
                        Split = 0.00m,
                        DateUpdated = DateTime.Parse("13/01/2025"),
                        IsPaid = true,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    p.HasData(new RegularPaymentModel
                    {
                        Id = DbSeed.Payment.Pills,
                        Name = "Leki",
                        Price = 285.22m,
                        Split = 56.02m,
                        DateUpdated = DateTime.Parse("15/01/2025"),
                        IsPaid = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });
                });

                modelBuilder.Entity<PaymentCategoryAssignmentModel>(pca =>
                {
                    pca.HasData(new PaymentCategoryAssignmentModel
                    {
                        Id = DbSeed.PaymentCategoryAssignment.Motorization,
                        DateUpdated = DateTime.Parse("01/01/2025"),
                        Comment = "Serwis",
                        IdCategory = DbSeed.PaymentCategory.Motorization,
                        IdPayment = DbSeed.PlannedPayment.Motobike
                    });

                    pca.HasData(new PaymentCategoryAssignmentModel
                    {
                        Id = DbSeed.PaymentCategoryAssignment.Health,
                        DateUpdated = DateTime.Parse("01/01/2025"),
                        Comment = "Wizyta",
                        IdCategory = DbSeed.PaymentCategory.Health,
                        IdPayment = DbSeed.PlannedPayment.Health
                    });

                    pca.HasData(new PaymentCategoryAssignmentModel
                    {
                        Id = DbSeed.PaymentCategoryAssignment.Vet,
                        DateUpdated = DateTime.Parse("03/01/2025"),
                        Comment = "Wizyta u psiego ortopedy",
                        IdCategory = DbSeed.PaymentCategory.Vet,
                        IdPayment = DbSeed.PlannedPayment.Vet
                    });

                    pca.HasData(new PaymentCategoryAssignmentModel
                    {
                        Id = DbSeed.PaymentCategoryAssignment.DogsFood,
                        DateUpdated = DateTime.Parse("12/01/2025"),
                        Comment = "Psie puchy",
                        IdCategory = DbSeed.PaymentCategory.Vet,
                        IdPayment = DbSeed.Payment.DogsFood
                    });

                    pca.HasData(new PaymentCategoryAssignmentModel
                    {
                        Id = DbSeed.PaymentCategoryAssignment.Food,
                        DateUpdated = DateTime.Parse("13/01/2025"),
                        Comment = "",
                        IdCategory = DbSeed.PaymentCategory.Food,
                        IdPayment = DbSeed.Payment.Food
                    });
                });

                modelBuilder.Entity<IncomeModel>(i =>
                {
                    i.HasData(new IncomeModel
                    {
                        Id = DbSeed.Income.Surplus,
                        Name = "Nadwyżka",
                        Earnings = 121.22m,
                        Savings = 0.00m,
                        DateUpdated = DateTime.Parse("29/12/2024"),
                        IsSurplus = true,
                        ForSavings = true,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });
                    i.HasData(new IncomeModel
                    {
                        Id = DbSeed.Income.Paycheck,
                        Name = "Wypłata",
                        Earnings = 2355m,
                        Savings = 123m,
                        DateUpdated = DateTime.Parse("11/01/2025"),
                        IsSurplus = false,
                        ForSavings = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });
                    i.HasData(new IncomeModel
                    {
                        Id = DbSeed.Income.Savings,
                        Name = "Oszczednosci",
                        Earnings = 2055m,
                        Savings = 0.00m,
                        DateUpdated = DateTime.Parse("10/01/2025"),
                        IsSurplus = false,
                        ForSavings = false,
                        IdBudget = budgetGuid,
                        OwnerId = DbSeed.User.User1.Id
                    });
                });

                modelBuilder.Entity<IncomeCategoryModel>(i =>
                {
                    i.HasData(new IncomeCategoryModel
                    {
                        Id = DbSeed.IncomeCategory.Paycheck,
                        Name = "Wypłata",
                        DateUpdated = DateTime.Parse("29/12/2024"),
                        Description = "",
                        OwnerId = DbSeed.User.User1.Id
                    });
                    i.HasData(new IncomeCategoryModel
                    {
                        Id = DbSeed.IncomeCategory.Savings,
                        Name = "Oszczędności",
                        DateUpdated = DateTime.Parse("02/01/2025"),
                        Description = "cos tam",
                        OwnerId = DbSeed.User.User1.Id
                    });
                });

                modelBuilder.Entity<IncomeCategoryAssignmentModel>(i =>
                {
                    i.HasData(new IncomeCategoryAssignmentModel
                    {
                        Id = DbSeed.IncomeCategoryAssignment.Surplus,
                        DateUpdated = DateTime.Parse("29/12/2024"),
                        Comment = "Savings",
                        IdCategory = DbSeed.IncomeCategory.Savings,
                        IdIncome = DbSeed.Income.Savings
                    });

                    i.HasData(new IncomeCategoryAssignmentModel
                    {
                        Id = DbSeed.IncomeCategoryAssignment.Paycheck,
                        DateUpdated = DateTime.Parse("02/01/2025"),
                        Comment = "",
                        IdCategory = DbSeed.IncomeCategory.Paycheck,
                        IdIncome = DbSeed.Income.Paycheck
                    });
                });

                modelBuilder.Entity<UserModel>(u =>
                {
                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User1.Id,
                        Email = DbSeed.User.User1.Email,
                        Login = DbSeed.User.User1.Login,
                        Password = DbSeed.User.User1.PasswordHash,
                        PasswordSalt = DbSeed.User.User1.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User2.Id,
                        Email = DbSeed.User.User2.Email,
                        Login = DbSeed.User.User2.Login,
                        Password = DbSeed.User.User2.PasswordHash,
                        PasswordSalt = DbSeed.User.User2.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User3.Id,
                        Email = DbSeed.User.User3.Email,
                        Login = DbSeed.User.User3.Login,
                        Password = DbSeed.User.User3.PasswordHash,
                        PasswordSalt = DbSeed.User.User3.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User4.Id,
                        Email = DbSeed.User.User4.Email,
                        Login = DbSeed.User.User4.Login,
                        Password = DbSeed.User.User4.PasswordHash,
                        PasswordSalt = DbSeed.User.User4.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        SuspendedDate = DateTime.Parse("31/12/2026"),
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User5.Id,
                        Email = DbSeed.User.User5.Email,
                        Login = DbSeed.User.User5.Login,
                        Password = DbSeed.User.User5.PasswordHash,
                        PasswordSalt = DbSeed.User.User5.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User6.Id,
                        Email = DbSeed.User.User6.Email,
                        Login = DbSeed.User.User6.Login,
                        Password = DbSeed.User.User6.PasswordHash,
                        PasswordSalt = DbSeed.User.User6.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = false,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User7.Id,
                        Email = DbSeed.User.User7.Email,
                        Login = DbSeed.User.User7.Login,
                        Password = DbSeed.User.User7.PasswordHash,
                        PasswordSalt = DbSeed.User.User7.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User8.Id,
                        Email = DbSeed.User.User8.Email,
                        Login = DbSeed.User.User8.Login,
                        Password = DbSeed.User.User8.PasswordHash,
                        PasswordSalt = DbSeed.User.User8.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User9.Id,
                        Email = DbSeed.User.User9.Email,
                        Login = DbSeed.User.User9.Login,
                        Password = DbSeed.User.User9.PasswordHash,
                        PasswordSalt = DbSeed.User.User9.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User10.Id,
                        Email = DbSeed.User.User10.Email,
                        Login = DbSeed.User.User10.Login,
                        Password = DbSeed.User.User10.PasswordHash,
                        PasswordSalt = DbSeed.User.User10.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User11.Id,
                        Email = DbSeed.User.User11.Email,
                        Login = DbSeed.User.User11.Login,
                        Password = DbSeed.User.User11.PasswordHash,
                        PasswordSalt = DbSeed.User.User11.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User12.Id,
                        Email = DbSeed.User.User12.Email,
                        Login = DbSeed.User.User12.Login,
                        Password = DbSeed.User.User12.PasswordHash,
                        PasswordSalt = DbSeed.User.User12.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.User.User13.Id,
                        Email = DbSeed.User.User13.Email,
                        Login = DbSeed.User.User13.Login,
                        Password = DbSeed.User.User13.PasswordHash,
                        PasswordSalt = DbSeed.User.User13.Salt,
                        LoginAttempts = 0,
                        ChangeAttempts = 3,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.ChallangeEmail.NotExpired.Id,
                        Email = DbSeed.ChallangeEmail.NotExpired.Email,
                        Login = DbSeed.ChallangeEmail.NotExpired.Login,
                        Password = "test",
                        PasswordSalt = "test",
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = false,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.ChallangeEmail.Expired.Id,
                        Email = DbSeed.ChallangeEmail.Expired.Email,
                        Login = DbSeed.ChallangeEmail.Expired.Login,
                        Password = "test",
                        PasswordSalt = "test",
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = false,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.ChallangePassword.NotExpired.Id,
                        Email = DbSeed.ChallangePassword.NotExpired.Email,
                        Login = DbSeed.ChallangePassword.NotExpired.Login,
                        Password = "",
                        PasswordSalt = "",
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });

                    u.HasData(new UserModel
                    {
                        Id = DbSeed.ChallangePassword.Expired.Id,
                        Email = DbSeed.ChallangePassword.Expired.Email,
                        Login = DbSeed.ChallangePassword.Expired.Login,
                        Password = "",
                        PasswordSalt = "",
                        LoginAttempts = 0,
                        ChangeAttempts = 0,
                        IsEmailConfirmed = true,
                        IsEnabled2Fa = false
                    });
                });

                modelBuilder.Entity<BudgetModel>(b =>
                {
                    b.HasData(new BudgetModel
                    {
                        Id = budgetGuid,
                        Name = "January",
                        DateStart = DbSeed.BudgetDate.JanStartDate,
                        DateEnd = DbSeed.BudgetDate.JanEndDate,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    b.HasData(new BudgetModel
                    {
                        Id = DbSeed.Budget.Feb,
                        Name = "February",
                        DateStart = DbSeed.BudgetDate.FebStartDate,
                        DateEnd = DbSeed.BudgetDate.FebEndDate,
                        OwnerId = DbSeed.User.User1.Id
                    });

                    b.HasData(new BudgetModel
                    {
                        Id = DbSeed.Budget.Mar,
                        Name = "March",
                        DateStart = DbSeed.BudgetDate.MarStartDate,
                        DateEnd = DbSeed.BudgetDate.MarEndDate,
                        OwnerId = DbSeed.User.User2.Id
                    });
                });
            }
        }

        public DbSet<CategoryModel> Category { get; set; }
        public DbSet<BudgetModel> Budget { get; set; }
        public DbSet<IncomeModel> Income { get; set; }
        public DbSet<PaymentBase> Payment { get; set; }
        public DbSet<PaymentCategoryAssignmentModel> PaymentCategoryAssignments { get; set; }
        public DbSet<IncomeCategoryAssignmentModel> IncomeCategoryAssignments { get; set; }
        public DbSet<UserModel> User { get; set; }
    }
}
