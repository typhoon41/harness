using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMForce.AI.Harness.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261218133401_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TicketRuns",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TicketId = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<long>(type: "INTEGER", nullable: false),
                IsFinished = table.Column<bool>(type: "INTEGER", nullable: false),
                OwesNotice = table.Column<bool>(type: "INTEGER", nullable: false),
                State = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketRuns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UsagePauses",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                ResumesAt = table.Column<long>(type: "INTEGER", nullable: true),
                Attempts = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsagePauses", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TicketRuns_IsFinished",
            table: "TicketRuns",
            column: "IsFinished");

        migrationBuilder.CreateIndex(
            name: "IX_TicketRuns_TicketId_CreatedAt",
            table: "TicketRuns",
            columns: new[] { "TicketId", "CreatedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TicketRuns");

        migrationBuilder.DropTable(
            name: "UsagePauses");
    }
}
