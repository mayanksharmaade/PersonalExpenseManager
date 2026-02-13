using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalExpenseManager.Migrations
{
    /// <inheritdoc />
    public partial class Second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes");

            migrationBuilder.InsertData(
                table: "ExpenseCategories",
                columns: new[] { "CategoryId", "CategoryName", "CreatedAt", "Description", "IsActive" },
                values: new object[,]
                {
                    { 1, "Rent", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7337), "House rent", true },
                    { 2, "Groceries", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7340), "Food and groceries", true },
                    { 3, "Travel", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7340), "Transportation", true },
                    { 4, "EMI", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7341), "Loan EMIs", true },
                    { 5, "Utilities", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7342), "Electricity, water, gas", true },
                    { 6, "Shopping", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7343), "Shopping and personal items", true },
                    { 7, "Medical", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7343), "Healthcare expenses", true },
                    { 8, "Domestic Help", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7344), "Maid, cook salaries", true },
                    { 9, "Entertainment", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7345), "Movies, outings", true },
                    { 10, "Insurance", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7346), "Insurance premiums", true }
                });

            migrationBuilder.InsertData(
                table: "FamilyMembers",
                columns: new[] { "MemberId", "CreatedAt", "EmploymentType", "IsActive", "Name", "Relationship" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7207), "Casual", true, "You", "Self" },
                    { 2, new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7210), "FullTime", true, "Wife", "Spouse" },
                    { 3, new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7211), "Retired", true, "Father", "Father" },
                    { 4, new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7212), "Retired", true, "Mother", "Mother" }
                });

            migrationBuilder.InsertData(
                table: "IncomeCategories",
                columns: new[] { "CategoryId", "CategoryName", "CreatedAt", "Description", "IsActive" },
                values: new object[,]
                {
                    { 1, "Salary", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7318), "Monthly salary", true },
                    { 2, "Pension", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7321), "Retirement pension", true },
                    { 3, "Freelance", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7322), "Freelance work", true },
                    { 4, "Other", new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7323), "Other income sources", true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses",
                column: "CategoryId",
                principalTable: "ExpenseCategories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes",
                column: "CategoryId",
                principalTable: "IncomeCategories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_ExpenseCategories_CategoryId",
                table: "Expenses",
                column: "CategoryId",
                principalTable: "ExpenseCategories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_IncomeCategories_CategoryId",
                table: "Incomes",
                column: "CategoryId",
                principalTable: "IncomeCategories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
