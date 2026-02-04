using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class RequireTeamIdOnLanguageConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
