using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class Deployment_RemoveVirtualSite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deployments_Site_SiteId",
                table: "Deployments");

            migrationBuilder.DropTable(
                name: "Site");

            migrationBuilder.DropIndex(
                name: "IX_Deployments_SiteId",
                table: "Deployments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Site",
                columns: table => new
                {
                    SiteID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Site", x => x.SiteID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Deployments_SiteId",
                table: "Deployments",
                column: "SiteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deployments_Site_SiteId",
                table: "Deployments",
                column: "SiteId",
                principalTable: "Site",
                principalColumn: "SiteID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
