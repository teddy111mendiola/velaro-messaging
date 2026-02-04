using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class LanguageAndStyleConfigRefactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_MessengerStyleConfigBrands_MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropTable(
                name: "MessengerStyleConfigDomains");

            migrationBuilder.DropTable(
                name: "MessengerStyleConfigBrands");

            migrationBuilder.DropIndex(
                name: "IX_MessengerStyleConfigs_MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropIndex(
                name: "IX_MessengerStyleConfigs_TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropIndex(
                name: "IX_MessengerLanguageConfigs_TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "MessengerStyleConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "MessengerLanguageConfigs");

            migrationBuilder.AddColumn<int>(
                name: "MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MessengerStyleConfigBrands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessengerStyleConfigBrands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MessengerStyleConfigDomains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessengerStyleConfigBrandId = table.Column<int>(type: "int", nullable: false),
                    Domain = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessengerStyleConfigDomains", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MessengerStyleConfigDomains_MessengerStyleConfigBrands_MessengerStyleConfigBrandId",
                        column: x => x.MessengerStyleConfigBrandId,
                        principalTable: "MessengerStyleConfigBrands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MessengerStyleConfigs_MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs",
                column: "MessengerStyleConfigBrandId",
                unique: true,
                filter: "[MessengerStyleConfigBrandId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MessengerStyleConfigs_TeamId",
                table: "MessengerStyleConfigs",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_MessengerLanguageConfigs_TeamId",
                table: "MessengerLanguageConfigs",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_MessengerStyleConfigDomains_MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigDomains",
                column: "MessengerStyleConfigBrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_MessengerStyleConfigBrands_MessengerStyleConfigBrandId",
                table: "MessengerStyleConfigs",
                column: "MessengerStyleConfigBrandId",
                principalTable: "MessengerStyleConfigBrands",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
