using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus.Database.Migrations;

/// <inheritdoc />
public partial class _20261214135953_AddUserEmail : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "email",
            schema: "id",
            table: "user",
            type: "text",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "email",
            schema: "id",
            table: "user");
    }
}
