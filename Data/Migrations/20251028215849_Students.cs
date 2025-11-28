using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EfFuncCallSK.Data.Migrations
{
    /// <inheritdoc />
    public partial class Students : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(
                        type: "TEXT",
                        maxLength: 256,
                        nullable: true
                    ),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(
                        type: "TEXT",
                        maxLength: 256,
                        nullable: true
                    ),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(
                        type: "TEXT",
                        maxLength: 256,
                        nullable: true
                    ),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table
                        .Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: true),
                    LastName = table.Column<string>(type: "TEXT", nullable: true),
                    School = table.Column<string>(type: "TEXT", nullable: true),
                    BirthYear = table.Column<int>(type: "INTEGER", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(
                        type: "TEXT",
                        maxLength: 128,
                        nullable: false
                    ),
                    ProviderKey = table.Column<string>(
                        type: "TEXT",
                        maxLength: 128,
                        nullable: false
                    ),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserLogins",
                        x => new { x.LoginProvider, x.ProviderKey }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(
                        type: "TEXT",
                        maxLength: 128,
                        nullable: false
                    ),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AspNetUserTokens",
                        x => new
                        {
                            x.UserId,
                            x.LoginProvider,
                            x.Name,
                        }
                    );
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "BirthYear", "FirstName", "LastName", "School" },
                values: new object[,]
                {
                    { 1, 2003, "Tom", "Max", "Nursing" },
                    { 2, 2005, "Ann", "Fay", "Mining" },
                    { 3, 2007, "Joe", "Sun", "Nursing" },
                    { 4, 2004, "Sue", "Fox", "Computing" },
                    { 5, 2003, "Ben", "Ray", "Mining" },
                    { 6, 2007, "Zoe", "Cox", "Business" },
                    { 7, 2003, "Sam", "Ray", "Mining" },
                    { 8, 2004, "Dan", "Ash", "Medicine" },
                    { 9, 2002, "Pat", "Lee", "Computing" },
                    { 10, 2004, "Kim", "Day", "Nursing" },
                    { 11, 2006, "Tim", "Rex", "Computing" },
                    { 12, 2007, "Rob", "Ram", "Nursing" },
                    { 13, 2002, "Jan", "Fry", "Mining" },
                    { 14, 2004, "Jim", "Tex", "Nursing" },
                    { 15, 2004, "Ben", "Kid", "Business" },
                    { 16, 2005, "Mia", "Chu", "Medicine" },
                    { 17, 2006, "Ted", "Tao", "Computing" },
                    { 18, 2007, "Amy", "Day", "Nursing" },
                    { 19, 2005, "Ian", "Roy", "Nursing" },
                    { 20, 2003, "Liz", "Kit", "Nursing" },
                    { 21, 2004, "Mat", "Tan", "Medicine" },
                    { 22, 2002, "Deb", "Roy", "Medicine" },
                    { 23, 2006, "Ana", "Ray", "Mining" },
                    { 24, 2006, "Lyn", "Poe", "Computing" },
                    { 25, 2003, "Amy", "Raj", "Nursing" },
                    { 26, 2007, "Kim", "Ash", "Mining" },
                    { 27, 2004, "Bec", "Kid", "Nursing" },
                    { 28, 2007, "Eva", "Fry", "Computing" },
                    { 29, 2003, "Eli", "Lap", "Business" },
                    { 30, 2006, "Sam", "Yim", "Nursing" },
                    { 31, 2002, "Joe", "Hui", "Mining" },
                    { 32, 2002, "Liz", "Jin", "Nursing" },
                    { 33, 2000, "Ric", "Kuo", "Business" },
                    { 34, 2004, "Pam", "Mak", "Computing" },
                    { 35, 2003, "Cat", "Yao", "Medicine" },
                    { 36, 2006, "Lou", "Zhu", "Mining" },
                    { 37, 2005, "Tom", "Dag", "Business" },
                    { 38, 2004, "Stu", "Day", "Business" },
                    { 39, 2004, "Tom", "Gad", "Mining" },
                    { 40, 2006, "Bob", "Bee", "Business" },
                    { 41, 2004, "Jim", "Ots", "Business" },
                    { 42, 2005, "Tom", "Mag", "Business" },
                    { 43, 2005, "Hal", "Doe", "Mining" },
                    { 44, 2006, "Roy", "Kim", "Mining" },
                    { 45, 2004, "Vis", "Cox", "Nursing" },
                    { 46, 2005, "Kay", "Aga", "Nursing" },
                    { 47, 2000, "Reo", "Hui", "Nursing" },
                    { 48, 2006, "Bob", "Roe", "Mining" },
                    { 49, 2007, "Jay", "Eff", "Computing" },
                    { 50, 2000, "Eva", "Chu", "Business" },
                    { 51, 2006, "Lex", "Rae", "Nursing" },
                    { 52, 2007, "Lin", "Dex", "Mining" },
                    { 53, 2007, "Liz", "Dag", "Business" },
                    { 54, 2002, "Ben", "Shy", "Computing" },
                    { 55, 2005, "Rob", "Bos", "Nursing" },
                    { 56, 2000, "Ali", "Mac", "Business" },
                    { 57, 2001, "Edi", "Gee", "Computing" },
                    { 58, 2005, "Eva", "Cao", "Mining" },
                    { 59, 2000, "Jun", "Lam", "Computing" },
                    { 60, 2005, "Eli", "Tao", "Computing" },
                    { 61, 2004, "Ana", "Bay", "Computing" },
                    { 62, 2003, "Gil", "Tal", "Mining" },
                    { 63, 2001, "Wes", "Dey", "Nursing" },
                    { 64, 2001, "Nea", "Tan", "Computing" },
                    { 65, 2005, "Ava", "Day", "Nursing" },
                    { 66, 2004, "Rie", "Ray", "Business" },
                    { 67, 2006, "Ken", "Sim", "Nursing" },
                    { 68, 2005, "Liz", "Kim", "Nursing" },
                    { 69, 2000, "Max", "Fur", "Mining" },
                    { 70, 2003, "Edi", "Kai", "Mining" },
                    { 71, 2005, "Joe", "Sha", "Business" },
                    { 72, 2001, "Gem", "Lin", "Nursing" },
                    { 73, 2004, "Ama", "Kam", "Nursing" },
                    { 74, 2005, "Zac", "Der", "Business" },
                    { 75, 2002, "Liz", "Car", "Nursing" },
                    { 76, 2004, "Kit", "Ngo", "Nursing" },
                    { 77, 2007, "Tom", "Ren", "Computing" },
                    { 78, 2003, "Kal", "Hon", "Nursing" },
                    { 79, 2006, "Avi", "Gil", "Business" },
                    { 80, 2005, "Ada", "Dao", "Business" },
                    { 81, 2002, "Eva", "Kim", "Mining" },
                    { 82, 2006, "Amy", "Kam", "Computing" },
                    { 83, 2005, "Noa", "Sim", "Business" },
                    { 84, 2001, "Ben", "Kai", "Computing" },
                    { 85, 2002, "Mae", "Car", "Business" },
                    { 86, 2001, "Mae", "Der", "Mining" },
                    { 87, 2002, "Lee", "Hon", "Business" },
                    { 88, 2005, "Gus", "Lin", "Business" },
                    { 89, 2002, "Ava", "Bay", "Nursing" },
                    { 90, 2005, "Ari", "Sim", "Mining" },
                    { 91, 2002, "Kai", "Lee", "Business" },
                    { 92, 2000, "Ali", "Doe", "Business" },
                    { 93, 2003, "Ivy", "Kim", "Computing" },
                    { 94, 2005, "Mia", "Sun", "Nursing" },
                    { 95, 2001, "Lia", "Fox", "Mining" },
                    { 96, 2000, "Ian", "Day", "Business" },
                    { 97, 2002, "Bra", "Tan", "Computing" },
                    { 98, 2003, "Eli", "Chu", "Business" },
                    { 99, 2001, "Max", "Cox", "Nursing" },
                    { 100, 2000, "Ann", "Kuo", "Business" },
                    { 101, 2003, "Liv", "Kim", "Computing" },
                    { 102, 2007, "Jay", "Tan", "Mining" },
                    { 103, 2004, "Ace", "Sun", "Nursing" },
                    { 104, 2005, "Kit", "Doe", "Business" },
                    { 105, 2006, "Kim", "Kay", "Nursing" },
                    { 106, 2006, "Lyn", "Bar", "Business" },
                    { 107, 2003, "Tae", "Sae", "Computing" },
                    { 108, 2007, "Pri", "Day", "Nursing" },
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId"
            );

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail"
            );

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AspNetRoleClaims");

            migrationBuilder.DropTable(name: "AspNetUserClaims");

            migrationBuilder.DropTable(name: "AspNetUserLogins");

            migrationBuilder.DropTable(name: "AspNetUserRoles");

            migrationBuilder.DropTable(name: "AspNetUserTokens");

            migrationBuilder.DropTable(name: "Students");

            migrationBuilder.DropTable(name: "AspNetRoles");

            migrationBuilder.DropTable(name: "AspNetUsers");
        }
    }
}
