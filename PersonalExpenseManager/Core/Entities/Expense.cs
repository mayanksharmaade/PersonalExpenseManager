using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalExpenseManager.Core.Entities
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }

        [ForeignKey("FamilyMember")]
        public int MemberId { get; set; }

        [ForeignKey("ExpenseCategory")]
        public int CategoryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string PaymentMethod { get; set; } // Cash, Card, UPI, etc.

        public bool IsRecurring { get; set; } = false;

        [StringLength(50)]
        public string RecurringFrequency { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual FamilyMember FamilyMember { get; set; }
        public virtual ExpenseCategory ExpenseCategory { get; set; }
    }
}
