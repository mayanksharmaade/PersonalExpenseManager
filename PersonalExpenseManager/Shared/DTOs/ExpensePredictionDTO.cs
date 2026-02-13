namespace PersonalExpenseManager.Shared.DTOs
{
    public class ExpensePredictionDTO
    {
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal PredictedAmount { get; set; }
        public DateTime PredictionDate { get; set; }
        public string PredictionPeriod { get; set; }
        public float Confidence { get; set; }
    }
}
