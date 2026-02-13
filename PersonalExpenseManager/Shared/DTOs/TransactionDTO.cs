namespace PersonalExpenseManager.Shared.DTOs
{
    public class TransactionDTO
    {
        public DateTime Date { get; set; }
        public string MemberName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } // Income or Expense
    }
}
