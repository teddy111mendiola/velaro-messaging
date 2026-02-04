using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class CannedResponsesUpdates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropIndex(
                name: "IX_CannedResponses_TeamId",
                table: "CannedResponses");

            migrationBuilder.RenameColumn(
                name: "ShortCode",
                table: "CannedResponses",
                newName: "Shortcut");

            migrationBuilder.AddColumn<bool>(
                name: "IsGlobal",
                table: "CannedResponses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MessagesBlob",
                table: "CannedResponses",
                type: "nvarchar(max)",
                maxLength: 65535,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CannedResponseTeam",
                columns: table => new
                {
                    CannedResponsesId = table.Column<int>(type: "int", nullable: false),
                    TeamsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CannedResponseTeam", x => new { x.CannedResponsesId, x.TeamsId });
                    table.ForeignKey(
                        name: "FK_CannedResponseTeam_CannedResponses_CannedResponsesId",
                        column: x => x.CannedResponsesId,
                        principalTable: "CannedResponses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CannedResponseTeam_Teams_TeamsId",
                        column: x => x.TeamsId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponseTeam_TeamsId",
                table: "CannedResponseTeam",
                column: "TeamsId");
            
            migrationBuilder.Sql(@"
                INSERT INTO CannedResponseTeam (CannedResponsesId, TeamsId)
                SELECT Id, TeamId FROM CannedResponses WHERE TeamId IS NOT NULL
            ");

            var messageSql = "UPDATE CannedResponses SET MessagesBlob = CASE WHEN MessageText IS NOT NULL AND LTRIM(RTRIM(MessageText)) <> '' THEN '[' + '\"' + REPLACE( REPLACE( REPLACE(MessageText, '\"', '\"\"'), CHAR(13), '\\r'), CHAR(10), '\\n') + '\"' + ']' ELSE NULL END"; 
            migrationBuilder.Sql(messageSql);
            
            migrationBuilder.DropColumn(
                name: "MessageText",
                table: "CannedResponses");
            
            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "CannedResponses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CannedResponseTeam");

            migrationBuilder.DropColumn(
                name: "IsGlobal",
                table: "CannedResponses");

            migrationBuilder.DropColumn(
                name: "MessagesBlob",
                table: "CannedResponses");

            migrationBuilder.RenameColumn(
                name: "Shortcut",
                table: "CannedResponses",
                newName: "ShortCode");

            migrationBuilder.AddColumn<string>(
                name: "MessageText",
                table: "CannedResponses",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "CannedResponses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponses_TeamId",
                table: "CannedResponses",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }
    }
}
