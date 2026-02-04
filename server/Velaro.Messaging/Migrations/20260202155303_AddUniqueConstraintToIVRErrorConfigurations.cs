using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Velaro.Messaging.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueConstraintToIVRErrorConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First, alter ErrorCategory column to have max length (required for unique index)
            migrationBuilder.AlterColumn<string>(
                name: "ErrorCategory",
                table: "IVRErrorMessageConfigurations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            // Now add unique constraint to prevent duplicate configurations for same (SiteId, TeamId, ErrorCategory)
            migrationBuilder.CreateIndex(
                name: "IX_IVRErrorMessageConfigurations_SiteId_TeamId_ErrorCategory_Unique",
                table: "IVRErrorMessageConfigurations",
                columns: new[] { "SiteId", "TeamId", "ErrorCategory" },
                unique: true,
                filter: "[IsActive] = 1");  // Only enforce uniqueness for active records
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_IVRErrorMessageConfigurations_SiteId_TeamId_ErrorCategory_Unique",
                table: "IVRErrorMessageConfigurations");

            // Revert ErrorCategory back to nvarchar(max)
            migrationBuilder.AlterColumn<string>(
                name: "ErrorCategory",
                table: "IVRErrorMessageConfigurations",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
