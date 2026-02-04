using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class ConversationUnassignWarning : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UnassignWarningTimestamp",
                table: "Conversations",
                type: "datetimeoffset",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnassignWarningTimestamp",
                table: "Conversations");
        }
    }
}
