using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class WhatsAppDBSet : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegration_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegration_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegration_WhatsAppIntegration_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegration_Groups_GroupId",
                table: "FacebookIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegration_Tenants_TenantId",
                table: "FacebookIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegration_Groups_GroupId",
                table: "WhatsAppIntegration");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegration_Tenants_TenantId",
                table: "WhatsAppIntegration");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WhatsAppIntegration",
                table: "WhatsAppIntegration");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FacebookIntegration",
                table: "FacebookIntegration");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConversationWhatsAppIntegration",
                table: "ConversationWhatsAppIntegration");

            migrationBuilder.RenameTable(
                name: "WhatsAppIntegration",
                newName: "WhatsAppIntegrations");

            migrationBuilder.RenameTable(
                name: "FacebookIntegration",
                newName: "FacebookIntegrations");

            migrationBuilder.RenameTable(
                name: "ConversationWhatsAppIntegration",
                newName: "ConversationWhatsAppIntegrations");

            migrationBuilder.RenameIndex(
                name: "IX_WhatsAppIntegration_TenantId",
                table: "WhatsAppIntegrations",
                newName: "IX_WhatsAppIntegrations_TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_WhatsAppIntegration_GroupId",
                table: "WhatsAppIntegrations",
                newName: "IX_WhatsAppIntegrations_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegration_TenantId_PageId",
                table: "FacebookIntegrations",
                newName: "IX_FacebookIntegrations_TenantId_PageId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegration_GroupId",
                table: "FacebookIntegrations",
                newName: "IX_FacebookIntegrations_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegration_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations",
                newName: "IX_ConversationWhatsAppIntegrations_WhatsAppIntegrationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegration_ConversationId_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations",
                newName: "IX_ConversationWhatsAppIntegrations_ConversationId_WhatsAppIntegrationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WhatsAppIntegrations",
                table: "WhatsAppIntegrations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FacebookIntegrations",
                table: "FacebookIntegrations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConversationWhatsAppIntegrations",
                table: "ConversationWhatsAppIntegrations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegrations_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                column: "FacebookIntegrationId",
                principalTable: "FacebookIntegrations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegrations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_WhatsAppIntegrations_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations",
                column: "WhatsAppIntegrationId",
                principalTable: "WhatsAppIntegrations",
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

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_GroupId",
                table: "WhatsAppIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Tenants_TenantId",
                table: "WhatsAppIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegrations_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_WhatsAppIntegrations_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Groups_GroupId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_GroupId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Tenants_TenantId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WhatsAppIntegrations",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FacebookIntegrations",
                table: "FacebookIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConversationWhatsAppIntegrations",
                table: "ConversationWhatsAppIntegrations");

            migrationBuilder.RenameTable(
                name: "WhatsAppIntegrations",
                newName: "WhatsAppIntegration");

            migrationBuilder.RenameTable(
                name: "FacebookIntegrations",
                newName: "FacebookIntegration");

            migrationBuilder.RenameTable(
                name: "ConversationWhatsAppIntegrations",
                newName: "ConversationWhatsAppIntegration");

            migrationBuilder.RenameIndex(
                name: "IX_WhatsAppIntegrations_TenantId",
                table: "WhatsAppIntegration",
                newName: "IX_WhatsAppIntegration_TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_WhatsAppIntegrations_GroupId",
                table: "WhatsAppIntegration",
                newName: "IX_WhatsAppIntegration_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegrations_TenantId_PageId",
                table: "FacebookIntegration",
                newName: "IX_FacebookIntegration_TenantId_PageId");

            migrationBuilder.RenameIndex(
                name: "IX_FacebookIntegrations_GroupId",
                table: "FacebookIntegration",
                newName: "IX_FacebookIntegration_GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegrations_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration",
                newName: "IX_ConversationWhatsAppIntegration_WhatsAppIntegrationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegrations_ConversationId_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration",
                newName: "IX_ConversationWhatsAppIntegration_ConversationId_WhatsAppIntegrationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WhatsAppIntegration",
                table: "WhatsAppIntegration",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FacebookIntegration",
                table: "FacebookIntegration",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConversationWhatsAppIntegration",
                table: "ConversationWhatsAppIntegration",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_FacebookIntegration_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                column: "FacebookIntegrationId",
                principalTable: "FacebookIntegration",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegration_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegration",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegration_WhatsAppIntegration_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegration",
                column: "WhatsAppIntegrationId",
                principalTable: "WhatsAppIntegration",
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

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegration_Groups_GroupId",
                table: "WhatsAppIntegration",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegration_Tenants_TenantId",
                table: "WhatsAppIntegration",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
