using AppOrase.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AppOrase.Data
{
    public class OraseDbContext : DbContext
    {
        public DbSet<Tara> Tari { get; set; }
        public DbSet<Oras> Orase { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Orase.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Oras>()
                .HasOne(o => o.Tara)
                .WithMany()
                .HasForeignKey(o => o.CodTara);
        }
    }
}
