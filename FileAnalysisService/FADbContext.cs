using Commons.Entity;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService
{
    public sealed class FADbContext : DbContext
    {
        public FADbContext(DbContextOptions<FADbContext> options) : base(options)
        {
        }
        public DbSet<Analysis> Analyzed { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Analysis>().HasKey(settings => settings.Id);
        }
    }
}
