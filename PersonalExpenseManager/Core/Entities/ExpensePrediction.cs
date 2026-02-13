using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalExpenseManager.Core.Entities
{
    public class ExpensePrediction
    {
        [Key]
        public int PredictionId { get; set; }

        [ForeignKey("FamilyMember")]
        public int MemberId { get; set; }

        [ForeignKey("ExpenseCategory")]
        public int CategoryId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PredictedAmount { get; set; }

        public DateTime PredictionDate { get; set; }

        [StringLength(50)]
        public string PredictionPeriod { get; set; }

        public float Confidence { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual FamilyMember FamilyMember { get; set; }
        public virtual ExpenseCategory ExpenseCategory { get; set; }
    }
}
