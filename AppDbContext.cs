using System;
using Microsoft.EntityFrameworkCore;

namespace PersonalFinanceTracker
{
    public class AppDbContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Transactions.db");
        }
    }
}