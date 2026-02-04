using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class ChangeGroupToTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Groups_TeamId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Groups_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Groups_TeamId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Groups_TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Groups_Tenants_TenantId",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupUsers_Groups_TeamId",
                table: "GroupUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupUsers_TenantUsers_UserId",
                table: "GroupUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Groups_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Groups_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupUsers",
                table: "GroupUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Groups",
                table: "Groups");

            migrationBuilder.RenameTable(
                name: "GroupUsers",
                newName: "TeamUsers");

            migrationBuilder.RenameTable(
                name: "Groups",
                newName: "Teams");

            migrationBuilder.RenameIndex(
                name: "IX_GroupUsers_UserId",
                table: "TeamUsers",
                newName: "IX_TeamUsers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Groups_TenantId",
                table: "Teams",
                newName: "IX_Teams_TenantId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeamUsers",
                table: "TeamUsers",
                columns: new[] { "TeamId", "UserId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Teams_TeamId",
                table: "Conversations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Tenants_TenantId",
                table: "Teams",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUsers_Teams_TeamId",
                table: "TeamUsers",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUsers_TenantUsers_UserId",
                table: "TeamUsers",
                column: "UserId",
                principalTable: "TenantUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Teams_TeamId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Tenants_TenantId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUsers_Teams_TeamId",
                table: "TeamUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUsers_TenantUsers_UserId",
                table: "TeamUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Teams_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeamUsers",
                table: "TeamUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.RenameTable(
                name: "TeamUsers",
                newName: "GroupUsers");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "Groups");

            migrationBuilder.RenameIndex(
                name: "IX_TeamUsers_UserId",
                table: "GroupUsers",
                newName: "IX_GroupUsers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_TenantId",
                table: "Groups",
                newName: "IX_Groups_TenantId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupUsers",
                table: "GroupUsers",
                columns: new[] { "TeamId", "UserId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Groups",
                table: "Groups",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Groups_TeamId",
                table: "AutoResponses",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Groups_TeamId",
                table: "CannedResponses",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Groups_TeamId",
                table: "Conversations",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Groups_TeamId",
                table: "FacebookIntegrations",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_Tenants_TenantId",
                table: "Groups",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupUsers_Groups_TeamId",
                table: "GroupUsers",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupUsers_TenantUsers_UserId",
                table: "GroupUsers",
                column: "UserId",
                principalTable: "TenantUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Groups_TeamId",
                table: "TwilioIntegrations",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Groups_TeamId",
                table: "TwitterIntegrations",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
