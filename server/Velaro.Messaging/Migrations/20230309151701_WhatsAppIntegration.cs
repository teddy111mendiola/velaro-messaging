using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class WhatsAppIntegration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegrations_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Groups_GroupId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FacebookIntegrations",
                table: "FacebookIntegrations");

            migrationBuilder.RenameTable(
                name: "FacebookIntegrations",
                newName: "FacebookIntegration");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegrations_TenantId_PageId",
                table: "FacebookIntegration",
                newName: "IX_FacebookIntegration_TenantId_PageId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegrations_GroupId",
                table: "FacebookIntegration",
                newName: "IX_FacebookIntegration_GroupId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FacebookIntegration",
                table: "FacebookIntegration",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "WhatsAppIntegration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenantId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    PageId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccessToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppIntegration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WhatsAppIntegration_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WhatsAppIntegration_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConversationWhatsAppIntegration",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<long>(type: "bigint", nullable: false),
                    WhatsAppIntegrationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationWhatsAppIntegration", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationWhatsAppIntegration_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConversationWhatsAppIntegration_WhatsAppIntegration_WhatsAppIntegrationId",
                        column: x => x.WhatsAppIntegrationId,
                        principalTable: "WhatsAppIntegration",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationWhatsAppIntegration_ConversationId_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration",
                columns: new[] { "ConversationId", "WhatsAppIntegrationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationWhatsAppIntegration_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration",
                column: "WhatsAppIntegrationId");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppIntegration_GroupId",
                table: "WhatsAppIntegration",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppIntegration_TenantId",
                table: "WhatsAppIntegration",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegration_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                column: "FacebookIntegrationId",
                principalTable: "FacebookIntegration",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegration_Groups_GroupId",
                table: "FacebookIntegration",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegration_Tenants_TenantId",
                table: "FacebookIntegration",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegration_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegration_Groups_GroupId",
                table: "FacebookIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegration_Tenants_TenantId",
                table: "FacebookIntegration");

            migrationBuilder.DropTable(
                name: "ConversationWhatsAppIntegration");

            migrationBuilder.DropTable(
                name: "WhatsAppIntegration");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FacebookIntegration",
                table: "FacebookIntegration");

            migrationBuilder.RenameTable(
                name: "FacebookIntegration",
                newName: "FacebookIntegrations");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegration_TenantId_PageId",
                table: "FacebookIntegrations",
                newName: "IX_FacebookIntegrations_TenantId_PageId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegration_GroupId",
                table: "FacebookIntegrations",
                newName: "IX_FacebookIntegrations_GroupId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FacebookIntegrations",
                table: "FacebookIntegrations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegrations_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                column: "FacebookIntegrationId",
                principalTable: "FacebookIntegrations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Groups_GroupId",
                table: "FacebookIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");
        }
    }
}
