using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace wt_lab12_12auth_validation_vasileva.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Students",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Students");
        }
    }
}
