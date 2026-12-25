using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMForce.AI.Harness.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224231956_AddTracker : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Every run stored so far is from Azure Boards.
        migrationBuilder.AddColumn<int>(
            name: "Tracker",
            table: "TicketRuns",
            type: "INTEGER",
            nullable: false,
            defaultValue: 1);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Tracker",
            table: "TicketRuns");
    }
}
