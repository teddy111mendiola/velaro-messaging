using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class addSurveyOptions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Options",
                table: "SurveyQuestions",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Options",
                table: "SurveyQuestions");
        }
    }
}
