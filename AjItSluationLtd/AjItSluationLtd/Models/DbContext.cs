using Microsoft.EntityFrameworkCore;

namespace AjItSluationLtd.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Board> Boards { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<MonthlyReport> MonthlyReports { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<School>()
                 .HasOne(s => s.Board)
                 .WithMany(b => b.Schools)
                 .HasForeignKey(s => s.BoardId)
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MonthlyReport>()
                .HasOne(m => m.School)
                .WithMany(s => s.MonthlyReports)
                .HasForeignKey(m => m.SchoolId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
