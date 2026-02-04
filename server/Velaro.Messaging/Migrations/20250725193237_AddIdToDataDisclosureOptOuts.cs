using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddIdToDataDisclosureOptOuts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create a temporary table with the new structure
            migrationBuilder.Sql(@"
            CREATE TABLE DataDisclosureOptOuts_Temp (
                Id int IDENTITY(1,1) PRIMARY KEY,
                SiteId int NOT NULL,
                UserName nvarchar(max) NULL,
                DataDisclosureOptOutEnabled bit NOT NULL,
                Date datetimeoffset NOT NULL
            )");

            // Copy existing data to temp table
            migrationBuilder.Sql(@"
            INSERT INTO DataDisclosureOptOuts_Temp (SiteId, UserName, DataDisclosureOptOutEnabled, Date)
            SELECT SiteId, UserName, DataDisclosureOptOutEnabled, Date 
            FROM DataDisclosureOptOuts");

            // Drop the original table
            migrationBuilder.DropTable("DataDisclosureOptOuts");

            // Rename temp table to original name
            migrationBuilder.Sql("EXEC sp_rename 'DataDisclosureOptOuts_Temp', 'DataDisclosureOptOuts'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Create temp table with old structure
            migrationBuilder.Sql(@"
            CREATE TABLE DataDisclosureOptOuts_Temp (
                SiteId int PRIMARY KEY,
                UserName nvarchar(max) NULL,
                DataDisclosureOptOutEnabled bit NOT NULL,
                Date datetimeoffset NOT NULL
            )");

            // Copy data back (keeping only unique SiteIds)
            migrationBuilder.Sql(@"
            INSERT INTO DataDisclosureOptOuts_Temp (SiteId, UserName, DataDisclosureOptOutEnabled, Date)
            SELECT SiteId, UserName, DataDisclosureOptOutEnabled, Date 
            FROM DataDisclosureOptOuts 
            WHERE Id IN (
                SELECT MIN(Id) 
                FROM DataDisclosureOptOuts 
                GROUP BY SiteId
            )");

            // Drop current table
            migrationBuilder.DropTable("DataDisclosureOptOuts");

            // Rename temp back
            migrationBuilder.Sql("EXEC sp_rename 'DataDisclosureOptOuts_Temp', 'DataDisclosureOptOuts'");
        }
    }
}
