using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scorecard.Organizations.Migrations
{
    /// <inheritdoc />
    public partial class IdentityGrants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ADR 0004: sign-up creates the organization as scorecard_identity, under the same RLS policy
            // (app.org_id = the new organization). No UPDATE or DELETE.
            migrationBuilder.Sql("GRANT SELECT, INSERT ON organizations TO scorecard_identity;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("REVOKE SELECT, INSERT ON organizations FROM scorecard_identity;");
        }
    }
}
