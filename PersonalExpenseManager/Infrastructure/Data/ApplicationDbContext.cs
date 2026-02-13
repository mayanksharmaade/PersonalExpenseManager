using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalExpenseManager.Core.Entities;


namespace PersonalExpenseManager.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<ApplicationRole> ApplicationRole { get; set; }
        public DbSet<FamilyMember> FamilyMembers { get; set; }
        public DbSet<IncomeCategory> IncomeCategories { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpensePrediction> ExpensePredictions { get; set; }
    
     protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Entity Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PasswordHash).IsRequired();
            });

            // FamilyMember Entity Configuration
            modelBuilder.Entity<FamilyMember>(entity =>
            {
                entity.HasKey(e => e.MemberId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // Income Entity Configuration
            modelBuilder.Entity<Income>(entity =>
            {
                entity.HasKey(e => e.IncomeId);
                entity.HasOne(e => e.FamilyMember)
                      .WithMany(fm => fm.Incomes)
                      .HasForeignKey(e => e.MemberId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.IncomeCategory)
                      .WithMany(ic => ic.Incomes)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            });

            // Expense Entity Configuration
            modelBuilder.Entity<Expense>(entity =>
            {
                entity.HasKey(e => e.ExpenseId);
                entity.HasOne(e => e.FamilyMember)
                      .WithMany(fm => fm.Expenses)
                      .HasForeignKey(e => e.MemberId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.ExpenseCategory)
                      .WithMany(ec => ec.Expenses)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            });

            // Seed Data
            modelBuilder.Entity<FamilyMember>().HasData(
                new FamilyMember { MemberId = 1, Name = "You", Relationship = "Self", EmploymentType = "Casual" },
                new FamilyMember { MemberId = 2, Name = "Wife", Relationship = "Spouse", EmploymentType = "Full Time" },
                new FamilyMember { MemberId = 3, Name = "Father", Relationship = "Father", EmploymentType = "Retired" },
                new FamilyMember { MemberId = 4, Name = "Mother", Relationship = "Mother", EmploymentType = "Retired" }
            );

            modelBuilder.Entity<IncomeCategory>().HasData(
                new IncomeCategory { CategoryId = 1, CategoryName = "Salary", Description = "Monthly salary" },
                new IncomeCategory { CategoryId = 2, CategoryName = "Pension", Description = "Retirement pension" },
                new IncomeCategory { CategoryId = 3, CategoryName = "Freelance", Description = "Freelance work" },
                new IncomeCategory { CategoryId = 4, CategoryName = "Other", Description = "Other income sources" }
            );

            modelBuilder.Entity<ExpenseCategory>().HasData(
                new ExpenseCategory { CategoryId = 1, CategoryName = "Rent", Description = "House rent" },
                new ExpenseCategory { CategoryId = 2, CategoryName = "Groceries", Description = "Food and groceries" },
                new ExpenseCategory { CategoryId = 3, CategoryName = "Travel", Description = "Transportation" },
                new ExpenseCategory { CategoryId = 4, CategoryName = "EMI", Description = "Loan EMIs" },
                new ExpenseCategory { CategoryId = 5, CategoryName = "Utilities", Description = "Electricity, water, gas" },
                new ExpenseCategory { CategoryId = 6, CategoryName = "Shopping", Description = "Shopping and personal items" },
                new ExpenseCategory { CategoryId = 7, CategoryName = "Medical", Description = "Healthcare expenses" },
                new ExpenseCategory { CategoryId = 8, CategoryName = "Domestic Help", Description = "Maid, cook salaries" },
                new ExpenseCategory { CategoryId = 9, CategoryName = "Entertainment", Description = "Movies, outings" },
                new ExpenseCategory { CategoryId = 10, CategoryName = "Insurance", Description = "Insurance premiums" }
            );
             modelBuilder.Entity<ApplicationRole>().HasData( 
                 new ApplicationRole { Id = "1", Name = "Admin", NormalizedName = "ADMIN" }, 
                 new ApplicationRole { Id = "2", Name = "User", NormalizedName = "USER" } );

        }
    }
    }
