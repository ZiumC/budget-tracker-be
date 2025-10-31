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

            modelBuilder.Entity<ChallangeEmailModel>(t =>
            {
                t.HasKey(t => t.Id);
                t.Property(t => t.DateCreated);
                t.Property(t => t.Email).IsRequired().HasMaxLength(150);
                t.Property(t => t.ChallangeCode).IsRequired().HasMaxLength(9);
            });
        }

        public DbSet<BlackListTokenModel> BlackListToken { get; set; }
        public DbSet<ChallangeEmailModel> ChallangeEmail { get; set; }
    }
}
