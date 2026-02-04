using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddReturningToNodeToWorkflowJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProcessingNodeId",
                table: "WorkflowJobs");

            migrationBuilder.AddColumn<string>(
                name: "Error",
                table: "WorkflowJobs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReturningToNode",
                table: "WorkflowJobs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Error",
                table: "WorkflowJobs");

            migrationBuilder.DropColumn(
                name: "ReturningToNode",
                table: "WorkflowJobs");

            migrationBuilder.AddColumn<int>(
                name: "ProcessingNodeId",
                table: "WorkflowJobs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
