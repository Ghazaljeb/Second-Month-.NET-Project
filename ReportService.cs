using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace PersonalFinanceTracker
{
    public class ReportService
    {
        private readonly AppDbContext _context;
        public ReportService(AppDbContext context)
        {
            _context = context;
        }

        public void ShowAllTransactions()
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }

            Console.WriteLine("---Show All Transactions---");
            foreach (var transaction in transactions)
            {
                string type = transaction.IsIncome ? "Income" : "Cost";
                Console.WriteLine($"Id:{transaction.Id},Title:{transaction.Title,-15},Amount:{transaction.Amount:N0},Date:{transaction.Date.StringToShortDate},Category:{transaction.Category,-10},Type:{type}");
            }
        }
        public void ShowReportByMonth(int month)
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }

            var reportsByMonth = transactions
                .Where(r => r.Month == month)
                .ToList();


            Console.WriteLine($"\n---Show Transactions of Month {month}");

            foreach (var report in reportsByMonth)
            {
                string type = report.IsIncome ? "Income" : "Cost";
                Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Category:{report.Category,-10},Type:{type}");
            }
        }
        public void ShowReportByCategory(string category)
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            var reportsByCategory = transactions
                .Where(r => r.Category == category)
                .ToList();

            Console.WriteLine($"\n---Show Transactions of Category {category}");

            foreach (var report in reportsByCategory)
            {
                string type = report.IsIncome ? "Income" : "Cost";
                Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Date:{report.Date.ShortToDateString},Type:{type}");
            }
        }
        public void ShowReportByIncome()
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            var reportsByIncome = transactions
                .Where(r => r.IsIncome)
                .ToList();

            Console.WriteLine($"\n---Show Transactions of Incomes");
            foreach (var report in reportsByIncome)
            {
                Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Date:{report.Date.ShortToDateString},Category:{report.Category,-10}");
            }
        }
        public void ShowSumOfAmounts()
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            decimal sumOfAmounts = transactions.Sum(a => a.Amount);

            Console.WriteLine($"\n---Show Sum of Amounts");
            Console.WriteLine($"Total Amount: {sumOfAmount:N0}");
        }
        public void ShowAverageOfAmounts()
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            decimal averageOfAmounts = transactions.Average(a => a.Amount);

            Console.WriteLine($"\n---Show Average of Amounts");
            Console.WriteLine($"Average: {averageOfAmounts:N2}");
        }
        public void ShowMinAndMaxAmounts()
        {
            var transactions = _context.Transactions.ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            decimal minOfAmounts = transactions.Min(r => r.Amount);

        }
    }
}