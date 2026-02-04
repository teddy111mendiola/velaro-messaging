using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddConversationAssignmentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "ConversationBases",
                type: "nvarchar(255)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "StartTimestamp",
                table: "ConversationBases",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedReason",
                table: "ConversationBases",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedBy",
                table: "ConversationBases",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ConversationAssignments",
                columns: table => new
                {
                    Order = table.Column<int>(type: "int", nullable: false),
                    ConversationBaseId = table.Column<long>(type: "bigint", nullable: false),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EndDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Picture = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: true),
                    WorkspaceUserId = table.Column<int>(type: "int", nullable: true),
                    AiName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AIConfigurationId = table.Column<int>(type: "int", nullable: true),
                    BotProfileId = table.Column<int>(type: "int", nullable: true),
                    AutomationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AutomationId = table.Column<int>(type: "int", nullable: true),
                    AutomationJobId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    WorkflowName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkflowId = table.Column<int>(type: "int", nullable: true),
                    WorkflowJobId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationAssignments", x => new { x.Order, x.ConversationBaseId });
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_AIConfigurations_AIConfigurationId",
                        column: x => x.AIConfigurationId,
                        principalTable: "AIConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_AutomationJobs_AutomationJobId",
                        column: x => x.AutomationJobId,
                        principalTable: "AutomationJobs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_BotProfiles_BotProfileId",
                        column: x => x.BotProfileId,
                        principalTable: "BotProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_ConversationBases_ConversationBaseId",
                        column: x => x.ConversationBaseId,
                        principalTable: "ConversationBases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_WorkflowJobs_WorkflowJobId",
                        column: x => x.WorkflowJobId,
                        principalTable: "WorkflowJobs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_Workflows_WorkflowId",
                        column: x => x.WorkflowId,
                        principalTable: "Workflows",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConversationAssignments_WorkspaceUsers_WorkspaceUserId",
                        column: x => x.WorkspaceUserId,
                        principalTable: "WorkspaceUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_AIConfigurationId",
                table: "ConversationAssignments",
                column: "AIConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_AutomationJobId",
                table: "ConversationAssignments",
                column: "AutomationJobId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_BotProfileId",
                table: "ConversationAssignments",
                column: "BotProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_ConversationBaseId",
                table: "ConversationAssignments",
                column: "ConversationBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_WorkflowId",
                table: "ConversationAssignments",
                column: "WorkflowId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_WorkflowJobId",
                table: "ConversationAssignments",
                column: "WorkflowJobId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationAssignments_WorkspaceUserId",
                table: "ConversationAssignments",
                column: "WorkspaceUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConversationAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "Topic",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "StartTimestamp",
                table: "ConversationBases",
                type: "datetimeoffset",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset");

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedReason",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolvedBy",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
