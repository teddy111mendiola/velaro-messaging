using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class addAIConfigToConvo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AIConfigurationId",
                table: "AutomationJobs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AutomationJobs_AIConfigurationId",
                table: "AutomationJobs",
                column: "AIConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutomationJobs_AIConfigurations_AIConfigurationId",
                table: "AutomationJobs",
                column: "AIConfigurationId",
                principalTable: "AIConfigurations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutomationJobs_AIConfigurations_AIConfigurationId",
                table: "AutomationJobs");

            migrationBuilder.DropIndex(
                name: "IX_AutomationJobs_AIConfigurationId",
                table: "AutomationJobs");

            migrationBuilder.DropColumn(
                name: "AIConfigurationId",
                table: "AutomationJobs");
        }
    }
}
