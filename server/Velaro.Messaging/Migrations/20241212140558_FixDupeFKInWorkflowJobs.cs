using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class FixDupeFKInWorkflowJobs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_NewConversationBaseId",
                table: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowJobs_NewConversationBaseId",
                table: "WorkflowJobs");

            migrationBuilder.DropColumn(
                name: "NewConversationBaseId",
                table: "WorkflowJobs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "NewConversationBaseId",
                table: "WorkflowJobs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowJobs_NewConversationBaseId",
                table: "WorkflowJobs",
                column: "NewConversationBaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_NewConversationBaseId",
                table: "WorkflowJobs",
                column: "NewConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id");
        }
    }
}
