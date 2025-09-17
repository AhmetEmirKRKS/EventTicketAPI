using EventTicketAPI.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventTicketAPI.Data
{
    public class EventTicketAPIDbContext : IdentityDbContext<User>
    {
        public EventTicketAPIDbContext(DbContextOptions<EventTicketAPIDbContext> options)
            : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Event>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
