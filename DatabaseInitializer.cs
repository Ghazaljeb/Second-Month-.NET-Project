using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace PersonalFinanceTracker
{
    public class DatabaseInitializer
    {
        private readonly AppDbContext _context;

        public DatabaseInitializer(AppDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            try
            {
                _context.Database.Migrate();
                Console.WriteLine("Database Created Successfully!");

                SeedData();
            }
            catch (Exception  ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        private void SeedData()
        {
            try
            {
                if (!_context.Transactions.Any())
                {
                    Console.WriteLine("Adding new Data...");


                    var transactions = new List<Transaction>();

                    var transaction1 = new Transaction
                    {
                        Title = "Salary",
                        Amount = 6m,
                        Date = new DateTime(2026, 10, 23),
                        Category = "Earnings",
                        IsIncome = true
                    };
                    var transaction2 = new Transaction
                    {
                        Title = "Cafe",
                        Amount = 1m,
                        Date = DateTime.Now,
                        Category = "Soul and Food",
                        IsIncome = false
                    };
                    var transaction3 = new Transaction
                    {
                        Title = "NoteBook",
                        Amount = 3m,
                        Date = new DateTime(2026, 11, 10),
                        Category = "Study",
                        IsIncome = false
                    };
                    var transaction4 = new Transaction
                    {
                        Title = "SunScreen",
                        Amount = 2m,
                        Date = new DateTime(2026, 9, 2),
                        Category = "Beauty",
                        IsIncome = false
                    };
                    var transaction5 = new Transaction
                    {
                        Title = "Demand",
                        Amount = 5m,
                        Date = new DateTime(2026, 8, 12),
                        Category = "Earnings",
                        IsIncome = true
                    };

                    transactions.Add(transaction1);
                    transactions.Add(transaction2);
                    transactions.Add(transaction3);
                    transactions.Add(transaction4);
                    transactions.Add(transaction5);

                    _context.Transactions.AddRange(transactions);
                    _context.SaveChanges();
                }
                else
                {
                    Console.WriteLine("Database already contains Data, Skipping seeding process...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}