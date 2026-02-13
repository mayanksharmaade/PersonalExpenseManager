using System.ComponentModel.DataAnnotations;

namespace PersonalExpenseManager.Core.Entities
{
    public class FamilyMember
    {
        [Key]
        public int MemberId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string Relationship { get; set; }  // Self, Spouse, Father, Mother, etc.

        [StringLength(50)]
        public string EmploymentType { get; set; } // Casual, FullTime, Retired, Student

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Income> Incomes { get; set; }
        public virtual ICollection<Expense> Expenses { get; set; }
    }
}
