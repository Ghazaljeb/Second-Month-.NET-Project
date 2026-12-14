
﻿using System.Transactions;


namespace PersonalFinanceTracker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppDbContext appDbContext = new AppDbContext();
            DatabaseInitializer databaseInitializer = new DatabaseInitializer(appDbContext);

            Console.WriteLine("---Setup Your Storage---");
            Console.WriteLine("\n1. Sqlite Database");
            Console.WriteLine("\n2. Json File");
            Console.Write("Enter Your Option: ");
            string StorageOption = Console.ReadLine();
            int IntStorageOption = Convert.ToInt32(StorageOption);

            IDataRepository repository = null;

            if (IntStorageOption == 1)
            {
                repository = new SqliteDataRepository();
                Console.WriteLine("Sqlite Database Activated!");
            }
            else if (IntStorageOption == 2)
            {
                repository = new JsonDataRepository();
                Console.WriteLine("Json File Created!");
            }

            ReportService reportService = new ReportService(repository);

            while (true)
            {
                Console.WriteLine("---Welcome To Your Personal Finance Tracker---");
                Console.WriteLine("\n1. Add New Transaction");
                Console.WriteLine("\n2. Show All Transactions");
                Console.WriteLine("\n3. Show Transactions By Month");
                Console.WriteLine("\n4. Show Transactions By Category");
                Console.WriteLine("\n5. Show Transactions By Income");
                Console.WriteLine("\n6. Show Sum of Amounts");
                Console.WriteLine("\n7. Show Average Of Amounts");
                Console.WriteLine("\n8. Show Min And Max Amounts");
                Console.WriteLine("\n9. Exit");
                Console.Write("Enter Your Option: ");
                string Option = Console.ReadLine();
                int IntOption = Convert.ToInt32(Option);

                switch (IntOption)
                {
                    case 1:
                        Console.Write("Enter The Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Enter The Amount: ");
                        decimal amount = Convert.ToDecimal(Console.ReadLine());
                        Console.Write("Enter The Year: ");
                        int year = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter The Month: ");
                        int month = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter The Day: ");
                        int day = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter The Category: ");
                        string category = Console.ReadLine();
                        Console.Write("Enter The Income(true or false): ");
                        bool isincome = Convert.ToBoolean(Console.ReadLine());

                        var newTransaction = new Transaction
                        {
                            Title = title,
                            Amount = amount,
                            Date = new DateTime(year, month, day),
                            Category = category,
                            IsIncome = isincome
                        };

                        try
                        {
                            repository.SaveTransactions(new List<Transaction> { newTransaction });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case 2:
                        try
                        {
                            List<Transaction> transactions = repository.GetTransactions().ToList();
                            Console.WriteLine("Title | Amount | Date | Category | IsIncome");

                            foreach (Transaction transaction in transactions)
                            {
                                Console.WriteLine($"{transaction.Title}, {transaction.Amount}, {transaction.Date.ToShortDateString()}, {transaction.Category}, {transaction.IsIncome}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case 3:
                        Console.Write("Enter The Month: ");
                        int targetmonth = Convert.ToInt32(Console.ReadLine());

                        reportService.ShowReportByMonth(targetmonth);
                        break;

                    case 4:
                        Console.Write("Enter The Category: ");
                        string targetcategory = Console.ReadLine();

                        reportService.ShowReportByCategory(targetcategory);
                        break;

                    case 5:
                        Console.Write("Enter The Income(true or false): ");
                        bool targetisincome = Convert.ToBoolean(Console.ReadLine());

                        reportService.ShowReportByIsIncome(targetisincome);
                        break;

                    case 6:
                        reportService.ShowSumOfAmounts();
                        break;

                    case 7:
                        reportService.ShowAverageOfAmounts();
                        break;

                    case 8:
                        reportService.ShowMinAndMaxAmounts();
                        break;

                    case 9:
                        Console.WriteLine("Program is exiting...GoodBye and Goodluck!");
                        Console.ReadKey();
                        return;


                }
            }
        }
    }
}
