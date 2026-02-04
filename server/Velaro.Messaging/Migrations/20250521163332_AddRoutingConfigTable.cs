using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutingConfigTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoutingConfigId",
                table: "Teams",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RoutingConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteId = table.Column<int>(type: "int", nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoutingAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RoutingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UnassignAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UnassignWarningTime = table.Column<int>(type: "int", nullable: false),
                    UnassignTime = table.Column<int>(type: "int", nullable: false),
                    AutoResolve = table.Column<bool>(type: "bit", nullable: false),
                    AutoResolveTime = table.Column<int>(type: "int", nullable: false),
                    InactiveAgentAction = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BotAutoReassignment = table.Column<bool>(type: "bit", nullable: false),
                    BotAutoReassignmentTime = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutingConfigs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Teams_RoutingConfigId",
                table: "Teams",
                column: "RoutingConfigId",
                unique: true,
                filter: "[RoutingConfigId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_RoutingConfigs_RoutingConfigId",
                table: "Teams",
                column: "RoutingConfigId",
                principalTable: "RoutingConfigs",
                principalColumn: "Id");
            
            var script =
                @"INSERT INTO RoutingConfigs 
                (SiteId, TeamId, Name, RoutingAction, RoutingType, UnassignAction, UnassignWarningTime, UnassignTime, AutoResolve, AutoResolveTime, InactiveAgentAction, BotAutoReassignment, BotAutoReassignmentTime) 
                SELECT 
                SiteId, 
                Id AS TeamId, 
                CONCAT(Name, '- config'), 
                CASE WHEN AutoRoute = 1 THEN 'AutoRoute' ELSE 'Queue' END AS RoutingAction, 
                CASE WHEN RoutingType = 'roundRobin' THEN 'roundRobin' ELSE 'leastBusy' END AS RoutingType, 
                CASE WHEN AutoUnassign = 1 THEN 'Reroute' ELSE 'Nothing' END AS UnassignAction, 
                UnassignWarningTime, 
                UnassignTime, 
                AutoResolve, 
                AutoResolveTime, 
                CASE WHEN AutoUnassign = 1 THEN 'UnassignAgent' ELSE 'MakeUnavailable' END AS InactiveAgentAction, 
                BotAutoReassignment, 
                BotAutoReassignmentTime 
                FROM Teams";
            
            migrationBuilder.Sql(script);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teams_RoutingConfigs_RoutingConfigId",
                table: "Teams");

            migrationBuilder.DropTable(
                name: "RoutingConfigs");

            migrationBuilder.DropIndex(
                name: "IX_Teams_RoutingConfigId",
                table: "Teams");

            migrationBuilder.DropColumn(
                name: "RoutingConfigId",
                table: "Teams");
        }
    }
}
