using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asisya.Plantilla.Infraestructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoursePrerequisites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Prerequisites",
                schema: "learning",
                table: "Course",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prerequisites",
                schema: "learning",
                table: "Course");
        }
    }
}
