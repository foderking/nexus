using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus.Database.Migrations;

/// <inheritdoc />
public partial class _20261213123629_EditUserNames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "first_name",
            schema: "id",
            table: "user");

        migrationBuilder.RenameColumn(
            name: "last_name",
            schema: "id",
            table: "user",
            newName: "display_name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "display_name",
            schema: "id",
            table: "user",
            newName: "last_name");

        migrationBuilder.AddColumn<string>(
            name: "first_name",
            schema: "id",
            table: "user",
            type: "text",
            nullable: false,
            defaultValue: "");
    }
}
