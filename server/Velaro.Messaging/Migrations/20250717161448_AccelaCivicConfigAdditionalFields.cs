using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AccelaCivicConfigAdditionalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                table: "AccelaCivicConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "RefreshTokenExpireAt",
                table: "AccelaCivicConfigs",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TokenExpireAt",
                table: "AccelaCivicConfigs",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailAddress",
                table: "AccelaCivicConfigs");

            migrationBuilder.DropColumn(
                name: "RefreshTokenExpireAt",
                table: "AccelaCivicConfigs");

            migrationBuilder.DropColumn(
                name: "TokenExpireAt",
                table: "AccelaCivicConfigs");
        }
    }
}
