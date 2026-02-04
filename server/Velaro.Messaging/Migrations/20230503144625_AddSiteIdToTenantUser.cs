using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddSiteIdToTenantUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "TenantUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TenantUsers_SiteId_UserName",
                table: "TenantUsers",
                columns: new[] { "SiteId", "UserName" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TenantUsers_SiteId_UserName",
                table: "TenantUsers");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "TenantUsers");
        }
    }
}
