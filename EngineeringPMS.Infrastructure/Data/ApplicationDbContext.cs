using EngineeringPMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EngineeringPMS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // User - TimesheetEntry (One-to-Many)
            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(t => t.User)
                .WithMany(u => u.TimesheetEntries)
                .HasForeignKey(t => t.UserId);

            // Project - TimesheetEntry (One-to-Many)
            modelBuilder.Entity<TimesheetEntry>()
                .HasOne(t => t.Project)
                .WithMany(p => p.TimesheetEntries)
                .HasForeignKey(t => t.ProjectId);
        }
        

        public DbSet<User> Users => Set<User>();

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<TimesheetEntry> TimesheetEntries => Set<TimesheetEntry>();
    }
}


