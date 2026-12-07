using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus.Database.Migrations
{
    /// <inheritdoc />
    public partial class UpdateIdentityInitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "scheme",
                schema: "id",
                table: "identity_provider",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "scheme",
                schema: "id",
                table: "authentication_attempt",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_slug",
                schema: "id",
                table: "tenant",
                column: "slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_tenant_slug",
                schema: "id",
                table: "tenant");

            migrationBuilder.DropColumn(
                name: "scheme",
                schema: "id",
                table: "identity_provider");

            migrationBuilder.DropColumn(
                name: "scheme",
                schema: "id",
                table: "authentication_attempt");
        }
    }
}
