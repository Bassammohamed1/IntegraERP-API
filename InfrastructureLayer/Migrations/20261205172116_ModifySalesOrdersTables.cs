using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class ModifySalesOrdersTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "SalesOrders");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "ProductionOrders");

            migrationBuilder.RenameColumn(
                name: "Subtotal",
                table: "SalesOrders",
                newName: "SubTotal");

            migrationBuilder.RenameColumn(
                name: "OrderNumber",
                table: "SalesOrders",
                newName: "TotalQuantity");

            migrationBuilder.AddColumn<int>(
                name: "DeliveredQuantity",
                table: "SalesOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Delivered",
                table: "SalesOrderItem",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveredQuantity",
                table: "SalesOrders");

            migrationBuilder.DropColumn(
                name: "Delivered",
                table: "SalesOrderItem");

            migrationBuilder.RenameColumn(
                name: "SubTotal",
                table: "SalesOrders",
                newName: "Subtotal");

            migrationBuilder.RenameColumn(
                name: "TotalQuantity",
                table: "SalesOrders",
                newName: "OrderNumber");

            migrationBuilder.AddColumn<double>(
                name: "TotalAmount",
                table: "SalesOrders",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Total",
                table: "SalesOrderItem",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "ProductionOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
