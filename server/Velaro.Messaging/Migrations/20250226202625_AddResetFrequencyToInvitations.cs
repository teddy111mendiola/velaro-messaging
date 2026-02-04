using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddResetFrequencyToInvitations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ResetFrequency",
                table: "Invitations",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.Sql("UPDATE Invitations SET ResetFrequency = 'Never'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetFrequency",
                table: "Invitations");
        }
    }
}
