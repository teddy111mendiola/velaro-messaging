using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddLicenseStatusToWorkspaceUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_TenantUsers_TenantUserId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_TenantUsers_TenantUserId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_TenantUsers_AssignedUserId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_TenantUsers_TenantUserId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_TenantUsers_UserId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationSettings_TenantUsers_TenantUserId",
                table: "NotificationSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUsers_TenantUsers_UserId",
                table: "TeamUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkScheduleUsers_TenantUsers_TenantUserId",
                table: "WorkScheduleUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TenantUsers",
                table: "TenantUsers");

            migrationBuilder.RenameTable(
                name: "TenantUsers",
                newName: "WorkspaceUsers");

            migrationBuilder.RenameIndex(
                name: "IX_TenantUsers_SiteId_UserName",
                table: "WorkspaceUsers",
                newName: "IX_WorkspaceUsers_SiteId_UserName");

            migrationBuilder.AddColumn<string>(
                name: "LicenseStatus",
                table: "WorkspaceUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WorkspaceUsers",
                table: "WorkspaceUsers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactNotes_WorkspaceUsers_TenantUserId",
                table: "ContactNotes",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationNotes_WorkspaceUsers_TenantUserId",
                table: "ConversationNotes",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_WorkspaceUsers_AssignedUserId",
                table: "Conversations",
                column: "AssignedUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationViews_WorkspaceUsers_TenantUserId",
                table: "ConversationViews",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_WorkspaceUsers_UserId",
                table: "Messages",
                column: "UserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_TenantUserId",
                table: "NotificationSettings",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUsers_WorkspaceUsers_UserId",
                table: "TeamUsers",
                column: "UserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_TenantUserId",
                table: "WorkScheduleUsers",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_WorkspaceUsers_TenantUserId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_WorkspaceUsers_TenantUserId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_WorkspaceUsers_AssignedUserId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_WorkspaceUsers_TenantUserId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_WorkspaceUsers_UserId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_TenantUserId",
                table: "NotificationSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamUsers_WorkspaceUsers_UserId",
                table: "TeamUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_TenantUserId",
                table: "WorkScheduleUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WorkspaceUsers",
                table: "WorkspaceUsers");

            migrationBuilder.DropColumn(
                name: "LicenseStatus",
                table: "WorkspaceUsers");

            migrationBuilder.RenameTable(
                name: "WorkspaceUsers",
                newName: "TenantUsers");

            migrationBuilder.RenameIndex(
                name: "IX_WorkspaceUsers_SiteId_UserName",
                table: "TenantUsers",
                newName: "IX_TenantUsers_SiteId_UserName");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TenantUsers",
                table: "TenantUsers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactNotes_TenantUsers_TenantUserId",
                table: "ContactNotes",
                column: "TenantUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationNotes_TenantUsers_TenantUserId",
                table: "ConversationNotes",
                column: "TenantUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_TenantUsers_AssignedUserId",
                table: "Conversations",
                column: "AssignedUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationViews_TenantUsers_TenantUserId",
                table: "ConversationViews",
                column: "TenantUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_TenantUsers_UserId",
                table: "Messages",
                column: "UserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationSettings_TenantUsers_TenantUserId",
                table: "NotificationSettings",
                column: "TenantUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamUsers_TenantUsers_UserId",
                table: "TeamUsers",
                column: "UserId",
                principalTable: "TenantUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkScheduleUsers_TenantUsers_TenantUserId",
                table: "WorkScheduleUsers",
                column: "TenantUserId",
                principalTable: "TenantUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
