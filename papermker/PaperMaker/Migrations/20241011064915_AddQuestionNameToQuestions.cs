using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaperMaker.Migrations
{
    /// <inheritdoc />
    public partial class AddQuestionNameToQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QuestionName",
                table: "Questions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuestionName",
                table: "Questions");
        }
    }
}
