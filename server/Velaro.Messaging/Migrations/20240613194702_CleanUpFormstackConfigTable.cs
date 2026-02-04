using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class CleanUpFormstackConfigTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormstackConfigs_Teams_TeamId",
                table: "FormstackConfigs");

            migrationBuilder.DropIndex(
                name: "IX_FormstackConfigs_TeamId",
                table: "FormstackConfigs");

            migrationBuilder.DropColumn(
                name: "Company",
                table: "FormstackConfigs");

            migrationBuilder.DropColumn(
                name: "RestletUrl",
                table: "FormstackConfigs");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "FormstackConfigs");

            migrationBuilder.DropColumn(
                name: "TokenSecret",
                table: "FormstackConfigs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "FormstackConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RestletUrl",
                table: "FormstackConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "FormstackConfigs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenSecret",
                table: "FormstackConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormstackConfigs_TeamId",
                table: "FormstackConfigs",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_FormstackConfigs_Teams_TeamId",
                table: "FormstackConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
