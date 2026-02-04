using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddConversationNavPropInWorkflowJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId",
                unique: true,
                filter: "[WorkflowJobId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId");
        }
    }
}
