namespace PersonalExpenseManager.Shared.DTOs
{
    public class MemberExpenseDTO
    {
        public string MemberName { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Net => Income - Expense;
    }
}