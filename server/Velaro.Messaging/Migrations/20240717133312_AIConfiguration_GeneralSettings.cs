using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AIConfiguration_GeneralSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AIModel",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ActivityCheck",
                table: "AIConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FollwUp",
                table: "AIConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KnowledgeRestriction",
                table: "AIConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RateResponse",
                table: "AIConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReplyLength",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tone",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsageLimit",
                table: "AIConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "UsageLimitWarning",
                table: "AIConfigurations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AIModel",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "ActivityCheck",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "FollwUp",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "KnowledgeRestriction",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "RateResponse",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "ReplyLength",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "Tone",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "UsageLimit",
                table: "AIConfigurations");

            migrationBuilder.DropColumn(
                name: "UsageLimitWarning",
                table: "AIConfigurations");
        }
    }
}
