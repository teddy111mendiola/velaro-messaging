using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AgentActivity_AgentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "AgentActivities",
                newName: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_AgentActivities_AgentId",
                table: "AgentActivities",
                column: "AgentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AgentActivities_WorkspaceUsers_AgentId",
                table: "AgentActivities",
                column: "AgentId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgentActivities_WorkspaceUsers_AgentId",
                table: "AgentActivities");

            migrationBuilder.DropIndex(
                name: "IX_AgentActivities_AgentId",
                table: "AgentActivities");

            migrationBuilder.RenameColumn(
                name: "AgentId",
                table: "AgentActivities",
                newName: "SiteId");
        }
    }
}
