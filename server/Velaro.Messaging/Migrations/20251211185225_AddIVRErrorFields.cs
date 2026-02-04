using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddIVRErrorFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IVRErrorCode",
                table: "ConversationBases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IVRErrorMessage",
                table: "ConversationBases",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "IVRErrorTimestamp",
                table: "ConversationBases",
                type: "datetimeoffset",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IVRErrorCode",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "IVRErrorMessage",
                table: "ConversationBases");

            migrationBuilder.DropColumn(
                name: "IVRErrorTimestamp",
                table: "ConversationBases");
        }
    }
}
