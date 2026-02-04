using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddDataDisclosureOptOuttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataDisclosureOptOuts",
                columns: table => new
                {
                    SiteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataDisclosureOptOuts", x => x.SiteId);
                });

            migrationBuilder.Sql(
                "SET IDENTITY_INSERT DataDisclosureOptOuts ON;" +
                "INSERT INTO DataDisclosureOptOuts (SiteId, [Date], UserName)" +
                "SELECT DISTINCT SiteId, GETDATE(), 'system'" +
                "FROM Teams;" +
                "SET IDENTITY_INSERT DataDisclosureOptOuts OFF;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataDisclosureOptOuts");
        }
    }
}
