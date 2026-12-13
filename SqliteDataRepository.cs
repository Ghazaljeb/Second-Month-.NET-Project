using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace PersonalFinanceTracker
{
    public class SqliteDataRepository : IDataRepository
    {
        private readonly string _databasesource = "Data Source=Transactions.db";

        public IEnumerable<Transaction> GetTransactions()
        {
            using (SqliteConnection connect = new SqliteConnection(_databasesource))
            {
                connect.Open();
                using (SqliteCommand command = new SqliteCommand("SELECT * FROM Transactions", connect))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            yield return new Transaction
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = Convert.ToString(reader["Title"]),
                                Amount = Convert.ToDecimal(reader["Amount"]),
                                Date = Convert.ToDateTime(reader["Date"]),
                                Category = Convert.ToString(reader["Category"]),
                                IsIncome = Convert.ToBoolean(reader["IsIncome"])
                            };
                        }
                    }
                }
            }
        }
        public void SaveTransactions(IEnumerable<Transaction> transactions)
        {
            using (SqliteConnection connection = new SqliteConnection(_databasesource))
            {
                connection.Open();
                foreach (var transaction in transactions)
                {
                    using (SqliteCommand command = new SqliteCommand("INSERT INTO Transactions(Id,Title,Amount,Date,Category,IsIncome) VALUES (@id, @title, @amount, @date, @category, @isincome)", connection))
                    {
                        command.Parameters.AddWithValue("@id", transaction.Id);
                        command.Parameters.AddWithValue("@title", transaction.Title);
                        command.Parameters.AddWithValue("@amount", transaction.Amount);
                        command.Parameters.AddWithValue("@date", transaction.Date);
                        command.Parameters.AddWithValue("@category", transaction.Category);
                        command.Parameters.AddWithValue("@isincome", transaction.IsIncome);
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}