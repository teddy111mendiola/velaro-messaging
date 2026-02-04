using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToCannedMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "CannedResponses",
                newName: "UserId");

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "CannedResponses",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MessageText",
                table: "CannedResponses",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponses_UserId",
                table: "CannedResponses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_WorkspaceUsers_UserId",
                table: "CannedResponses",
                column: "UserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_WorkspaceUsers_UserId",
                table: "CannedResponses");

            migrationBuilder.DropIndex(
                name: "IX_CannedResponses_UserId",
                table: "CannedResponses");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "CannedResponses",
                newName: "GroupId");

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "CannedResponses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MessageText",
                table: "CannedResponses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);
        }
    }
}
