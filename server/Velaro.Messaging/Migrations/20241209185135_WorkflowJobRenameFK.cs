using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class WorkflowJobRenameFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId1",
                table: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowJobs_ConversationBaseId1",
                table: "WorkflowJobs");

            migrationBuilder.DropColumn(
                name: "ConversationBaseId1",
                table: "WorkflowJobs");

            migrationBuilder.AlterColumn<long>(
                name: "ConversationBaseId",
                table: "WorkflowJobs",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<long>(
                name: "ConversationBaseId",
                table: "WorkflowJobs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ConversationBaseId1",
                table: "WorkflowJobs",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowJobs_ConversationBaseId1",
                table: "WorkflowJobs",
                column: "ConversationBaseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId1",
                table: "WorkflowJobs",
                column: "ConversationBaseId1",
                principalTable: "ConversationBases",
                principalColumn: "Id");
        }
    }
}
