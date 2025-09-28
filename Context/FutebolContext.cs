using Microsoft.EntityFrameworkCore;
using ApiFut.Models;

namespace ApiFut.Context
{
    public class FutebolContext : DbContext
    {
        public FutebolContext(DbContextOptions<FutebolContext> options) : base(options) { }

        public DbSet<Time> Times { get; set; }
        public DbSet<Liga> Ligas { get; set; }
        public DbSet<TimeLiga> TimeLigas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TimeLiga>()
                .HasKey(tl => new { tl.TimeId, tl.LigaId });

            modelBuilder.Entity<TimeLiga>()
                .HasOne(tl => tl.Time)
                .WithMany(t => t.TimeLigas)
                .HasForeignKey(tl => tl.TimeId);

            modelBuilder.Entity<TimeLiga>()
                .HasOne(tl => tl.Liga)
                .WithMany(l => l.TimeLigas)
                .HasForeignKey(tl => tl.LigaId);
        }
    }
}
