using Microsoft.EntityFrameworkCore;
using WebApplication3.Models;

namespace WebApplication3.DAL
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Models.Member> Members { get; set; }
        public DbSet<Models.Profession> Professions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>()
                .HasOne(x => x.Profession)
                .WithMany(x => x.Members)
                .HasForeignKey(x => x.ProfessionId);

            base.OnModelCreating(modelBuilder);
        }
    }
}

