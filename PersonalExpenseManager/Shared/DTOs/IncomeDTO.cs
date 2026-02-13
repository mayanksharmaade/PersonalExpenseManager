namespace PersonalExpenseManager.Shared.DTOs
{
    public class IncomeDTO
    {
        public int IncomeId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public DateTime IncomeDate { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public bool IsRecurring { get; set; }
    }
}
