using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddRunningToWorkflowJob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Running",
                table: "WorkflowJobs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Running",
                table: "WorkflowJobs");
        }
    }
}
