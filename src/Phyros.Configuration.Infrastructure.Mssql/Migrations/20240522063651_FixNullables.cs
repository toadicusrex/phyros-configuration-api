using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Phyros.Configuration.Infrastructure.Mssql.Migrations
{
	/// <inheritdoc />
	public partial class FixNullables : Migration
	{
		/// <inheritdoc />
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AlterColumn<string>(
					name: "Value",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(max)",
					nullable: false,
					defaultValue: "",
					oldClrType: typeof(string),
					oldType: "nvarchar(max)",
					oldNullable: true);

			migrationBuilder.AlterColumn<string>(
					name: "OrganizationalUnit",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(450)",
					nullable: false,
					defaultValue: "",
					oldClrType: typeof(string),
					oldType: "nvarchar(450)",
					oldNullable: true);

			migrationBuilder.AlterColumn<string>(
					name: "Key",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(450)",
					nullable: false,
					defaultValue: "",
					oldClrType: typeof(string),
					oldType: "nvarchar(450)",
					oldNullable: true);
		}

		/// <inheritdoc />
		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AlterColumn<string>(
					name: "Value",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(max)",
					nullable: true,
					oldClrType: typeof(string),
					oldType: "nvarchar(max)");

			migrationBuilder.AlterColumn<string>(
					name: "OrganizationalUnit",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(450)",
					nullable: true,
					oldClrType: typeof(string),
					oldType: "nvarchar(450)");

			migrationBuilder.AlterColumn<string>(
					name: "Key",
					schema: "Configuration",
					table: "Setting",
					type: "nvarchar(450)",
					nullable: true,
					oldClrType: typeof(string),
					oldType: "nvarchar(450)");
		}
	}
}
