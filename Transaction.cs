using System;

namespace PersonalFinanceTracker
{
    public class Transaction
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Datetime Date { get; set; } = Datetime.Now;
        public string Category { get; set; } = string.Empty;
        public bool IsIncome { get; set; }
    }
}