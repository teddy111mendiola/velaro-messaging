using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class addConvoToSurveySubmission : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions");

            migrationBuilder.AlterColumn<long>(
                name: "ConversationId",
                table: "SurveySubmissions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions");

            migrationBuilder.AlterColumn<long>(
                name: "ConversationId",
                table: "SurveySubmissions",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
