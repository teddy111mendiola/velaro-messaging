using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class ChangeConversationToConversationBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_Conversations_ConversationId",
                table: "WorkflowJobs");
            
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationAttributes_Conversations_ConversationId",
                table: "ConversationAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_Conversations_ConversationId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_Conversations_ConversationId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_AutomationJobs_AutomationJobId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Contacts_ContactId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Teams_TeamId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_WorkflowJobs_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_WorkspaceUsers_AssignedUserId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationTagAssociations_Conversations_ConversationId",
                table: "ConversationTagAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationTwitterIntegrations_Conversations_ConversationId",
                table: "ConversationTwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_Conversations_ConversationId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Conversations_ConversationId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_Conversations_ConversationId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Conversations",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "WorkflowJobId",
                table: "Conversations");

            migrationBuilder.RenameTable(
                name: "Conversations",
                newName: "ConversationBases");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "WorkflowJobs",
                newName: "ConversationBaseId1");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "SurveySubmissions",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_SurveySubmissions_ConversationId",
                table: "SurveySubmissions",
                newName: "IX_SurveySubmissions_ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "MessageTranslations",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_MessageTranslations_ConversationId",
                table: "MessageTranslations",
                newName: "IX_MessageTranslations_ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "Messages",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages",
                newName: "IX_Messages_ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationWhatsAppIntegrations",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegrations_ConversationId_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations",
                newName: "IX_ConversationWhatsAppIntegrations_ConversationBaseId_WhatsAppIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationViews",
                newName: "ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationTwitterIntegrations",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationTwitterIntegrations_ConversationId_TwitterIntegrationId",
                table: "ConversationTwitterIntegrations",
                newName: "IX_ConversationTwitterIntegrations_ConversationBaseId_TwitterIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationTagAssociations",
                newName: "ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationNotes",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationNotes_ConversationId",
                table: "ConversationNotes",
                newName: "IX_ConversationNotes_ConversationBaseId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationFacebookIntegrations",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationFacebookIntegrations_ConversationId_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                newName: "IX_ConversationFacebookIntegrations_ConversationBaseId_FacebookIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationId",
                table: "ConversationAttributes",
                newName: "ConversationBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_TeamId",
                table: "ConversationBases",
                newName: "IX_ConversationBases_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_SiteId_TeamId_Status",
                table: "ConversationBases",
                newName: "IX_ConversationBases_SiteId_TeamId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_SiteId_TeamId_AssignedUserId_Status",
                table: "ConversationBases",
                newName: "IX_ConversationBases_SiteId_TeamId_AssignedUserId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_SiteId_Status",
                table: "ConversationBases",
                newName: "IX_ConversationBases_SiteId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_ContactId",
                table: "ConversationBases",
                newName: "IX_ConversationBases_ContactId");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_AutomationJobId",
                table: "ConversationBases",
                newName: "IX_ConversationBases_AutomationJobId");

            migrationBuilder.RenameIndex(
                name: "IX_Conversations_AssignedUserId",
                table: "ConversationBases",
                newName: "IX_ConversationBases_AssignedUserId");

            migrationBuilder.AddColumn<long>(
                name: "ConversationBaseId",
                table: "WorkflowJobs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConversationBases",
                table: "ConversationBases",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowJobs_ConversationBaseId",
                table: "WorkflowJobs",
                column: "ConversationBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowJobs_ConversationBaseId1",
                table: "WorkflowJobs",
                column: "ConversationBaseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationAttributes_ConversationBases_ConversationBaseId",
                table: "ConversationAttributes",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationBases_AutomationJobs_AutomationJobId",
                table: "ConversationBases",
                column: "AutomationJobId",
                principalTable: "AutomationJobs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationBases_Contacts_ContactId",
                table: "ConversationBases",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationBases_Teams_TeamId",
                table: "ConversationBases",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationBases_WorkspaceUsers_AssignedUserId",
                table: "ConversationBases",
                column: "AssignedUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationFacebookIntegrations",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationNotes_ConversationBases_ConversationBaseId",
                table: "ConversationNotes",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationTagAssociations_ConversationBases_ConversationBaseId",
                table: "ConversationTagAssociations",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationTwitterIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationTwitterIntegrations",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationViews_ConversationBases_ConversationBaseId",
                table: "ConversationViews",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationWhatsAppIntegrations",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_ConversationBases_ConversationBaseId",
                table: "Messages",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_ConversationBases_ConversationBaseId",
                table: "MessageTranslations",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SurveySubmissions_ConversationBases_ConversationBaseId",
                table: "SurveySubmissions",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId",
                table: "WorkflowJobs",
                column: "ConversationBaseId",
                principalTable: "ConversationBases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId1",
                table: "WorkflowJobs",
                column: "ConversationBaseId1",
                principalTable: "ConversationBases",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropForeignKey(
                name: "FK_ConversationAttributes_ConversationBases_ConversationBaseId",
                table: "ConversationAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationBases_AutomationJobs_AutomationJobId",
                table: "ConversationBases");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationBases_Contacts_ContactId",
                table: "ConversationBases");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationBases_Teams_TeamId",
                table: "ConversationBases");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationBases_WorkspaceUsers_AssignedUserId",
                table: "ConversationBases");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationFacebookIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationFacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationNotes_ConversationBases_ConversationBaseId",
                table: "ConversationNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationTagAssociations_ConversationBases_ConversationBaseId",
                table: "ConversationTagAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationTwitterIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationTwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationViews_ConversationBases_ConversationBaseId",
                table: "ConversationViews");

            migrationBuilder.DropForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_ConversationBases_ConversationBaseId",
                table: "ConversationWhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_ConversationBases_ConversationBaseId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_ConversationBases_ConversationBaseId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_SurveySubmissions_ConversationBases_ConversationBaseId",
                table: "SurveySubmissions");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId",
                table: "WorkflowJobs");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowJobs_ConversationBases_ConversationBaseId1",
                table: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowJobs_ConversationBaseId",
                table: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowJobs_ConversationBaseId1",
                table: "WorkflowJobs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConversationBases",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "ConversationBaseId",
                table: "WorkflowJobs");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "ConversationBases");

            migrationBuilder.RenameTable(
                name: "ConversationBases",
                newName: "Conversations");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId1",
                table: "WorkflowJobs",
                newName: "ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "SurveySubmissions",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_SurveySubmissions_ConversationBaseId",
                table: "SurveySubmissions",
                newName: "IX_SurveySubmissions_ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "MessageTranslations",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_MessageTranslations_ConversationBaseId",
                table: "MessageTranslations",
                newName: "IX_MessageTranslations_ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "Messages",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_Messages_ConversationBaseId",
                table: "Messages",
                newName: "IX_Messages_ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationWhatsAppIntegrations",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationWhatsAppIntegrations_ConversationBaseId_WhatsAppIntegrationId",
                table: "ConversationWhatsAppIntegrations",
                newName: "IX_ConversationWhatsAppIntegrations_ConversationId_WhatsAppIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationViews",
                newName: "ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationTwitterIntegrations",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationTwitterIntegrations_ConversationBaseId_TwitterIntegrationId",
                table: "ConversationTwitterIntegrations",
                newName: "IX_ConversationTwitterIntegrations_ConversationId_TwitterIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationTagAssociations",
                newName: "ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationNotes",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationNotes_ConversationBaseId",
                table: "ConversationNotes",
                newName: "IX_ConversationNotes_ConversationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationFacebookIntegrations",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationFacebookIntegrations_ConversationBaseId_FacebookIntegrationId",
                table: "ConversationFacebookIntegrations",
                newName: "IX_ConversationFacebookIntegrations_ConversationId_FacebookIntegrationId");

            migrationBuilder.RenameColumn(
                name: "ConversationBaseId",
                table: "ConversationAttributes",
                newName: "ConversationId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_TeamId",
                table: "Conversations",
                newName: "IX_Conversations_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_SiteId_TeamId_Status",
                table: "Conversations",
                newName: "IX_Conversations_SiteId_TeamId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_SiteId_TeamId_AssignedUserId_Status",
                table: "Conversations",
                newName: "IX_Conversations_SiteId_TeamId_AssignedUserId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_SiteId_Status",
                table: "Conversations",
                newName: "IX_Conversations_SiteId_Status");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_ContactId",
                table: "Conversations",
                newName: "IX_Conversations_ContactId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_AutomationJobId",
                table: "Conversations",
                newName: "IX_Conversations_AutomationJobId");

            migrationBuilder.RenameIndex(
                name: "IX_ConversationBases_AssignedUserId",
                table: "Conversations",
                newName: "IX_Conversations_AssignedUserId");

            migrationBuilder.AddColumn<string>(
                name: "WorkflowJobId",
                table: "Conversations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Conversations",
                table: "Conversations",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId",
                unique: true,
                filter: "[WorkflowJobId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationAttributes_Conversations_ConversationId",
                table: "ConversationAttributes",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationFacebookIntegrations_Conversations_ConversationId",
                table: "ConversationFacebookIntegrations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationNotes_Conversations_ConversationId",
                table: "ConversationNotes",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_AutomationJobs_AutomationJobId",
                table: "Conversations",
                column: "AutomationJobId",
                principalTable: "AutomationJobs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Contacts_ContactId",
                table: "Conversations",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Teams_TeamId",
                table: "Conversations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_WorkflowJobs_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId",
                principalTable: "WorkflowJobs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_WorkspaceUsers_AssignedUserId",
                table: "Conversations",
                column: "AssignedUserId",
                principalTable: "WorkspaceUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationTagAssociations_Conversations_ConversationId",
                table: "ConversationTagAssociations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationTwitterIntegrations_Conversations_ConversationId",
                table: "ConversationTwitterIntegrations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationViews_Conversations_ConversationId",
                table: "ConversationViews",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConversationWhatsAppIntegrations_Conversations_ConversationId",
                table: "ConversationWhatsAppIntegrations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Conversations_ConversationId",
                table: "Messages",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_Conversations_ConversationId",
                table: "MessageTranslations",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SurveySubmissions_Conversations_ConversationId",
                table: "SurveySubmissions",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
            
            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowJobs_Conversations_ConversationId",
                table: "WorkflowJobs",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
