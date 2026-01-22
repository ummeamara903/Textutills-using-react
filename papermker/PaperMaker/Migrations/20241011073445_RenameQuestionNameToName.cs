using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaperMaker.Migrations
{
    /// <inheritdoc />
    public partial class RenameQuestionNameToName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QuestionName",
                table: "Questions",
                newName: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Questions",
                newName: "QuestionName");
        }
    }
}
