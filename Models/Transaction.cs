using System;
using System.Collections.Generic;
using System.Text;

namespace BudgetApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public RecurrenceType Recurrence { get; set; }
        public DateTime? Date { get; set; }
        public DateTime StartDate { get; set; }
        public EndOption EndOption { get; set; }
        public int? EndYear { get; set; }
        public int? EndMonth { get; set; }

        public User User { get; set; }
        public Category Category { get; set; }
    }
}
