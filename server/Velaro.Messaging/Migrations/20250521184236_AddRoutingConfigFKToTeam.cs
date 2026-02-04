using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutingConfigFKToTeam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var teamScript =
                @"UPDATE Teams 
                SET RoutingConfigId = (SELECT Id FROM RoutingConfigs WHERE TeamId = Teams.Id);
                 ";
            
            migrationBuilder.Sql(teamScript);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
