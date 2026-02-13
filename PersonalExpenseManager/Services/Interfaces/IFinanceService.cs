using PersonalExpenseManager.Shared.DTOs;

namespace PersonalExpenseManager.Services
{
    public interface IFinanceService
    {
        Task<IncomeDTO> AddIncomeAsync(CreateIncomeDTO income);
        Task<ExpenseDTO> AddExpenseAsync(CreateExpenseDTO expense);
        Task<IEnumerable<FamilyMemberDTO>> GetFamilyMembersAsync();
        Task<IEnumerable<IncomeCategoryDTO>> GetIncomeCategoriesAsync();
        Task<IEnumerable<ExpenseCategoryDTO>> GetExpenseCategoriesAsync();
        Task<MonthlyReportsDTO> GetMonthlyReportAsync(int year, int month);
        Task<IEnumerable<IncomeDTO>> GetIncomesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<ExpenseDTO>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IncomeCategoryDTO> AddIncomeCategoryAsync(string categoryName, string description);
        Task<ExpenseCategoryDTO> AddExpenseCategoryAsync(string categoryName, string description);
    }
}
