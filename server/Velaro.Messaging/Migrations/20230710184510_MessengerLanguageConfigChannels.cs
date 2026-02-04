using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class MessengerLanguageConfigChannels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FacebookButton",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookFormFooter",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookFormHeader",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookResponseTime",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookSubTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsButton",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsFormFooter",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsFormHeader",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsResponseTime",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsSubTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SmsTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppButton",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppFormFooter",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppFormHeader",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppResponseTime",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppSubTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppTitle",
                table: "MessengerLanguageConfigs",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FacebookButton",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookFormFooter",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookFormHeader",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookResponseTime",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookSubTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsButton",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsFormFooter",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsFormHeader",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsResponseTime",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsSubTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "SmsTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppButton",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppFormFooter",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppFormHeader",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppResponseTime",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppSubTitle",
                table: "MessengerLanguageConfigs");

            migrationBuilder.DropColumn(
                name: "WhatsAppTitle",
                table: "MessengerLanguageConfigs");
        }
    }
}
