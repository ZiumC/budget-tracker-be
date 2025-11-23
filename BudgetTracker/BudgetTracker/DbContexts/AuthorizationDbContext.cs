using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.DbContexts
{
    public class AuthorizationDbContext : DbContext
    {
        private readonly IConfiguration _config;
        public AuthorizationDbContext(
            DbContextOptions<AuthorizationDbContext> options,
            IConfiguration config) : base(options)
        {
            _config = config;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BlackListTokenModel>(t =>
            {
                t.HasKey(t => t.Id);
                t.Property(t => t.Type).HasMaxLength(255);
                t.Property(t => t.AccessToken).IsRequired().HasMaxLength(1000);
                t.Property(t => t.DateCreated).IsRequired();
            });

            modelBuilder.Entity<ChallangeEmailModel>(c =>
            {
                c.HasKey(t => t.Id);
                c.Property(t => t.ExpiriationDate).IsRequired();
                c.Property(t => t.LockDate).IsRequired();
                c.Property(t => t.Login).IsRequired().HasMaxLength(150);
                c.Property(t => t.NewEmail).HasMaxLength(150);
                c.Property(t => t.Email).IsRequired().HasMaxLength(150);
                c.HasIndex(u => u.Email).IsUnique(true);
                c.Property(t => t.ChallangeCode).IsRequired().HasMaxLength(9);
            });

            modelBuilder.Entity<ChallangePasswordModel>(c =>
            {
                c.HasKey(t => t.Id);
                c.Property(t => t.ExpiriationDate).IsRequired();
                c.Property(t => t.LockDate).IsRequired();
                c.Property(t => t.PasswordSalt).IsRequired().HasMaxLength(255);
                c.Property(t => t.HashedPassword).IsRequired().HasMaxLength(255);
                c.Property(t => t.Login).IsRequired().HasMaxLength(150);
                c.Property(t => t.Email).IsRequired().HasMaxLength(150);
                c.HasIndex(u => u.Email).IsUnique(true);
                c.Property(t => t.ChallangePassword).IsRequired().HasMaxLength(15);
            });

            if (_config.GetValue<bool>("Application:IsDev"))
            {
                modelBuilder.Entity<ChallangeEmailModel>(c =>
            {
                c.HasData(new ChallangeEmailModel
                {
                    Id = DbSeed.ChallangeEmail.NotExpired.Id,
                    Login = DbSeed.ChallangeEmail.NotExpired.Login,
                    Email = DbSeed.ChallangeEmail.NotExpired.Email,
                    ExpiriationDate = DbSeed.ChallangeEmail.NotExpired.ExpiriationDate,
                    LockDate = DbSeed.ChallangeEmail.NotExpired.LockDate,
                    ChallangeCode = DbSeed.ChallangeEmail.NotExpired.ChallangeCode
                });

                c.HasData(new ChallangeEmailModel
                {
                    Id = DbSeed.ChallangeEmail.Expired.Id,
                    Login = DbSeed.ChallangeEmail.Expired.Login,
                    Email = DbSeed.ChallangeEmail.Expired.Email,
                    ExpiriationDate = DbSeed.ChallangeEmail.Expired.ExpiriationDate,
                    LockDate = DbSeed.ChallangeEmail.Expired.LockDate,
                    ChallangeCode = DbSeed.ChallangeEmail.Expired.ChallangeCode
                });
            });

                modelBuilder.Entity<ChallangePasswordModel>(c =>
                {
                    c.HasData(new ChallangePasswordModel
                    {
                        Id = DbSeed.ChallangePassword.NotExpired.Id,
                        Login = DbSeed.ChallangePassword.NotExpired.Login,
                        Email = DbSeed.ChallangePassword.NotExpired.Email,
                        LockDate = DbSeed.ChallangePassword.NotExpired.LockDate,
                        HashedPassword = DbSeed.ChallangePassword.NotExpired.HashedPassword,
                        PasswordSalt = DbSeed.ChallangePassword.NotExpired.PasswordSalt,
                        ExpiriationDate = DbSeed.ChallangePassword.NotExpired.ExpiriationDate,
                        ChallangePassword = DbSeed.ChallangePassword.NotExpired.ChallangePassword
                    });

                    c.HasData(new ChallangePasswordModel
                    {
                        Id = DbSeed.ChallangePassword.Expired.Id,
                        Login = DbSeed.ChallangePassword.Expired.Login,
                        Email = DbSeed.ChallangePassword.Expired.Email,
                        LockDate = DbSeed.ChallangePassword.Expired.LockDate,
                        PasswordSalt = DbSeed.ChallangePassword.Expired.PasswordSalt,
                        HashedPassword = DbSeed.ChallangePassword.Expired.HashedPassword,
                        ExpiriationDate = DbSeed.ChallangePassword.Expired.ExpiriationDate,
                        ChallangePassword = DbSeed.ChallangePassword.Expired.ChallangePassword
                    });
                });
            }
        }

        public DbSet<BlackListTokenModel> BlackListToken { get; set; }
        public DbSet<ChallangeEmailModel> ChallangeEmail { get; set; }
        public DbSet<ChallangePasswordModel> ChallangePassword { get; set; }
    }
}
