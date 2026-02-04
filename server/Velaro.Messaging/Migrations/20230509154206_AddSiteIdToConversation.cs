using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class AddSiteIdToConversation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_TenantId_GroupId_AssignedUserId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_TenantId_GroupId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_TenantId_Status",
                table: "Conversations");

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Conversations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SiteId",
                table: "Conversations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_GroupId_AssignedUserId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "GroupId", "AssignedUserId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "LastMessageTimestamp", "LastMessageText", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_GroupId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "GroupId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "GroupId", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TenantId",
                table: "Conversations",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_GroupId_AssignedUserId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_GroupId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_TenantId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "SiteId",
                table: "Conversations");

            migrationBuilder.AlterColumn<int>(
                name: "TenantId",
                table: "Conversations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TenantId_GroupId_AssignedUserId_Status",
                table: "Conversations",
                columns: new[] { "TenantId", "GroupId", "AssignedUserId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "LastMessageTimestamp", "LastMessageText", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TenantId_GroupId_Status",
                table: "Conversations",
                columns: new[] { "TenantId", "GroupId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TenantId_Status",
                table: "Conversations",
                columns: new[] { "TenantId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "GroupId", "Source" });
        }
    }
}
