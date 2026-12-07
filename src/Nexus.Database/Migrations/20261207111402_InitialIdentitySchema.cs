using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Nexus.Database.Enums;

#nullable disable

namespace Nexus.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentitySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "id");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:identity_provider_type", "custom,google,microsoft")
                .Annotation("Npgsql:Enum:tenant_status", "active,disabled,suspended")
                .Annotation("Npgsql:Enum:tenant_user_status", "active,pending,revoked,suspended")
                .Annotation("Npgsql:Enum:user_status", "active,inactive,suspended");

            migrationBuilder.CreateTable(
                name: "identity_provider",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    provider_type = table.Column<IdentityProviderType>(type: "identity_provider_type", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_provider", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    slug = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<TenantStatus>(type: "tenant_status", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    last_name = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<UserStatus>(type: "user_status", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_identity_provider",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    identity_provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enabled = table.Column<bool>(type: "boolean", nullable: false),
                    authority = table.Column<string>(type: "text", nullable: false),
                    issuer = table.Column<string>(type: "text", nullable: false),
                    client_id = table.Column<string>(type: "text", nullable: false),
                    domain = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_identity_provider", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_identity_provider_identity_provider_identity_provide",
                        column: x => x.identity_provider_id,
                        principalSchema: "id",
                        principalTable: "identity_provider",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_tenant_identity_provider_tenant_tenant_id",
                        column: x => x.tenant_id,
                        principalSchema: "id",
                        principalTable: "tenant",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "external_identity",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    issuer = table.Column<string>(type: "text", nullable: false),
                    subject = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    identity_provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_external_identity", x => x.id);
                    table.ForeignKey(
                        name: "fk_external_identity_identity_provider_identity_provider_id",
                        column: x => x.identity_provider_id,
                        principalSchema: "id",
                        principalTable: "identity_provider",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_external_identity_user_user_id",
                        column: x => x.user_id,
                        principalSchema: "id",
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tenant_user",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<TenantUserStatus>(type: "tenant_user_status", nullable: false),
                    joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tenant_user", x => x.id);
                    table.ForeignKey(
                        name: "fk_tenant_user_tenant_tenant_id",
                        column: x => x.tenant_id,
                        principalSchema: "id",
                        principalTable: "tenant",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_tenant_user_user_user_id",
                        column: x => x.user_id,
                        principalSchema: "id",
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "authentication_attempt",
                schema: "id",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_identity_provider_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issuer = table.Column<string>(type: "text", nullable: false),
                    client_id = table.Column<string>(type: "text", nullable: false),
                    domain = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expired_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    is_success = table.Column<bool>(type: "boolean", nullable: true),
                    resolved_user_id = table.Column<long>(type: "bigint", nullable: true),
                    resolver_user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_authentication_attempt", x => x.id);
                    table.ForeignKey(
                        name: "fk_authentication_attempt_tenant_identity_provider_tenant_iden",
                        column: x => x.tenant_identity_provider_id,
                        principalSchema: "id",
                        principalTable: "tenant_identity_provider",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_authentication_attempt_user_resolver_user_id",
                        column: x => x.resolver_user_id,
                        principalSchema: "id",
                        principalTable: "user",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_authentication_attempt_resolver_user_id",
                schema: "id",
                table: "authentication_attempt",
                column: "resolver_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_authentication_attempt_tenant_identity_provider_id",
                schema: "id",
                table: "authentication_attempt",
                column: "tenant_identity_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_external_identity_identity_provider_id",
                schema: "id",
                table: "external_identity",
                column: "identity_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_external_identity_issuer_subject",
                schema: "id",
                table: "external_identity",
                columns: new[] { "issuer", "subject" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_external_identity_user_id",
                schema: "id",
                table: "external_identity",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_identity_provider_identity_provider_id",
                schema: "id",
                table: "tenant_identity_provider",
                column: "identity_provider_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_identity_provider_tenant_id",
                schema: "id",
                table: "tenant_identity_provider",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_tenant_user_tenant_id_user_id",
                schema: "id",
                table: "tenant_user",
                columns: new[] { "tenant_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tenant_user_user_id",
                schema: "id",
                table: "tenant_user",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "authentication_attempt",
                schema: "id");

            migrationBuilder.DropTable(
                name: "external_identity",
                schema: "id");

            migrationBuilder.DropTable(
                name: "tenant_user",
                schema: "id");

            migrationBuilder.DropTable(
                name: "tenant_identity_provider",
                schema: "id");

            migrationBuilder.DropTable(
                name: "user",
                schema: "id");

            migrationBuilder.DropTable(
                name: "identity_provider",
                schema: "id");

            migrationBuilder.DropTable(
                name: "tenant",
                schema: "id");
        }
    }
}
