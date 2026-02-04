using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class addSurveySubmissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_WorkspaceUsers_TenantUserId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_WorkspaceUsers_TenantUserId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_WorkspaceUsers_TenantUserId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_TenantUserId",
                table: "NotificationSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_TenantUserId",
                table: "WorkScheduleUsers");

            migrationBuilder.DropIndex(
                name: "IX_ConversationNotes_TenantUserId",
                table: "ConversationNotes");

            migrationBuilder.DropIndex(
                name: "IX_ContactNotes_TenantUserId",
                table: "ContactNotes");

            migrationBuilder.DropColumn(
                name: "TenantUserId",
                table: "ConversationNotes");

            migrationBuilder.DropColumn(
                name: "TenantUserId",
                table: "ContactNotes");

            migrationBuilder.RenameColumn(
                name: "TenantUserId",
                table: "WorkScheduleUsers",
                newName: "WorkspaceUserId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkScheduleUsers_TenantUserId",
                table: "WorkScheduleUsers",
                newName: "IX_WorkScheduleUsers_WorkspaceUserId");

            migrationBuilder.RenameColumn(
                name: "TenantUserId",
                table: "NotificationSettings",
                newName: "WorkspaceUserId");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationSettings_TenantUserId",
                table: "NotificationSettings",
                newName: "IX_NotificationSettings_WorkspaceUserId");

            migrationBuilder.RenameColumn(
                name: "TenantUserId",
                table: "ConversationViews",
                newName: "WorkspaceUserId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationViews_TenantUserId",
                table: "ConversationViews",
                newName: "IX_ConversationViews_WorkspaceUserId");

            migrationBuilder.AddColumn<int>(
                name: "WorkspaceUserId",
                table: "ConversationNotes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkspaceUserId",
                table: "ContactNotes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SurveySubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactId = table.Column<long>(type: "bigint", nullable: true),
                    ConversationId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveySubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveySubmissions_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurveySubmissions_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurveyAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurveySubmissionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurveyAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurveyAnswers_SurveySubmissions_SurveySubmissionId",
                        column: x => x.SurveySubmissionId,
                        principalTable: "SurveySubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationNotes_WorkspaceUserId",
                table: "ConversationNotes",
                column: "WorkspaceUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactNotes_WorkspaceUserId",
                table: "ContactNotes",
                column: "WorkspaceUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveyAnswers_SurveySubmissionId",
                table: "SurveyAnswers",
                column: "SurveySubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveySubmissions_ContactId",
                table: "SurveySubmissions",
                column: "ContactId");

            migrationBuilder.CreateIndex(
                name: "IX_SurveySubmissions_ConversationId",
                table: "SurveySubmissions",
                column: "ConversationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactNotes_WorkspaceUsers_WorkspaceUserId",
                table: "ContactNotes",
                column: "WorkspaceUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationNotes_WorkspaceUsers_WorkspaceUserId",
                table: "ConversationNotes",
                column: "WorkspaceUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationViews_WorkspaceUsers_WorkspaceUserId",
                table: "ConversationViews",
                column: "WorkspaceUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_WorkspaceUserId",
                table: "NotificationSettings",
                column: "WorkspaceUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_WorkspaceUserId",
                table: "WorkScheduleUsers",
                column: "WorkspaceUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactNotes_WorkspaceUsers_WorkspaceUserId",
                table: "ContactNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_WorkspaceUsers_WorkspaceUserId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_WorkspaceUsers_WorkspaceUserId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_WorkspaceUserId",
                table: "NotificationSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_WorkspaceUserId",
                table: "WorkScheduleUsers");

            migrationBuilder.DropTable(
                name: "SurveyAnswers");

            migrationBuilder.DropTable(
                name: "SurveySubmissions");

            migrationBuilder.DropIndex(
                name: "IX_ConversationNotes_WorkspaceUserId",
                table: "ConversationNotes");

            migrationBuilder.DropIndex(
                name: "IX_ContactNotes_WorkspaceUserId",
                table: "ContactNotes");

            migrationBuilder.DropColumn(
                name: "WorkspaceUserId",
                table: "ConversationNotes");

            migrationBuilder.DropColumn(
                name: "WorkspaceUserId",
                table: "ContactNotes");

            migrationBuilder.RenameColumn(
                name: "WorkspaceUserId",
                table: "WorkScheduleUsers",
                newName: "TenantUserId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkScheduleUsers_WorkspaceUserId",
                table: "WorkScheduleUsers",
                newName: "IX_WorkScheduleUsers_TenantUserId");

            migrationBuilder.RenameColumn(
                name: "WorkspaceUserId",
                table: "NotificationSettings",
                newName: "TenantUserId");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationSettings_WorkspaceUserId",
                table: "NotificationSettings",
                newName: "IX_NotificationSettings_TenantUserId");

            migrationBuilder.RenameColumn(
                name: "WorkspaceUserId",
                table: "ConversationViews",
                newName: "TenantUserId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationViews_WorkspaceUserId",
                table: "ConversationViews",
                newName: "IX_ConversationViews_TenantUserId");

            migrationBuilder.AddColumn<int>(
                name: "TenantUserId",
                table: "ConversationNotes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantUserId",
                table: "ContactNotes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationNotes_TenantUserId",
                table: "ConversationNotes",
                column: "TenantUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactNotes_TenantUserId",
                table: "ContactNotes",
                column: "TenantUserId");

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
                name: "FK_ConversationViews_WorkspaceUsers_TenantUserId",
                table: "ConversationViews",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationSettings_WorkspaceUsers_TenantUserId",
                table: "NotificationSettings",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkScheduleUsers_WorkspaceUsers_TenantUserId",
                table: "WorkScheduleUsers",
                column: "TenantUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
