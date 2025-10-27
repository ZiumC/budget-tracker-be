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
                t.Property(t => t.AccessToken).IsRequired().HasMaxLength(1000);
                t.Property(t => t.DateCreated).IsRequired();
                t.Property(t => t.TokenExpiriationDate).IsRequired();
            });
        }

        public DbSet<JwtTokenModel> JwtToken { get; set; }
    }
}
