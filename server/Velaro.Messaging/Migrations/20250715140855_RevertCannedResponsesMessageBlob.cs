using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class RevertCannedResponsesMessageBlob : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MessagesBlob",
                table: "CannedResponses",
                newName: "Message");
            
            var messageUpdateSql = "UPDATE CannedResponses SET [Message] = JSON_VALUE([Message], '$[0]') WHERE LEFT(LTRIM([Message]), 1) = '[';"; 
            migrationBuilder.Sql(messageUpdateSql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Message",
                table: "CannedResponses",
                newName: "MessagesBlob");
        }
    }
}
