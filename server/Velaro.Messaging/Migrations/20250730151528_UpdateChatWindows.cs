using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class UpdateChatWindows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //Create default chat windows
            migrationBuilder.Sql(@"INSERT INTO ChatWindows (SiteId, Name, CreatedByUserId, LanguageConfigId, StyleConfigId, UpdateTimestamp, IsDeleted)
            SELECT DISTINCT 
                lc.SiteId,
                'Default Chat Window' as Name,
                (SELECT TOP 1 Id FROM WorkspaceUsers WHERE SiteId = lc.SiteId ORDER BY Id) as CreatedByUserId,
                (SELECT TOP 1 Id FROM MessengerLanguageConfigs WHERE SiteId = lc.SiteId ORDER BY Id) as LanguageConfigId,
                (SELECT TOP 1 Id FROM MessengerStyleConfigs WHERE SiteId = lc.SiteId ORDER BY Id) as StyleConfigId,
                GETUTCDATE() as UpdateTimestamp,
                0 as IsDeleted
            FROM MessengerLanguageConfigs lc
            WHERE NOT EXISTS (
                SELECT 1 FROM ChatWindows cw WHERE cw.SiteId = lc.SiteId
            )
            AND EXISTS (
                SELECT 1 FROM MessengerStyleConfigs sc WHERE sc.SiteId = lc.SiteId
            )
            AND EXISTS (
                SELECT 1 FROM WorkspaceUsers wu WHERE wu.SiteId = lc.SiteId
            );
        ");

            //Create corresponding workflow rules
            migrationBuilder.Sql(@"
INSERT INTO WorkflowRules (SiteId, [Trigger], Priority, RuleJson, ValueJson)
            SELECT DISTINCT 
                lc.SiteId,
                'determine-chat-window' as [Trigger],
                1 as Priority,
                '[]' as RuleJson,
                '{""chatWindow"":""Default Chat Window""}' as ValueJson
            FROM MessengerLanguageConfigs lc
            WHERE NOT EXISTS (
                SELECT 1 FROM WorkflowRules wr WHERE wr.SiteId = lc.SiteId AND wr.[Trigger] = 'determine-chat-window'
            )
            AND EXISTS (
                SELECT 1 FROM MessengerStyleConfigs sc WHERE sc.SiteId = lc.SiteId
            )
            AND EXISTS (
                SELECT 1 FROM ChatWindows cw WHERE cw.SiteId = lc.SiteId
            );");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            DELETE FROM WorkflowRules 
            WHERE [Trigger] = 'determine-chat-window' 
            AND ValueJson = '{""chatWindow"":""Default Chat Window""}';
            ");
        
            migrationBuilder.Sql("DELETE FROM ChatWindows WHERE Name = 'Default Chat Window';");
        }
    }
}
