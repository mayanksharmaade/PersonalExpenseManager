using System.ComponentModel.DataAnnotations;

namespace PersonalExpenseManager.Shared.DTOs
{
    public class CreateExpenseDTO
    {
        [Required]
        public int MemberId { get; set; }
        [Required]
        public int CategoryId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; } = DateTime.Now;

        public string Description { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsRecurring { get; set; }
        public string RecurringFrequency { get; set; }
    }
}
