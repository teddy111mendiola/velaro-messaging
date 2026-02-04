using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class NetSuiteConfigs : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Expiration",
                table: "NetSuiteConfigs");

            migrationBuilder.RenameColumn(
                name: "RefreshToken",
                table: "NetSuiteConfigs",
                newName: "TokenSecret");

            migrationBuilder.RenameColumn(
                name: "AccessToken",
                table: "NetSuiteConfigs",
                newName: "Token");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TokenSecret",
                table: "NetSuiteConfigs",
                newName: "RefreshToken");

            migrationBuilder.RenameColumn(
                name: "Token",
                table: "NetSuiteConfigs",
                newName: "AccessToken");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "Expiration",
                table: "NetSuiteConfigs",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));
        }
    }
}
