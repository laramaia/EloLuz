using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RedeLuz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnsQuizzes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttentionLevel",
                table: "QuizOption",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "QuizOption",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttentionLevel",
                table: "QuizOption");

            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "QuizOption");
        }
    }
}
