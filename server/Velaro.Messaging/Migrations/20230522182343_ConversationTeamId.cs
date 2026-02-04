using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Velaro.Messaging.Migrations
{
    public partial class ConversationTeamId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Conversations");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "TeamId", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_TeamId_AssignedUserId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "TeamId", "AssignedUserId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "LastMessageTimestamp", "LastMessageText", "Source" });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_SiteId_TeamId_Status",
                table: "Conversations",
                columns: new[] { "SiteId", "TeamId", "Status" })
                .Annotation("SqlServer:Include", new[] { "ContactId", "AssignedUserId", "LastMessageTimestamp", "LastMessageText", "Source" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_TeamId_AssignedUserId_Status",
                table: "Conversations");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_SiteId_TeamId_Status",
                table: "Conversations");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "Conversations",
                type: "int",
                nullable: true);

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
        }
    }
}
