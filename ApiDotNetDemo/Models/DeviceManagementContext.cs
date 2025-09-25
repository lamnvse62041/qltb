using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ApiDotNetDemo.Models
{
    public partial class DeviceManagementContext : DbContext
    {
        public DeviceManagementContext()
        {
        }

        public DeviceManagementContext(DbContextOptions<DeviceManagementContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Ticket> Tickets { get; set; } = null!;

        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=LOCALHOST\\SQLEXPRESS01;Database=DeviceIT;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.TicketID);

                entity.ToTable("Tickets");

                entity.Property(e => e.TicketID).HasMaxLength(450);

                //entity.Property(e => e.Status).IsRequired();

                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users"); 
                entity.HasKey(e => e.EmployeeID);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
