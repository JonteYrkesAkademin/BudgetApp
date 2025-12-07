using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace BudgetApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
