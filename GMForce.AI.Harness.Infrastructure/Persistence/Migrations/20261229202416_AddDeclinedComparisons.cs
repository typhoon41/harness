using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMForce.AI.Harness.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229202416_AddDeclinedComparisons : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DeclinedComparisons",
            columns: table => new
            {
                Fingerprint = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeclinedComparisons", x => x.Fingerprint);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DeclinedComparisons");
    }
}
