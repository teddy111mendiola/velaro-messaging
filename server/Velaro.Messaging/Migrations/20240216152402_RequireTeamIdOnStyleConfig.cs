using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class RequireTeamIdOnStyleConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
