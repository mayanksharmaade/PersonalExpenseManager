using Microsoft.EntityFrameworkCore;
using PersonalExpenseManager.Core.Entities;
using PersonalExpenseManager.Infrastructure.Data;
using PersonalExpenseManager.Shared.DTOs;

namespace PersonalExpenseManager.Services.Services
{
    public class FinanceService:IFinanceService
    {
        private readonly ApplicationDbContext _context;

        public FinanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IncomeDTO> AddIncomeAsync(CreateIncomeDTO incomeDTO)
        {
            try
            {
                var income = new Income
                {
                    MemberId = incomeDTO.MemberId,
                    CategoryId = incomeDTO.CategoryId,
                    Amount = incomeDTO.Amount,
                    IncomeDate = incomeDTO.IncomeDate,
                    Description = incomeDTO.Description,
                    Source = incomeDTO.Source,
                    IsRecurring = incomeDTO.IsRecurring,
                    RecurringFrequency = incomeDTO.RecurringFrequency,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Incomes.Add(income);
                await _context.SaveChangesAsync();
                return await GetIncomeDTO(income.IncomeId);
            }
             catch (Exception ex)
            {
                throw new Exception(" An Exception occured while add income", ex);
            }

            return await GetIncomeDTO(2);
        }

        public async Task<ExpenseDTO> AddExpenseAsync(CreateExpenseDTO expenseDTO)
        {
            var expense = new Expense
            {
               // MemberId = expenseDTO.MemberId,
                CategoryId = expenseDTO.CategoryId,
                Amount = expenseDTO.Amount,
                ExpenseDate = expenseDTO.ExpenseDate,
                Description = expenseDTO.Description,
                PaymentMethod = expenseDTO.PaymentMethod,
                IsRecurring = expenseDTO.IsRecurring,
                RecurringFrequency = expenseDTO.RecurringFrequency,
                CreatedAt = DateTime.UtcNow
            };

            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return await GetExpenseDTO(expense.ExpenseId);
        }

        public async Task<IEnumerable<FamilyMemberDTO>> GetFamilyMembersAsync()
        {
            var members = await _context.FamilyMembers
                .Where(m => m.IsActive)
                .ToListAsync();

            var memberDTOs = new List<FamilyMemberDTO>();

            foreach (var member in members)
            {
                var totalIncome = await _context.Incomes
                    .Where(i => i.MemberId == member.MemberId)
                    .SumAsync(i => i.Amount);

                var totalExpenses = await _context.Expenses
                    .Where(e => e.MemberId == member.MemberId)
                    .SumAsync(e => e.Amount);

                memberDTOs.Add(new FamilyMemberDTO
                {
                    MemberId = member.MemberId,
                    Name = member.Name,
                    Relationship = member.Relationship,
                    EmploymentType = member.EmploymentType,
                    TotalIncome = totalIncome,
                    TotalExpenses = totalExpenses
                });
            }

            return memberDTOs;
        }

        public async Task<IEnumerable<IncomeCategoryDTO>> GetIncomeCategoriesAsync()
        {
            return await _context.IncomeCategories
                .Where(c => c.IsActive)
                .Select(c => new IncomeCategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ExpenseCategoryDTO>> GetExpenseCategoriesAsync()
        {
            return await _context.ExpenseCategories
                .Where(c => c.IsActive)
                .Select(c => new ExpenseCategoryDTO
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive
                })
                .ToListAsync();
        }

        public async Task<MonthlyReportsDTO> GetMonthlyReportAsync(int year, int month)
        {
            var totalIncome = await _context.Incomes
                .Where(i => i.IncomeDate.Year == year && i.IncomeDate.Month == month)
                .SumAsync(i => i.Amount);

            var totalExpenses = await _context.Expenses
                .Where(e => e.ExpenseDate.Year == year && e.ExpenseDate.Month == month)
                .SumAsync(e => e.Amount);

            var expensesByCategory = await _context.Expenses
                .Where(e => e.ExpenseDate.Year == year && e.ExpenseDate.Month == month)
                .Include(e => e.ExpenseCategory)
                .GroupBy(e => e.ExpenseCategory.CategoryName)
                .Select(g => new CategoryExpenseDTO
                {
                    CategoryName = g.Key,
                    Amount = g.Sum(e => e.Amount),
                    Percentage = totalExpenses > 0 ? (g.Sum(e => e.Amount) / totalExpenses) * 100 : 0
                })
                .ToListAsync();

            return new MonthlyReportsDTO
            {
                Year = year,
                Month = month,
                TotalIncome = totalIncome,
                TotalExpenses = totalExpenses,
                ExpenseByCategory = expensesByCategory
            };
        }

        public async Task<IEnumerable<IncomeDTO>> GetIncomesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Incomes
                .Where(i => i.IncomeDate >= startDate && i.IncomeDate <= endDate)
                .Include(i => i.FamilyMember)
                .Include(i => i.IncomeCategory)
                .Select(i => new IncomeDTO
                {
                    IncomeId = i.IncomeId,
                    MemberId = i.MemberId,
                    MemberName = i.FamilyMember.Name,
                    CategoryId = i.CategoryId,
                    CategoryName = i.IncomeCategory.CategoryName,
                    Amount = i.Amount,
                    IncomeDate = i.IncomeDate,
                    Description = i.Description,
                    Source = i.Source,
                    IsRecurring = i.IsRecurring
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ExpenseDTO>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Expenses
                .Where(e => e.ExpenseDate >= startDate && e.ExpenseDate <= endDate)
                .Include(e => e.FamilyMember)
                .Include(e => e.ExpenseCategory)
                .Select(e => new ExpenseDTO
                {
                    ExpenseId = e.ExpenseId,
                    MemberId = e.MemberId,
                    MemberName = e.FamilyMember.Name,
                    CategoryId = e.CategoryId,
                    CategoryName = e.ExpenseCategory.CategoryName,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    Description = e.Description,
                    PaymentMethod = e.PaymentMethod,
                    IsRecurring = e.IsRecurring
                })
                .ToListAsync();
        }

        public async Task<IncomeCategoryDTO> AddIncomeCategoryAsync(string categoryName, string description)
        {
            var category = new IncomeCategory
            {
                CategoryName = categoryName,
                Description = description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.IncomeCategories.Add(category);
            await _context.SaveChangesAsync();

            return new IncomeCategoryDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }

        public async Task<ExpenseCategoryDTO> AddExpenseCategoryAsync(string categoryName, string description)
        {
            var category = new ExpenseCategory
            {
                CategoryName = categoryName,
                Description = description,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ExpenseCategories.Add(category);
            await _context.SaveChangesAsync();

            return new ExpenseCategoryDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }

        private async Task<IncomeDTO> GetIncomeDTO(int incomeId)
        {
            return await _context.Incomes
                .Where(i => i.IncomeId == incomeId)
                .Include(i => i.FamilyMember)
                .Include(i => i.IncomeCategory)
                .Select(i => new IncomeDTO
                {
                    IncomeId = i.IncomeId,
                    MemberId = i.MemberId,
                    MemberName = i.FamilyMember.Name,
                    CategoryId = i.CategoryId,
                    CategoryName = i.IncomeCategory.CategoryName,
                    Amount = i.Amount,
                    IncomeDate = i.IncomeDate,
                    Description = i.Description,
                    Source = i.Source,
                    IsRecurring = i.IsRecurring
                })
                .FirstOrDefaultAsync();
        }

        private async Task<ExpenseDTO> GetExpenseDTO(int expenseId)
        {
            return await _context.Expenses
                .Where(e => e.ExpenseId == expenseId)
                .Include(e => e.FamilyMember)
                .Include(e => e.ExpenseCategory)
                .Select(e => new ExpenseDTO
                {
                    ExpenseId = e.ExpenseId,
                    MemberId = e.MemberId,
                    MemberName = e.FamilyMember.Name,
                    CategoryId = e.CategoryId,
                    CategoryName = e.ExpenseCategory.CategoryName,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    Description = e.Description,
                    PaymentMethod = e.PaymentMethod,
                    IsRecurring = e.IsRecurring
                })
                .FirstOrDefaultAsync();
        }

     
    }
}

