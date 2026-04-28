using G_NET_12_EF02.Configrations;
using G_NET_12_EF02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_12_EF02
{
    internal class EventHubDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHubEF02;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Event> Events { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Registration> Registrations { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Registration>().HasKey(r => new { r.EventId, r.OwnerId });
            modelBuilder.Entity<Registration>().Property(r => r.RegistrationDate).HasDefaultValueSql("GETDATE()");

            modelBuilder.ApplyConfiguration(new EventConfigration());
        }

    }
}
