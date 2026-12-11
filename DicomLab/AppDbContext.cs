using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DicomLab
{
    public class AppDbContext : DbContext
    {
        public DbSet<ScanEntity> Scans => Set<ScanEntity>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=scanStage3.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ScanEntity>()
                .HasIndex(scan => scan.SopInstanceUid)
                .IsUnique();
        }
    }
}
