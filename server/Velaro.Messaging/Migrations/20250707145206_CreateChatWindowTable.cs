using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class CreateChatWindowTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatWindows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    LanguageConfigId = table.Column<int>(type: "int", nullable: false),
                    StyleConfigId = table.Column<int>(type: "int", nullable: false),
                    UpdateTimestamp = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatWindows", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatWindows_MessengerLanguageConfigs_LanguageConfigId",
                        column: x => x.LanguageConfigId,
                        principalTable: "MessengerLanguageConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatWindows_MessengerStyleConfigs_StyleConfigId",
                        column: x => x.StyleConfigId,
                        principalTable: "MessengerStyleConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChatWindows_WorkspaceUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "WorkspaceUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChatWindows_CreatedByUserId",
                table: "ChatWindows",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatWindows_LanguageConfigId",
                table: "ChatWindows",
                column: "LanguageConfigId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatWindows_StyleConfigId",
                table: "ChatWindows",
                column: "StyleConfigId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatWindows");
        }
    }
}
