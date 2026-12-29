using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMForce.AI.Harness.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229021721_AddNoticeChannel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Channel",
            table: "Notices",
            type: "TEXT",
            nullable: false,
            // Every notice stored so far is a comment on a ticket.
            defaultValue: "Ticket");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Channel",
            table: "Notices");
    }
}
