using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class updateAIConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AIConfigurations",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "AIConfigurations");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AIConfigurations",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "AIConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "AIConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AIConfigurations_SiteId_TeamId_Name",
                table: "AIConfigurations",
                columns: new[] { "SiteId", "TeamId", "Name" },
                unique: true,
                filter: "[Name] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AIConfigurations_SiteId_TeamId_Name",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "AIConfigurations");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Id",
                table: "AIConfigurations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AIConfigurations",
                table: "AIConfigurations",
                column: "Id");
        }
    }
}
