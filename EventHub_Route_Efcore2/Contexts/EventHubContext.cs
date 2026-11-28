using EventHub_Route_Efcore2.Configurations;
using EventHub_Route_Efcore2.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventHub_Route_Efcore2.Contexts
{
    internal class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrganizerProfile>(E =>
            {
                E.ToTable("OrganizerProfiles");
                E.HasKey(p => p.Id);
                E.Property(p => p.Bio).HasMaxLength(500);
                E.Property(p => p.WebsiteUrl).HasMaxLength(200);
                E.Property(p => p.LogoUrl).HasMaxLength(200);
                E.HasOne(p => p.Organizer)
                .WithOne(o => o.profile)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);

            });

            modelBuilder.Entity<Badge>(B =>
            {
                B.ToTable("Badges");
                B.HasKey(b => b.Id);
                B.Property(b => b.BadgeNumber).IsRequired();
                B.HasIndex(b => b.BadgeNumber).IsUnique();
                B.Property(b => b.IssueDate).IsRequired();
                B.Property(b => b.Tier).IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

                B.HasOne(b=> b.Attendee)
                .WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttendeeId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.ApplyConfiguration(new EventConfiguration());
        }

    }
}