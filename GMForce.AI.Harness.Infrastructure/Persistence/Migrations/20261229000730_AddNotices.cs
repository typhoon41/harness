using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GMForce.AI.Harness.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229000730_AddNotices : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Notices",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Key = table.Column<string>(type: "TEXT", nullable: false),
                RunId = table.Column<Guid>(type: "TEXT", nullable: false),
                Tracker = table.Column<string>(type: "TEXT", nullable: false),
                TicketId = table.Column<string>(type: "TEXT", nullable: false),
                Text = table.Column<string>(type: "TEXT", nullable: false),
                RemovesFlag = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notices", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Notices_RunId",
            table: "Notices",
            column: "RunId");

        migrationBuilder.Sql("UPDATE TicketRuns SET Tracker = CASE Tracker WHEN 2 THEN 'Jira' ELSE 'AzureBoards' END;");

        // The key is the one the comment may already be posted under, so that it is not posted twice.
        migrationBuilder.Sql("""
            INSERT INTO Notices (Id, "Key", RunId, Tracker, TicketId, Text, RemovesFlag)
            SELECT Id, lower(replace(Id, '-', '')) || '-' || strftime('%s', substr(json_extract(State, '$.FinishedAt'), 1, 19)),
                Id, Tracker, TicketId, json_extract(State, '$.Notice.Text'), json_extract(State, '$.Notice.RemovesFlag')
            FROM TicketRuns WHERE OwesNotice = 1;
            """);

        migrationBuilder.DropColumn(
            name: "OwesNotice",
            table: "TicketRuns");

        migrationBuilder.AlterColumn<string>(
            name: "Tracker",
            table: "TicketRuns",
            type: "TEXT",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "INTEGER");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Notices");

        migrationBuilder.Sql("UPDATE TicketRuns SET Tracker = CASE Tracker WHEN 'Jira' THEN 2 ELSE 1 END;");

        migrationBuilder.AlterColumn<int>(
            name: "Tracker",
            table: "TicketRuns",
            type: "INTEGER",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "TEXT");

        migrationBuilder.AddColumn<bool>(
            name: "OwesNotice",
            table: "TicketRuns",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);
    }
}
