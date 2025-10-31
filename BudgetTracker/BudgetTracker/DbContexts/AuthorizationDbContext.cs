using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.DbContexts
{
    public class AuthorizationDbContext : DbContext
    {
        public AuthorizationDbContext(DbContextOptions<AuthorizationDbContext> options) : base(options)
        {
        }

        public AuthorizationDbContext()
        {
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
                c.Property(t => t.Email).IsRequired().HasMaxLength(150);
                c.Property(t => t.ChallangeCode).IsRequired().HasMaxLength(9);
            });

            modelBuilder.Entity<ChallangeEmailModel>(c =>
            {
                c.HasData(new ChallangeEmailModel
                {
                    Id = DbSeed.Confirm.ChallangeNotExpired.Id,
                    Login = DbSeed.Confirm.ChallangeNotExpired.Login,
                    Email = DbSeed.Confirm.ChallangeNotExpired.Email,
                    ExpiriationDate = DbSeed.Confirm.ChallangeNotExpired.ExpiriationDate,
                    ChallangeCode = DbSeed.Confirm.ChallangeNotExpired.ChallangeCode
                });
            });

            modelBuilder.Entity<ChallangeEmailModel>(c =>
            {
                c.HasData(new ChallangeEmailModel
                {
                    Id = DbSeed.Confirm.ChallangeExpired.Id,
                    Login = DbSeed.Confirm.ChallangeExpired.Login,
                    Email = DbSeed.Confirm.ChallangeExpired.Email,
                    ExpiriationDate = DbSeed.Confirm.ChallangeExpired.ExpiriationDate,
                    ChallangeCode = DbSeed.Confirm.ChallangeExpired.ChallangeCode
                });
            });
        }

        public DbSet<BlackListTokenModel> BlackListToken { get; set; }
        public DbSet<ChallangeEmailModel> ChallangeEmail { get; set; }
    }
}
