using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AIConfigScrapedUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AIConfigurationScrapedUrls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AIConfigurationId = table.Column<int>(type: "int", nullable: false),
                    ScrapedUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AIConfigurationScrapedUrls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AIConfigurationScrapedUrls_AIConfigurations_AIConfigurationId",
                        column: x => x.AIConfigurationId,
                        principalTable: "AIConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AIConfigurationScrapedUrls_AIConfigurationId",
                table: "AIConfigurationScrapedUrls",
                column: "AIConfigurationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AIConfigurationScrapedUrls");
        }
    }
}
