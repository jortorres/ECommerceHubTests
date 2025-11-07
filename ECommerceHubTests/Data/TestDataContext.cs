using Microsoft.EntityFrameworkCore;

namespace ECommerceHubTests.Data
{
    public class TestDataContext : DbContext
    {
        public DbSet<UserCredential> UserCredentials => Set<UserCredential>();

        public TestDataContext(DbContextOptions<TestDataContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserCredential>().HasKey(u => u.Id);
        }
    }
}