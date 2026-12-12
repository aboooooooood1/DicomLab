using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DicomLab
{
    public class AppDbContext : DbContext
    {
        public DbSet<ScanEntity> Scans => Set<ScanEntity>();

        public AppDbContext()
        {
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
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
