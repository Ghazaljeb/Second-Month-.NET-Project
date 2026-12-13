using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PersonalFinanceTracker
{
    public class JsonDataRepository : IDataRepository
    {
        private readonly string _filepath = "Transactions.json";

        public IEnumerable<Transaction> GetTransactions()
        {
            if (File.Exists(_filepath))
            {
                try
                {
                    string FileText = File.ReadAllText(_filepath);
                    List<Transaction> transactions = JsonSerializer.Deserialize<List<Transaction>>(FileText);
                    return transactions;
                }
                catch(Exception  ex)
                {
                    Console.WriteLine($"Error Message: {ex.Message}");
                    return new List<Transaction>();
                }
            }
            else
            {
                return new List<Transaction>();
            }
        }
        public void SaveTransactions(IEnumerable<Transaction> transactions)
        {
            string JsonFileText = JsonSerializer.Serialize(transactions);
            File.WriteAllText(_filepath, JsonFileText );
        }
    }
}