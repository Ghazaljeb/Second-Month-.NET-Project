using System.Collections.Generic;

namespace PersonalFinanceTracker
{
    public interface IDataRepository
    {
        IEnumerable<Transaction> GetTransactions();
        void SaveTransactions(IEnumerable<Transaction> transactions);
    }
}