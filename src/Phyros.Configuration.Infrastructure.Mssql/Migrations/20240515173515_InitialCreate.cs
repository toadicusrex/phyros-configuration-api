using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phyros.Configuration.Infrastructure.Mssql.Migrations
{
	/// <inheritdoc />
	public partial class InitialCreate : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.EnsureSchema(
					name: "MonolithDeployment");

			migrationBuilder.EnsureSchema(
					name: "Configuration");

			migrationBuilder.CreateTable(
					name: "DeploymentRecord",
					schema: "MonolithDeployment",
					columns: table => new
					{
						DeploymentRecordId = table.Column<int>(type: "int", nullable: false)
									.Annotation("SqlServer:Identity", "1, 1"),
						OrganizationalUnit = table.Column<string>(type: "nvarchar(450)", nullable: true),
						Version = table.Column<string>(type: "nvarchar(max)", nullable: true),
						TimeStampUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
					},
					constraints: table =>
					{
						table.PrimaryKey("PK_DeploymentRecord", x => x.DeploymentRecordId);
					});

			migrationBuilder.CreateTable(
					name: "Setting",
					schema: "Configuration",
					columns: table => new
					{
						ConfigurationSettingId = table.Column<int>(type: "int", nullable: false)
									.Annotation("SqlServer:Identity", "1, 1"),
						OrganizationalUnit = table.Column<string>(type: "nvarchar(450)", nullable: true),
						Key = table.Column<string>(type: "nvarchar(450)", nullable: true),
						Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
						ValueType = table.Column<string>(type: "nvarchar(max)", nullable: true),
						Locked = table.Column<bool>(type: "bit", nullable: false)
					},
					constraints: table =>
					{
						table.PrimaryKey("PK_Setting", x => x.ConfigurationSettingId);
					});

			migrationBuilder.CreateIndex(
					name: "IX_DeploymentRecord_OrganizationalUnit",
					schema: "MonolithDeployment",
					table: "DeploymentRecord",
					column: "OrganizationalUnit");

			migrationBuilder.CreateIndex(
					name: "IX_DeploymentRecord_OrganizationalUnit_TimeStampUtc",
					schema: "MonolithDeployment",
					table: "DeploymentRecord",
					columns: new[] { "OrganizationalUnit", "TimeStampUtc" });

			migrationBuilder.CreateIndex(
					name: "IX_Setting_OrganizationalUnit_Key",
					schema: "Configuration",
					table: "Setting",
					columns: new[] { "OrganizationalUnit", "Key" });
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
					name: "DeploymentRecord",
					schema: "MonolithDeployment");

			migrationBuilder.DropTable(
					name: "Setting",
					schema: "Configuration");
		}
	}
}
