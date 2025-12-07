using BudgetApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BudgetApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\MSSQLLocalDB;Database=BudgetAppDb;Trusted_Connection=True;");
            }
        }

        //Seed initial data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Martin" },
                new User { Id = 2, Name = "Johan" },
                new User { Id = 3, Name = "Ida" },
                new User { Id = 4, Name = "Kalle" },
                new User { Id = 5, Name = "Josephine" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Lön", IsIncome = true },
                new Category { Id = 2, Name = "Bidrag", IsIncome = true },
                new Category { Id = 3, Name = "Hobbyverksamhet", IsIncome = true },
                new Category { Id = 4, Name = "Nöje", IsIncome = false },
                new Category { Id = 5, Name = "Mat", IsIncome = false },
                new Category { Id = 6, Name = "Boende", IsIncome = false },
                new Category { Id = 7, Name = "Transport", IsIncome = false },
                new Category { Id = 8, Name = "Barn", IsIncome = false }
            );
        }
    }
}
