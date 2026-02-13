namespace PersonalExpenseManager.Shared.DTOs
{
    public class FamilyMemberDTO
    {
        public int MemberId { get; set; }
        public string Name { get; set; }
        public string Relationship { get; set; }
        public string EmploymentType { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetAmount => TotalIncome - TotalExpenses;
    }
}
