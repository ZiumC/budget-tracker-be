using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.DbContexts
{
    public class TokenDbContext : DbContext
    {
        public TokenDbContext(DbContextOptions<TokenDbContext> options) : base(options)
        {
        }

        public TokenDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<JwtTokenModel>(t =>
            {
                t.HasKey(t => t.Id);
                t.Property(t => t.Type).HasMaxLength(255);
                t.Property(t => t.AccessToken).IsRequired().HasMaxLength(1000);
                t.Property(t => t.DateCreated).IsRequired();
            });
        }

        public DbSet<JwtTokenModel> JwtToken { get; set; }
    }
}
