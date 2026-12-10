using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

#nullable disable

namespace Nexus.Database.Migrations
{
    /// <inheritdoc />
    public partial class ProviderAndSessionConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_authentication_attempt_user_resolver_user_id",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropIndex(
                name: "ix_tenant_identity_provider_tenant_id",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "authority",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "client_id",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "domain",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "issuer",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "client_id",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "domain",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "is_success",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "issuer",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "resolved_user_id",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.RenameColumn(
                name: "resolver_user_id",
                schema: "id",
                table: "authentication_attempt",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "expired_at",
                schema: "id",
                table: "authentication_attempt",
                newName: "expires_at");

            migrationBuilder.RenameIndex(
                name: "ix_authentication_attempt_resolver_user_id",
                schema: "id",
                table: "authentication_attempt",
                newName: "ix_authentication_attempt_user_id");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:authentication_status", "completed,expired,failed,pending,processing")
                .Annotation("Npgsql:Enum:identity_provider_type", "custom,google,microsoft")
                .Annotation("Npgsql:Enum:session_status", "active,expired,inactive,revoked")
                .Annotation("Npgsql:Enum:tenant_status", "active,disabled,suspended")
                .Annotation("Npgsql:Enum:tenant_user_status", "active,pending,revoked,suspended")
                .Annotation("Npgsql:Enum:user_status", "active,inactive,suspended")
                .OldAnnotation("Npgsql:Enum:identity_provider_type", "custom,google,microsoft")
                .OldAnnotation("Npgsql:Enum:tenant_status", "active,disabled,suspended")
                .OldAnnotation("Npgsql:Enum:tenant_user_status", "active,pending,revoked,suspended")
                .OldAnnotation("Npgsql:Enum:user_status", "active,inactive,suspended");

            migrationBuilder.AddColumn<TenantProviderConfiguration>(
                name: "configuration",
                schema: "id",
                table: "tenant_identity_provider",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "completed_at",
                schema: "id",
                table: "authentication_attempt",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ip_address",
                schema: "id",
                table: "authentication_attempt",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<TenantProviderConfiguration>(
                name: "provider_configuration",
                schema: "id",
                table: "authentication_attempt",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<AuthenticationStatus>(
                name: "status",
                schema: "id",
                table: "authentication_attempt",
                type: "authentication_status",
                nullable: false,
                defaultValue: AuthenticationStatus.Pending);

            migrationBuilder.CreateTable(
                name: "session",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<SessionStatus>(type: "session_status", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    last_activity_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    authentication_attempt_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_session", x => x.id);
                    table.ForeignKey(
                        name: "fk_session_authentication_attempt_authentication_attempt_id",
                        column: x => x.authentication_attempt_id,
                        principalSchema: "id",
                        principalTable: "authentication_attempt",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_session_tenant_user_tenant_user_id",
                        column: x => x.tenant_user_id,
                        principalSchema: "id",
                        principalTable: "tenant_user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_tenant_identity_provider_tenant_id_identity_provider_id",
                schema: "id",
                table: "tenant_identity_provider",
                columns: new[] { "tenant_id", "identity_provider_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_identity_provider_provider_type",
                schema: "id",
                table: "identity_provider",
                column: "provider_type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_session_authentication_attempt_id",
                schema: "id",
                table: "session",
                column: "authentication_attempt_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_session_tenant_user_id_status",
                schema: "id",
                table: "session",
                columns: new[] { "tenant_user_id", "status" },
                unique: true,
                filter: "status = 'active'");

            migrationBuilder.AddForeignKey(
                name: "fk_authentication_attempt_user_user_id",
                schema: "id",
                table: "authentication_attempt",
                column: "user_id",
                principalSchema: "id",
                principalTable: "user",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_authentication_attempt_user_user_id",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropTable(
                name: "session",
                schema: "id");

            migrationBuilder.DropIndex(
                name: "ix_tenant_identity_provider_tenant_id_identity_provider_id",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropIndex(
                name: "ix_identity_provider_provider_type",
                schema: "id",
                table: "identity_provider");

            migrationBuilder.DropColumn(
                name: "configuration",
                schema: "id",
                table: "tenant_identity_provider");

            migrationBuilder.DropColumn(
                name: "completed_at",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "ip_address",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "provider_configuration",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.DropColumn(
                name: "status",
                schema: "id",
                table: "authentication_attempt");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "id",
                table: "authentication_attempt",
                newName: "resolver_user_id");

            migrationBuilder.RenameColumn(
                name: "expires_at",
                schema: "id",
                table: "authentication_attempt",
                newName: "expired_at");

            migrationBuilder.RenameIndex(
                name: "ix_authentication_attempt_user_id",
                schema: "id",
                table: "authentication_attempt",
                newName: "ix_authentication_attempt_resolver_user_id");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:identity_provider_type", "custom,google,microsoft")
                .Annotation("Npgsql:Enum:tenant_status", "active,disabled,suspended")
                .Annotation("Npgsql:Enum:tenant_user_status", "active,pending,revoked,suspended")
                .Annotation("Npgsql:Enum:user_status", "active,inactive,suspended")
                .OldAnnotation("Npgsql:Enum:authentication_status", "completed,expired,failed,pending,processing")
                .OldAnnotation("Npgsql:Enum:identity_provider_type", "custom,google,microsoft")
                .OldAnnotation("Npgsql:Enum:session_status", "active,expired,inactive,revoked")
                .OldAnnotation("Npgsql:Enum:tenant_status", "active,disabled,suspended")
                .OldAnnotation("Npgsql:Enum:tenant_user_status", "active,pending,revoked,suspended")
                .OldAnnotation("Npgsql:Enum:user_status", "active,inactive,suspended");

            migrationBuilder.AddColumn<string>(
                name: "authority",
                schema: "id",
                table: "tenant_identity_provider",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "client_id",
                schema: "id",
                table: "tenant_identity_provider",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "domain",
                schema: "id",
                table: "tenant_identity_provider",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "issuer",
                schema: "id",
                table: "tenant_identity_provider",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "client_id",
                schema: "id",
                table: "authentication_attempt",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "domain",
                schema: "id",
                table: "authentication_attempt",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "is_success",
                schema: "id",
                table: "authentication_attempt",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "issuer",
                schema: "id",
                table: "authentication_attempt",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "resolved_user_id",
                schema: "id",
                table: "authentication_attempt",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenant_identity_provider_tenant_id",
                schema: "id",
                table: "tenant_identity_provider",
                column: "tenant_id");

            migrationBuilder.AddForeignKey(
                name: "fk_authentication_attempt_user_resolver_user_id",
                schema: "id",
                table: "authentication_attempt",
                column: "resolver_user_id",
                principalSchema: "id",
                principalTable: "user",
                principalColumn: "id");
        }
    }
}
