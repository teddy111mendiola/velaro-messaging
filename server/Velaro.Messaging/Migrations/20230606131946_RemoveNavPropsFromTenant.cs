using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class RemoveNavPropsFromTenant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses");

            migrationBuilder.DropForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles");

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
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations");

            migrationBuilder.DropForeignKey(
                name: "FK_NetSuiteConfigs_Tenants_TenantId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropForeignKey(
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropForeignKey(
                name: "FK_UploadedFiles_Tenants_TenantId",
                table: "UploadedFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules");

            migrationBuilder.DropIndex(
                name: "IX_WorkSchedules_TenantId",
                table: "WorkSchedules");

            migrationBuilder.DropIndex(
                name: "IX_UploadedFiles_TenantId",
                table: "UploadedFiles");

            migrationBuilder.DropIndex(
                name: "IX_TwitterIntegrations_TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_TwilioIntegrations_TenantId",
                table: "TwilioIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_NetSuiteConfigs_TenantId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropIndex(
                name: "IX_MessageTranslations_TenantId",
                table: "MessageTranslations");

            migrationBuilder.DropIndex(
                name: "IX_Messages_TenantId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_FacebookIntegrations_TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_TenantId",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_TenantId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_CannedResponses_TenantId",
                table: "CannedResponses");

            migrationBuilder.DropIndex(
                name: "IX_BotProfiles_TenantId",
                table: "BotProfiles");

            migrationBuilder.DropIndex(
                name: "IX_AutoResponses_TenantId",
                table: "AutoResponses");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "WorkSchedules");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "UploadedFiles");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "TwitterIntegrations");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "TwilioIntegrations");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "NetSuiteConfigs");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "MessageTranslations");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "FacebookIntegrations");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "CannedResponses");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "BotProfiles");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "AutoResponses");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "WorkSchedules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "UploadedFiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "TwitterIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "TwilioIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "NetSuiteConfigs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "MessageTranslations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "FacebookIntegrations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Conversations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Contacts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "CannedResponses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "BotProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "AutoResponses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkSchedules_TenantId",
                table: "WorkSchedules",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_UploadedFiles_TenantId",
                table: "UploadedFiles",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TwitterIntegrations_TenantId",
                table: "TwitterIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_TwilioIntegrations_TenantId",
                table: "TwilioIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NetSuiteConfigs_TenantId",
                table: "NetSuiteConfigs",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTranslations_TenantId",
                table: "MessageTranslations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_TenantId",
                table: "Messages",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_FacebookIntegrations_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TenantId",
                table: "Conversations",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_TenantId",
                table: "Contacts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_CannedResponses_TenantId",
                table: "CannedResponses",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BotProfiles_TenantId",
                table: "BotProfiles",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AutoResponses_TenantId",
                table: "AutoResponses",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoResponses_Tenants_TenantId",
                table: "AutoResponses",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BotProfiles_Tenants_TenantId",
                table: "BotProfiles",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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
                name: "FK_FacebookIntegrations_Tenants_TenantId",
                table: "FacebookIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Tenants_TenantId",
                table: "Messages",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTranslations_Tenants_TenantId",
                table: "MessageTranslations",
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
                name: "FK_TwilioIntegrations_Tenants_TenantId",
                table: "TwilioIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TwitterIntegrations_Tenants_TenantId",
                table: "TwitterIntegrations",
                column: "TenantId",
                principalTable: "Tenants",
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
                name: "FK_WorkSchedules_Tenants_TenantId",
                table: "WorkSchedules",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
