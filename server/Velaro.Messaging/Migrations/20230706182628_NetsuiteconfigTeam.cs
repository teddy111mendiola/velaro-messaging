using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class NetsuiteconfigTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "NetSuiteConfigs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NetSuiteConfigs_TeamId",
                table: "NetSuiteConfigs",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_NetSuiteConfigs_Teams_TeamId",
                table: "NetSuiteConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteConfigs_Teams_TeamId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropIndex(
                name: "IX_NetSuiteConfigs_TeamId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "NetSuiteConfigs");
        }
    }
}
