using BudgetApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BudgetApp.Services
{
    public interface IDataService
    {
        Task<List<User>> GetUsersAsync();
        Task<List<Category>> GetCategoriesAsync();

        Task<List<Transaction>> GetTransactionsAsync(int userId);
        Task<Transaction> AddTransactionAsync(Transaction t);
        Task DeleteTransactionAsync(int transactionId);
        Task UpdateTransactionAsync(Transaction t);
        Task<User> AddUserAsync(User user);
    }
}
