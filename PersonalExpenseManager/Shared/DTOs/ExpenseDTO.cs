namespace PersonalExpenseManager.Shared.DTOs
{
    public class ExpenseDTO
    {
        public int ExpenseId { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsRecurring { get; set; }
    }
}
