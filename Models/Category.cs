using System;
using System.Collections.Generic;
using System.Text;

namespace BudgetApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsIncome { get; set; } // true = inkomst, false = utgift
    }
}
