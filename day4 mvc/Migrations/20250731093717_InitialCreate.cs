using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace day4_mvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeptName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DeptId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "DeptId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DeptId", "DeptName" },
                values: new object[,]
                {
                    { 1, "SD" },
                    { 2, "UI" },
                    { 3, "Mob" },
                    { 4, "Network" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Address", "Age", "DepartmentId", "Email", "Name", "Salary" },
                values: new object[,]
                {
                    { 1, "Cairo", 25, 1, "ahmed.ali@example.com", "Ahmed Ali", 5000.00m },
                    { 2, "Giza", 30, 2, "mona.said@example.com", "Mona Said", 7000.00m },
                    { 3, "Alexandria", 28, 3, "youssef.g@example.com", "Youssef Gamal", 6200.00m },
                    { 4, "Mansoura", 22, 1, "sara.fathy@example.com", "Sara Fathy", 4500.00m },
                    { 5, "Tanta", 35, 2, "khaled.n@example.com", "Khaled Nour", 9500.00m },
                    { 6, "Zagazig", 27, 3, "nour.hassan@example.com", "Nour Hassan", 7100.00m },
                    { 7, "Ismailia", 29, 1, "omar.adel@example.com", "Omar Adel", 8000.00m },
                    { 8, "Aswan", 32, 2, "laila.samir@example.com", "Laila Samir", 8800.00m },
                    { 9, "Fayoum", 26, 3, "hassan.omar@example.com", "Hassan Omar", 5700.00m },
                    { 10, "Luxor", 24, 4, "dina.nabil@example.com", "Dina Nabil", 5200.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentId",
                table: "Students",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
