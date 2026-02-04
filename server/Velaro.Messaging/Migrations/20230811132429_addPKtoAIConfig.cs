using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class addPKtoAIConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AIConfigurations_SiteId_TeamId_Name",
                table: "AIConfigurations");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "AIConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AIConfigurations",
                table: "AIConfigurations",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateIndex(
                name: "IX_AIConfigurations_SiteId_TeamId_Name",
                table: "AIConfigurations",
                columns: new[] { "SiteId", "TeamId", "Name" },
                unique: true,
                filter: "[Name] IS NOT NULL");
        }
    }
}
