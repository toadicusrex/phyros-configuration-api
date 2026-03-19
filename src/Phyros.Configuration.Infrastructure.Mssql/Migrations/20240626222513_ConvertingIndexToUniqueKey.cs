using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phyros.Configuration.Infrastructure.Mssql.Migrations
{
    /// <inheritdoc />
    public partial class ConvertingIndexToUniqueKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Setting_OrganizationalUnit_Key",
                schema: "Configuration",
                table: "Setting");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Setting_OrganizationalUnit_Key",
                schema: "Configuration",
                table: "Setting",
                columns: new[] { "OrganizationalUnit", "Key" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropUniqueConstraint(
                name: "AK_Setting_OrganizationalUnit_Key",
                schema: "Configuration",
                table: "Setting");

            migrationBuilder.CreateIndex(
                name: "IX_Setting_OrganizationalUnit_Key",
                schema: "Configuration",
                table: "Setting",
                columns: new[] { "OrganizationalUnit", "Key" });
        }
    }
}
