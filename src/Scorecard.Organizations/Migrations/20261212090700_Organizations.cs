using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scorecard.Organizations.Migrations
{
    /// <inheritdoc />
    public partial class Organizations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "organizations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizations", x => x.id);
                });

            // ADR 0002, layer 2: Row-Level Security. FORCE applies it to the table owner too; the
            // application connects as scorecard_app (not the owner, no BYPASSRLS). No tenant set
            // (app.org_id empty or missing) → NULL → the policy matches no row.
            migrationBuilder.Sql("ALTER TABLE organizations ENABLE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("ALTER TABLE organizations FORCE ROW LEVEL SECURITY;");
            migrationBuilder.Sql("""
                CREATE POLICY tenant_isolation ON organizations
                    USING (id = nullif(current_setting('app.org_id', true), '')::uuid)
                    WITH CHECK (id = nullif(current_setting('app.org_id', true), '')::uuid);
                """);
            migrationBuilder.Sql("GRANT SELECT, INSERT, UPDATE, DELETE ON organizations TO scorecard_app;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP POLICY IF EXISTS tenant_isolation ON organizations;");
            migrationBuilder.DropTable(
                name: "organizations");
        }
    }
}
