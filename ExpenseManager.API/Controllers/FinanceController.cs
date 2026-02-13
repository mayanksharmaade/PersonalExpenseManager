using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonalExpenseManager.Services;
using PersonalExpenseManager.Shared.DTOs;

namespace ExpenseManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FinanceController : ControllerBase
    {
        private readonly IFinanceService _financeService;
       // private readonly IMLPredictionService _mlService;

        public FinanceController(IFinanceService financeService)
        {
            _financeService = financeService;
            //_mlService = mlService;
        }

        [HttpPost("income")]
        public async Task<ActionResult<IncomeDTO>> AddIncome([FromBody] CreateIncomeDTO incomeDto)
        {
            var result = await _financeService.AddIncomeAsync(incomeDto);
            return Ok(result);
        }

        [HttpPost("expense")]
        public async Task<ActionResult<ExpenseDTO>> AddExpense([FromBody] CreateExpenseDTO expenseDto)
        {
            var result = await _financeService.AddExpenseAsync(expenseDto);
            return Ok(result);
        }

        [HttpGet("members")]
        public async Task<ActionResult<IEnumerable<FamilyMemberDTO>>> GetFamilyMembers()
        {
            var result = await _financeService.GetFamilyMembersAsync();
            return Ok(result);
        }

        [HttpGet("income-categories")]
        public async Task<ActionResult<IEnumerable<IncomeCategoryDTO>>> GetIncomeCategories()
        {
            var result = await _financeService.GetIncomeCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("expense-categories")]
        public async Task<ActionResult<IEnumerable<ExpenseCategoryDTO>>> GetExpenseCategories()
        {
            var result = await _financeService.GetExpenseCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("monthly-report/{year}/{month}")]
        public async Task<ActionResult<MonthlyReportsDTO>> GetMonthlyReport(int year, int month)
        {
            var result = await _financeService.GetMonthlyReportAsync(year, month);
            return Ok(result);
        }

       

        [HttpPost("categories/income")]
        public async Task<ActionResult<IncomeCategoryDTO>> AddIncomeCategory([FromBody] CreateCategoryDTO categoryDto)
        {
            var result = await _financeService.AddIncomeCategoryAsync(categoryDto.CategoryName, categoryDto.Description);
            return Ok(result);
        }

        [HttpPost("categories/expense")]
        public async Task<ActionResult<ExpenseCategoryDTO>> AddExpenseCategory([FromBody] CreateCategoryDTO categoryDto)
        {
            var result = await _financeService.AddExpenseCategoryAsync(categoryDto.CategoryName, categoryDto.Description);
            return Ok(result);
        }

        [HttpGet("incomes")]
        public async Task<ActionResult<IEnumerable<IncomeDTO>>> GetIncomes([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var result = await _financeService.GetIncomesByDateRangeAsync(startDate, endDate);
            return Ok(result);
        }

        [HttpGet("expenses")]
        public async Task<ActionResult<IEnumerable<ExpenseDTO>>> GetExpenses([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var result = await _financeService.GetExpensesByDateRangeAsync(startDate, endDate);
            return Ok(result);
        }
    }
}
