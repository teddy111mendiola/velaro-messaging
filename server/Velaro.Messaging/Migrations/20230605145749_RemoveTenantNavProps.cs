using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class RemoveTenantNavProps : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Tenants_TenantId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Tenants_TenantId",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Tenants_TenantId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Tenants_TenantId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Tenants_TenantId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteMappings_Tenants_TenantId",
                table: "NetSuiteMappings");

            migrationBuilder.DropForeignKey(
                name: "FK_SmsStopMessages_Tenants_TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WhatsAppIntegrations_Tenants_TenantId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules");

            migrationBuilder.DropIndex(
                name: "IX_WhatsAppIntegrations_TenantId",
                table: "WhatsAppIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_SmsStopMessages_TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropIndex(
                name: "IX_NetSuiteMappings_TenantId",
                table: "NetSuiteMappings");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "SmsStopMessages");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "NetSuiteMappings");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "MessengerStyleConfigs",
                newName: "TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_MessengerStyleConfigs_TenantId",
                table: "MessengerStyleConfigs",
                newName: "IX_MessengerStyleConfigs_TeamId");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "MessengerLanguageConfigs",
                newName: "TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_MessengerLanguageConfigs_TenantId",
                table: "MessengerLanguageConfigs",
                newName: "IX_MessengerLanguageConfigs_TeamId");

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "MessageTranslations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamId",
                table: "BotProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageTranslations_TeamId",
                table: "MessageTranslations",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_TeamId",
                table: "Messages",
                column: "TeamId");

            migrationBuilder.CreateIndex(
                name: "IX_BotProfiles_TeamId",
                table: "BotProfiles",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BotProfiles_Teams_TeamId",
                table: "BotProfiles",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Tenants_TenantId",
                table: "CannedResponses",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Tenants_TenantId",
                table: "Contacts",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Tenants_TenantId",
                table: "Conversations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Teams_TeamId",
                table: "Messages",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_Teams_TeamId",
                table: "MessageTranslations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_BotProfiles_Teams_TeamId",
                table: "BotProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_CannedResponses_Tenants_TenantId",
                table: "CannedResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Tenants_TenantId",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_Tenants_TenantId",
                table: "Conversations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Teams_TeamId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_Teams_TeamId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerLanguageConfigs_Teams_TeamId",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_MessengerStyleConfigs_Teams_TeamId",
                table: "MessengerStyleConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules");

            migrationBuilder.DropIndex(
                name: "IX_MessageTranslations_TeamId",
                table: "MessageTranslations");

            migrationBuilder.DropIndex(
                name: "IX_Messages_TeamId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_BotProfiles_TeamId",
                table: "BotProfiles");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "MessageTranslations");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "BotProfiles");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "MessengerStyleConfigs",
                newName: "TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_MessengerStyleConfigs_TeamId",
                table: "MessengerStyleConfigs",
                newName: "IX_MessengerStyleConfigs_TenantId");

            migrationBuilder.RenameColumn(
                name: "TeamId",
                table: "MessengerLanguageConfigs",
                newName: "TenantId");

            migrationBuilder.RenameIndex(
                name: "IX_MessengerLanguageConfigs_TeamId",
                table: "MessengerLanguageConfigs",
                newName: "IX_MessengerLanguageConfigs_TenantId");

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "SmsStopMessages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "NetSuiteMappings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WhatsAppIntegrations_TenantId",
                table: "WhatsAppIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_SmsStopMessages_TenantId",
                table: "SmsStopMessages",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NetSuiteMappings_TenantId",
                table: "NetSuiteMappings",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Teams_TeamId",
                table: "AutoResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Teams_TeamId",
                table: "CannedResponses",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CannedResponses_Tenants_TenantId",
                table: "CannedResponses",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Tenants_TenantId",
                table: "Contacts",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_Tenants_TenantId",
                table: "Conversations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Teams_TeamId",
                table: "FacebookIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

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
                name: "FK_TwilioIntegrations_Teams_TeamId",
                table: "TwilioIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Teams_TeamId",
                table: "TwitterIntegrations",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WhatsAppIntegrations_Tenants_TenantId",
                table: "WhatsAppIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id");
        }
    }
}
