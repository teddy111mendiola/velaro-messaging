using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTeamWorkflowRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeamWorkflowRules");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TeamWorkflowRules",
                columns: table => new
                {
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    WorkflowRuleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamWorkflowRules", x => new { x.TeamId, x.WorkflowRuleId });
                    table.ForeignKey(
                        name: "FK_TeamWorkflowRules_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeamWorkflowRules_WorkflowRules_WorkflowRuleId",
                        column: x => x.WorkflowRuleId,
                        principalTable: "WorkflowRules",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeamWorkflowRules_WorkflowRuleId",
                table: "TeamWorkflowRules",
                column: "WorkflowRuleId");
        }
    }
}
