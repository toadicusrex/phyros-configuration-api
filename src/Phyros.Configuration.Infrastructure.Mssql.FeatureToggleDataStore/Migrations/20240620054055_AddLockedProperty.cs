using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phyros.Configuration.Infrastructure.Mssql.FeatureToggleDataStore.Migrations
{
    /// <inheritdoc />
    public partial class AddLockedProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Locked",
                table: "FeatureToggles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Locked",
                table: "FeatureToggles");
        }
    }
}
