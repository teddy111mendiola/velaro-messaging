using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowIdToTwilioIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkflowId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TwilioIntegrations_WorkflowId",
                table: "TwilioIntegrations",
                column: "WorkflowId");

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Workflows_WorkflowId",
                table: "TwilioIntegrations",
                column: "WorkflowId",
                principalTable: "Workflows",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Workflows_WorkflowId",
                table: "TwilioIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwilioIntegrations_WorkflowId",
                table: "TwilioIntegrations");

            migrationBuilder.DropColumn(
                name: "WorkflowId",
                table: "TwilioIntegrations");
        }
    }
}
