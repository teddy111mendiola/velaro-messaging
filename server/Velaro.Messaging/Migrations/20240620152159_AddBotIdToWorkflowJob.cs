using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddBotIdToWorkflowJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BotId",
                table: "WorkflowJobs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowJobs_BotId",
                table: "WorkflowJobs",
                column: "BotId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_BotProfiles_BotId",
                table: "WorkflowJobs",
                column: "BotId",
                principalTable: "BotProfiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_BotProfiles_BotId",
                table: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowJobs_BotId",
                table: "WorkflowJobs");

            migrationBuilder.DropColumn(
                name: "BotId",
                table: "WorkflowJobs");
        }
    }
}
