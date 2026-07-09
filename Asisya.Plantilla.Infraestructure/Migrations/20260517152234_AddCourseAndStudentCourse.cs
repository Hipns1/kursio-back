using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Asisya.Plantilla.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseAndStudentCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Phase_Order",
                schema: "learning",
                table: "Phase");

            // 1. Create Course table first
            migrationBuilder.CreateTable(
                name: "Course",
                schema: "learning",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Icon = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Course_Order",
                schema: "learning",
                table: "Course",
                column: "Order",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Course_Slug",
                schema: "learning",
                table: "Course",
                column: "Slug",
                unique: true);

            // 2. Insert the default .NET Backend course so existing phases can reference it
            migrationBuilder.Sql(@"
                INSERT INTO learning.""Course"" (""Slug"", ""Name"", ""Description"", ""Icon"", ""Color"", ""Order"", ""IsDefault"", ""CreatedAt"")
                VALUES ('net-backend', '.NET Backend Architecture', 'De C# básico a Clean Architecture con EF Core y CQRS', '🏗️', '#6366f1', 1, true, NOW())
            ");

            // 3. Add CourseId column to Phase with a temp default pointing to the new course
            migrationBuilder.AddColumn<long>(
                name: "CourseId",
                schema: "learning",
                table: "Phase",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            // 4. Assign all existing phases to the .NET Backend course
            migrationBuilder.Sql(@"
                UPDATE learning.""Phase""
                SET ""CourseId"" = (SELECT ""Id"" FROM learning.""Course"" WHERE ""Slug"" = 'net-backend')
            ");

            // 5. Now add the FK constraint
            migrationBuilder.AddForeignKey(
                name: "FK_Phase_Course_CourseId",
                schema: "learning",
                table: "Phase",
                column: "CourseId",
                principalSchema: "learning",
                principalTable: "Course",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.CreateIndex(
                name: "IX_Phase_CourseId_Order",
                schema: "learning",
                table: "Phase",
                columns: new[] { "CourseId", "Order" },
                unique: true);

            // 6. Create StudentCourse join table
            migrationBuilder.CreateTable(
                name: "StudentCourse",
                schema: "learning",
                columns: table => new
                {
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentCourse", x => new { x.StudentId, x.CourseId });
                    table.ForeignKey(
                        name: "FK_StudentCourse_Course_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "learning",
                        principalTable: "Course",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentCourse_Student_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "learning",
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentCourse_CourseId",
                schema: "learning",
                table: "StudentCourse",
                column: "CourseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Phase_Course_CourseId",
                schema: "learning",
                table: "Phase");

            migrationBuilder.DropTable(
                name: "StudentCourse",
                schema: "learning");

            migrationBuilder.DropTable(
                name: "Course",
                schema: "learning");

            migrationBuilder.DropIndex(
                name: "IX_Phase_CourseId_Order",
                schema: "learning",
                table: "Phase");

            migrationBuilder.DropColumn(
                name: "CourseId",
                schema: "learning",
                table: "Phase");

            migrationBuilder.CreateIndex(
                name: "IX_Phase_Order",
                schema: "learning",
                table: "Phase",
                column: "Order",
                unique: true);
        }
    }
}
