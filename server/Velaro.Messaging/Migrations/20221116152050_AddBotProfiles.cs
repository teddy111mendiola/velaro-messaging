using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddBotProfiles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BotId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BotId",
                table: "AutomationJobs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BotProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Picture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BotProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BotProfiles_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_BotId",
                table: "Messages",
                column: "BotId");

            migrationBuilder.CreateIndex(
                name: "IX_AutomationJobs_BotId",
                table: "AutomationJobs",
                column: "BotId");

            migrationBuilder.CreateIndex(
                name: "IX_BotProfiles_TenantId",
                table: "BotProfiles",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutomationJobs_BotProfiles_BotId",
                table: "AutomationJobs",
                column: "BotId",
                principalTable: "BotProfiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_BotProfiles_BotId",
                table: "Messages",
                column: "BotId",
                principalTable: "BotProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutomationJobs_BotProfiles_BotId",
                table: "AutomationJobs");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_BotProfiles_BotId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "BotProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Messages_BotId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_AutomationJobs_BotId",
                table: "AutomationJobs");

            migrationBuilder.DropColumn(
                name: "BotId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "BotId",
                table: "AutomationJobs");
        }
    }
}
