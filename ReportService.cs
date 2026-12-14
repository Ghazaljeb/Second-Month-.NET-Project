using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace PersonalFinanceTracker
{
    public class ReportService
    {

        private readonly IDataRepository _context;
        public ReportService(IDataRepository context)

        {
            _context = context;
        }

        public void ShowAllTransactions()
        {
<
            var transactions = _context.GetTransactions().ToList();


            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }

            Console.WriteLine("---Show All Transactions---");
            foreach (var transaction in transactions)
            {
                string type = transaction.IsIncome ? "Income" : "Cost";

                Console.WriteLine($"Id:{transaction.Id},Title:{transaction.Title,-15},Amount:{transaction.Amount:N0},Date:{transaction.Date.ToShortDateString()},Category:{transaction.Category,-10},Type:{type}");

            }
        }
        public void ShowReportByMonth(int month)
        {

            try
            {
                var transactions = _context.GetTransactions();

                if (!transactions.Any())
                {
                    Console.WriteLine("There is still no Transaction!");
                    return;
                }

                var reportsByMonth = transactions
                    .Where(r => r.Date.Month == month)
                    .ToList();

                if (!reportsByMonth.Any())
                {
                    Console.WriteLine($"No Transactions Found in This month {month}.");
                    return;
                }


                Console.WriteLine($"\n---Show Transactions of Month {month}");

                foreach (var report in reportsByMonth)
                {
                    string type = report.IsIncome ? "Income" : "Cost";
                    Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Category:{report.Category,-10},Type:{type}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");

            }
        }
        public void ShowReportByCategory(string category)
        {

            var transactions = _context.GetTransactions().ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            var reportsByCategory = transactions
                .Where(r => r.Category == category)
                .ToList();


            if (!reportsByCategory.Any())
            {
                Console.WriteLine($"No Transaction Found in This category {category} ");
                return;
            }


            Console.WriteLine($"\n---Show Transactions of Category {category}");

            foreach (var report in reportsByCategory)
            {
                string type = report.IsIncome ? "Income" : "Cost";

                Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Date:{report.Date.ToShortDateString()},Type:{type}");
            }
        }
        public void ShowReportByIsIncome(bool isincome)
        {
            var transactions = _context.GetTransactions().ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction    !");
                return;
            }
            var reportsByIsIncome = transactions
                .Where(r => r.IsIncome)
                .ToList();

            if (!reportsByIsIncome.Any())
            {
                Console.WriteLine("No Transaction Found in This Income");
            }

            Console.WriteLine($"\n---Show Transactions of Incomes");
            foreach (var report in reportsByIsIncome)
            {
                Console.WriteLine($"Id:{report.Id},Title:{report.Title,-15},Amount:{report.Amount:N0},Date:{report.Date.ToShortDateString()},Category:{report.Category,-10}");

            }
        }
        public void ShowSumOfAmounts()
        {

            var transactions = _context.GetTransactions().ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;
            }
            decimal sumOfAmounts = transactions.Sum(a => a.Amount);

            Console.WriteLine($"\n---Show Sum of Amounts");

            Console.WriteLine($"Total Amount: {sumOfAmounts:N0}");
        }
        public void ShowAverageOfAmounts()
        {
            var transactions = _context.GetTransactions().ToList();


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

            var transactions = _context.GetTransactions();


            if (!transactions.Any())
            {
                Console.WriteLine("There is still no Transaction!");
                return;

            decimal minOfAmounts = transactions.Min(a => a.Amount);
            decimal maxOfAmounts = transactions.Max(a => a.Amount);

            Console.WriteLine($"\n---Show Min and Max of Amounts---");
            Console.WriteLine($"Min of Amounts: {minOfAmounts:N2}");
            Console.WriteLine($"Max of Amounts: {maxOfAmounts:N2}");

        }
    }
}