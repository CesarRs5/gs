using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gamestore.Data;

/// <inheritdoc />
[ExcludeFromCodeCoverage]
public partial class GameClassCorrection : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "key",
            table: "Games",
            newName: "Key");

        migrationBuilder.RenameIndex(
            name: "IX_Games_key",
            table: "Games",
            newName: "IX_Games_Key");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Key",
            table: "Games",
            newName: "key");

        migrationBuilder.RenameIndex(
            name: "IX_Games_Key",
            table: "Games",
            newName: "IX_Games_key");
    }
}
