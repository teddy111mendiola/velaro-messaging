using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddContactStatusToConversation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactStatus",
                table: "ConversationBases",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.Sql(@"Update [ConversationBases] Set [ContactStatus] = 'Exited' Where [Status] = 'Resolved'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactStatus",
                table: "ConversationBases");
        }
    }
}
