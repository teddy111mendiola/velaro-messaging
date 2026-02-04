using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddAutomationJobs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AutomationJobId",
                table: "Conversations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AutomationJobs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AutomationStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuickRepliesBlob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedDataBlob = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutomationJobs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_AutomationJobId",
                table: "Conversations",
                column: "AutomationJobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_AutomationJobs_AutomationJobId",
                table: "Conversations",
                column: "AutomationJobId",
                principalTable: "AutomationJobs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_AutomationJobs_AutomationJobId",
                table: "Conversations");

            migrationBuilder.DropTable(
                name: "AutomationJobs");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_AutomationJobId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "AutomationJobId",
                table: "Conversations");
        }
    }
}
