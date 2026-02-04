using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddUpdatedAtColumnAndTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "AccelaCivicConfigs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "AccelaCivicConfigs",
                type: "datetimeoffset",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "AccelaCivicConfigs",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccelaCivicConfigs_TeamId",
                table: "AccelaCivicConfigs",
                column: "TeamId");

            migrationBuilder.AddForeignKey(
                name: "FK_AccelaCivicConfigs_Teams_TeamId",
                table: "AccelaCivicConfigs",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccelaCivicConfigs_Teams_TeamId",
                table: "AccelaCivicConfigs");

            migrationBuilder.DropIndex(
                name: "IX_AccelaCivicConfigs_TeamId",
                table: "AccelaCivicConfigs");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "AccelaCivicConfigs");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "AccelaCivicConfigs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "AccelaCivicConfigs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");
        }
    }
}
