using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class ReplaceTenantIdWithSiteId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Groups_GroupId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Groups_GroupId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Groups_GroupId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Groups_GroupId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupUsers_Groups_GroupId",
                table: "GroupUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Tenants_TenantId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Tenants_TenantId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteConfigs_Tenants_TenantId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteMappings_Tenants_TenantId",
                table: "NetSuiteMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_SmsStopMessages_Tenants_TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Groups_GroupId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Groups_GroupId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_UploadedFiles_Tenants_TenantId",
                table: "UploadedFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_GroupId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_WhatsAppIntegrations_GroupId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_GroupId",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_TenantId_ScreenName",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwilioIntegrations_GroupId",
                table: "TwilioIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_SmsStopMessages_TenantId_PhoneNumber",
                table: "SmsStopMessages");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_GroupId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_TenantId_PageId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_GroupId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_CannedResponses_GroupId",
                table: "CannedResponses");

            migrationBuilder.DropIndex(
                name: "IX_AutoResponses_GroupId",
                table: "AutoResponses");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "WorkflowRules",
                newName: "SiteId");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "GroupUsers",
                newName: "TeamId");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "ConversationTags",
                newName: "SiteId");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "ContactTags",
                newName: "SiteId");

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "WorkSchedules",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "WorkSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "WhatsAppIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "UploadedFiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "UploadedFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "TwitterIntegrations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "TwitterIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "TwitterIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "SmsStopMessages",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "SmsStopMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "NetSuiteMappings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "NetSuiteMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "NetSuiteConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "NetSuiteConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessageTranslations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "MessageTranslations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Messages",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // migrationBuilder.AddColumn<bool>(
            //     name: "AutoRoute",
            //     table: "Groups",
            //     type: "bit",
            //     nullable: false,
            //     defaultValue: false);
            //
            // migrationBuilder.AddColumn<string>(
            //     name: "RoutingType",
            //     table: "Groups",
            //     type: "nvarchar(max)",
            //     nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VelaroGroupId",
                table: "Groups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "FacebookIntegrations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "FacebookIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "FacebookIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "Conversations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Contacts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "Contacts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "CannedResponses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "CannedResponses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "CannedResponses",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "BotProfiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "BotProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "AutoResponses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "AutoResponses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "AutoResponses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppIntegrations_TeamId",
                table: "WhatsAppIntegrations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_SiteId_ScreenName",
                table: "TwitterIntegrations",
                columns: new[] { "SiteId", "ScreenName" },
                unique: true,
                filter: "[ScreenName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_TeamId",
                table: "TwitterIntegrations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_TenantId",
                table: "TwitterIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TwilioIntegrations_TeamId",
                table: "TwilioIntegrations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsStopMessages_SiteId_PhoneNumber",
                table: "SmsStopMessages",
                columns: new[] { "SiteId", "PhoneNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SmsStopMessages_TenantId",
                table: "SmsStopMessages",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_SiteId_PageId",
                table: "FacebookIntegrations",
                columns: new[] { "SiteId", "PageId" },
                unique: true,
                filter: "[PageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_TeamId",
                table: "FacebookIntegrations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TeamId",
                table: "Conversations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponses_TeamId",
                table: "CannedResponses",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_AutoResponses_TeamId",
                table: "AutoResponses",
                column: "TeamId");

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
                name: "FK_GroupUsers_Groups_TeamId",
                table: "GroupUsers",
                column: "TeamId",
                principalTable: "Groups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Tenants_TenantId",
                table: "MessengerLanguageConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Tenants_TenantId",
                table: "MessengerStyleConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NetSuiteConfigs_Tenants_TenantId",
                table: "NetSuiteConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NetSuiteMappings_Tenants_TenantId",
                table: "NetSuiteMappings",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SmsStopMessages_Tenants_TenantId",
                table: "SmsStopMessages",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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
                name: "FK_UploadedFiles_Tenants_TenantId",
                table: "UploadedFiles",
                column: "TenantId",
                principalTable: "Tenants",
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

        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "FK_GroupUsers_Groups_TeamId",
                table: "GroupUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Tenants_TenantId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Tenants_TenantId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteConfigs_Tenants_TenantId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteMappings_Tenants_TenantId",
                table: "NetSuiteMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_SmsStopMessages_Tenants_TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Groups_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Groups_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_UploadedFiles_Tenants_TenantId",
                table: "UploadedFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_WhatsAppIntegrations_TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_SiteId_ScreenName",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwilioIntegrations_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_SmsStopMessages_SiteId_PhoneNumber",
                table: "SmsStopMessages");

            migrationBuilder.DropIndex(
                name: "IX_SmsStopMessages_TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_SiteId_PageId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_TeamId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_CannedResponses_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropIndex(
                name: "IX_AutoResponses_TeamId",
                table: "AutoResponses");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "WorkSchedules");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "UploadedFiles");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "TwitterIntegrations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "TwilioIntegrations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "SmsStopMessages");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "NetSuiteMappings");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "MessageTranslations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "Messages");

            // migrationBuilder.DropColumn(
            //     name: "AutoRoute",
            //     table: "Groups");
            //
            // migrationBuilder.DropColumn(
            //     name: "RoutingType",
            //     table: "Groups");

            migrationBuilder.DropColumn(
                name: "VelaroGroupId",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "FacebookIntegrations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "CannedResponses");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "CannedResponses");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "BotProfiles");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "AutoResponses");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "AutoResponses");

            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "WorkflowRules",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "GroupUsers",
                newName: "GroupId");

            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "ConversationTags",
                newName: "TenantId");

            migrationBuilder.RenameColumn(
                name: "SiteId",
                table: "ContactTags",
                newName: "TenantId");

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "WorkSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "UploadedFiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "TwitterIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "SmsStopMessages",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "NetSuiteMappings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "NetSuiteConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessengerStyleConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessengerLanguageConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "MessageTranslations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "FacebookIntegrations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Contacts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "CannedResponses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "BotProfiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "AutoResponses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppIntegrations_GroupId",
                table: "WhatsAppIntegrations",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_GroupId",
                table: "TwitterIntegrations",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_TenantId_ScreenName",
                table: "TwitterIntegrations",
                columns: new[] { "TenantId", "ScreenName" },
                unique: true,
                filter: "[ScreenName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TwilioIntegrations_GroupId",
                table: "TwilioIntegrations",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsStopMessages_TenantId_PhoneNumber",
                table: "SmsStopMessages",
                columns: new[] { "TenantId", "PhoneNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_GroupId",
                table: "FacebookIntegrations",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_TenantId_PageId",
                table: "FacebookIntegrations",
                columns: new[] { "TenantId", "PageId" },
                unique: true,
                filter: "[PageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_GroupId",
                table: "Conversations",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponses_GroupId",
                table: "CannedResponses",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_AutoResponses_GroupId",
                table: "AutoResponses",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Groups_GroupId",
                table: "AutoResponses",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Groups_GroupId",
                table: "CannedResponses",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Groups_GroupId",
                table: "Conversations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Groups_GroupId",
                table: "FacebookIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupUsers_Groups_GroupId",
                table: "GroupUsers",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Tenants_TenantId",
                table: "MessengerLanguageConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Tenants_TenantId",
                table: "MessengerStyleConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NetSuiteConfigs_Tenants_TenantId",
                table: "NetSuiteConfigs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NetSuiteMappings_Tenants_TenantId",
                table: "NetSuiteMappings",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SmsStopMessages_Tenants_TenantId",
                table: "SmsStopMessages",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Groups_GroupId",
                table: "TwilioIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Groups_GroupId",
                table: "TwitterIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UploadedFiles_Tenants_TenantId",
                table: "UploadedFiles",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Groups_GroupId",
                table: "WhatsAppIntegrations",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
