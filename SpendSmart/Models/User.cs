using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SpendSmart.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; } // Primary key

        [Required]
        public string Name { get; set; }

        public int Age { get; set; }

        public string Address { get; set; }

        public string Profession { get; set; }

        // Navigation property for Expenses
        public ICollection<Expense> Expenses { get; set; }
    }
}
