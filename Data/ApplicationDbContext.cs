using Assignment1.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendee>()
                .HasOne<Event>()
                .WithMany(e => e.Attendees)
                .HasForeignKey(a => a.EventId);
        }
    }
}
