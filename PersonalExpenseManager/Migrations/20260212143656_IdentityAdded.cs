using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalExpenseManager.Migrations
{
    /// <inheritdoc />
    public partial class IdentityAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1", null, "Admin", "ADMIN" },
                    { "2", null, "User", "USER" }
                });

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2906));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2908));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2909));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2911));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2912));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2913));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2914));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2914));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2915));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "EmploymentType" },
                values: new object[] { new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2724), "Full Time" });

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2725));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2726));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2883));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2886));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2887));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 14, 36, 51, 614, DateTimeKind.Utc).AddTicks(2888));

            migrationBuilder.CreateIndex(
                name: "IX_Users_AppUserId",
                table: "Users",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_AspNetUsers_AppUserId",
                table: "Users",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_AspNetUsers_AppUserId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_Users_AppUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7337));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7340));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7340));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7341));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7342));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7343));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7343));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7344));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7345));

            migrationBuilder.UpdateData(
                table: "ExpenseCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7346));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7207));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "EmploymentType" },
                values: new object[] { new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7210), "FullTime" });

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7211));

            migrationBuilder.UpdateData(
                table: "FamilyMembers",
                keyColumn: "MemberId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7212));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7318));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7321));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7322));

            migrationBuilder.UpdateData(
                table: "IncomeCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 6, 32, 25, 249, DateTimeKind.Utc).AddTicks(7323));
        }
    }
}
