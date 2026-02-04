using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AIConfigurationAzureInformation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FollwUp",
                table: "AIConfigurations",
                newName: "FollowUp");

            migrationBuilder.AddColumn<string>(
                name: "AzureDeploymentName",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IndexName",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchEndpoint",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AzureDeploymentName",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "IndexName",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "SearchEndpoint",
                table: "AIConfigurations");

            migrationBuilder.RenameColumn(
                name: "FollowUp",
                table: "AIConfigurations",
                newName: "FollwUp");
        }
    }
}
