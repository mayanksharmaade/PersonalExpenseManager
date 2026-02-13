namespace PersonalExpenseManager.Shared.DTOs
{
    public class MonthlyReportsDTO
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetSavings => TotalIncome - TotalExpenses;
        public List<CategoryExpenseDTO> ExpenseByCategory { get; set; } = new();
        public List<MemberExpenseDTO> ExpenseByMember { get; set; } = new();
    }
}
