using BudgetApp.Data;
using BudgetApp.Models;
using BudgetApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BudgetApp.Services
{
    public class DataService : IDataService
    {
        private readonly AppDbContext _db;
        public DataService(AppDbContext db) => _db = db;

        public Task<List<User>> GetUsersAsync()
            => _db.Users.AsNoTracking().ToListAsync();

        public Task<List<Category>> GetCategoriesAsync()
            => _db.Categories.AsNoTracking().OrderByDescending(c => c.IsIncome).ThenBy(c => c.Name).ToListAsync();

        public Task<List<Transaction>> GetTransactionsAsync(int userId)
            => _db.Transactions
                  .Where(t => t.UserId == userId)
                  .Include(t => t.Category)
                  .AsNoTracking()
                  .ToListAsync();

        public async Task<Transaction> AddTransactionAsync(Transaction t)
        {
            _db.Transactions.Add(t);
            await _db.SaveChangesAsync();
            return t;
        }

        public async Task DeleteTransactionAsync(int transactionId)
        {
            var entity = await _db.Transactions.FindAsync(transactionId);
            if (entity is null) return;
            _db.Transactions.Remove(entity);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateTransactionAsync(Transaction t)
        {
            _db.Transactions.Update(t);
            await _db.SaveChangesAsync();
        }

        public async Task<User> AddUserAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }
    }
}
