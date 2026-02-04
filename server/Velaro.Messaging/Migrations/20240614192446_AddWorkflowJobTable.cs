using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowJobTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WorkflowJobId",
                table: "Conversations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WorkflowJobs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WorkflowName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkflowNodesBlob = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConversationId = table.Column<long>(type: "bigint", nullable: true),
                    CurrentNodeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataBlob = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowJobs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Conversations_WorkflowJobs_WorkflowJobId",
                table: "Conversations",
                column: "WorkflowJobId",
                principalTable: "WorkflowJobs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Conversations_WorkflowJobs_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.DropTable(
                name: "WorkflowJobs");

            migrationBuilder.DropIndex(
                name: "IX_Conversations_WorkflowJobId",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "WorkflowJobId",
                table: "Conversations");
        }
    }
}
