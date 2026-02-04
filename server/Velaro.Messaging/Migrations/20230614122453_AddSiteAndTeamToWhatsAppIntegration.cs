using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddSiteAndTeamToWhatsAppIntegration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "WhatsAppIntegrations");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "WhatsAppIntegrations",
                newName: "SiteId");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "WhatsAppIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "WhatsAppIntegrations",
                newName: "TenantId");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "WhatsAppIntegrations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "WhatsAppIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
