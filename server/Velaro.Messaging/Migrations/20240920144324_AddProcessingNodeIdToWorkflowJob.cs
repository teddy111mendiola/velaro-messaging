using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddProcessingNodeIdToWorkflowJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentHangfireId",
                table: "WorkflowJobs");

            migrationBuilder.AddColumn<int>(
                name: "ProcessingNodeId",
                table: "WorkflowJobs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessingNodeId",
                table: "WorkflowJobs");

            migrationBuilder.AddColumn<string>(
                name: "CurrentHangfireId",
                table: "WorkflowJobs",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
