using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus.Database.Migrations;

/// <inheritdoc />
public partial class _20261216225823_DropUniqueActiveSessionConstraint : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_session_tenant_user_id_status",
            schema: "id",
            table: "session");

        migrationBuilder.CreateIndex(
            name: "ix_session_tenant_user_id_status",
            schema: "id",
            table: "session",
            columns: new[] { "tenant_user_id", "status" },
            filter: "status = 'active'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_session_tenant_user_id_status",
            schema: "id",
            table: "session");

        migrationBuilder.CreateIndex(
            name: "ix_session_tenant_user_id_status",
            schema: "id",
            table: "session",
            columns: new[] { "tenant_user_id", "status" },
            unique: true,
            filter: "status = 'active'");
    }
}
