using EngineeringPMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.SqlServer;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EngineeringPMS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public DbSet<User> Users => Set<User>();

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<TimesheetEntry> TimesheetEntries => Set<TimesheetEntry>();

        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
            }
            optionsBuilder.UseSqlServer(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // User constraints
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasMaxLength(100);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(256);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            // Project constraints
            modelBuilder.HasSequence<int>("ProjectNumberSequence")
                .StartsAt(1001)
                .IncrementsBy(1);
           
            modelBuilder.Entity<Project>()
                .Property(p => p.ProjectNumber)
                .HasDefaultValueSql("NEXT VALUE FOR ProjectNumberSequence");

            modelBuilder.Entity<Project>()
                .HasIndex(p => p.ProjectNumber)
                .IsUnique();

            // TimesheetEntry constraints
            modelBuilder.Entity<TimesheetEntry>()
                  .Property(t => t.HoursWorked)
                  .HasPrecision(4, 2);
            //
            modelBuilder.Entity<TimesheetEntry>()
             .ToTable(t => t.HasCheckConstraint(
         "CK_TimesheetEntries_HoursWorked_Range",
         "[HoursWorked] > 0 AND [HoursWorked] <= 12"));


            // User - TimesheetEntry (One-to-Many)
            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(t => t.User)
                .WithMany(u => u.TimesheetEntries)
                .HasForeignKey(t => t.UserId);

            // Project - TimesheetEntry (One-to-Many)
            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(t => t.Project)
                .WithMany(p => p.TimesheetEntries)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }
}



