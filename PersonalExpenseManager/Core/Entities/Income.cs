using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalExpenseManager.Core.Entities
{
    public class Income
    {
        [Key]
        public int IncomeId { get; set; }

        [ForeignKey("FamilyMember")]
        public int MemberId { get; set; }

        [ForeignKey("IncomeCategory")]
        public int CategoryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime IncomeDate { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Source { get; set; } // Company name, pension authority, etc.

        public bool IsRecurring { get; set; } = false;

        [StringLength(50)]
        public string RecurringFrequency { get; set; } // Monthly, Weekly, etc.

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual FamilyMember FamilyMember { get; set; }
        public virtual IncomeCategory IncomeCategory { get; set; }
    }
}
