using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gamestore.Data;

/// <inheritdoc />
public partial class RestricBehaviorAddedToOrder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderGames_Orders_OrderId",
            table: "OrderGames");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderGames_Orders_OrderId",
            table: "OrderGames",
            column: "OrderId",
            principalTable: "Orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_OrderGames_Orders_OrderId",
            table: "OrderGames");

        migrationBuilder.AddForeignKey(
            name: "FK_OrderGames_Orders_OrderId",
            table: "OrderGames",
            column: "OrderId",
            principalTable: "Orders",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
