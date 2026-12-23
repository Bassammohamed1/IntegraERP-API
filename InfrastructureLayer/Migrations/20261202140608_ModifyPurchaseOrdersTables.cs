using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPurchaseOrdersTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Products_ProductID",
                table: "StockMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_RawMaterials_RawMaterialID",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "PurchaseOrderItems");

            migrationBuilder.RenameColumn(
                name: "Subtotal",
                table: "PurchaseOrders",
                newName: "SubTotal");

            migrationBuilder.AlterColumn<int>(
                name: "RawMaterialID",
                table: "StockMovements",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "StockMovements",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ReceivedQuantity",
                table: "PurchaseOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalQuantity",
                table: "PurchaseOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Received",
                table: "PurchaseOrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Products_ProductID",
                table: "StockMovements",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_RawMaterials_RawMaterialID",
                table: "StockMovements",
                column: "RawMaterialID",
                principalTable: "RawMaterials",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_Products_ProductID",
                table: "StockMovements");

            migrationBuilder.DropForeignKey(
                name: "FK_StockMovements_RawMaterials_RawMaterialID",
                table: "StockMovements");

            migrationBuilder.DropColumn(
                name: "ReceivedQuantity",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "TotalQuantity",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "Received",
                table: "PurchaseOrderItems");

            migrationBuilder.RenameColumn(
                name: "SubTotal",
                table: "PurchaseOrders",
                newName: "Subtotal");

            migrationBuilder.AlterColumn<int>(
                name: "RawMaterialID",
                table: "StockMovements",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "StockMovements",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "TotalAmount",
                table: "PurchaseOrders",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Total",
                table: "PurchaseOrderItems",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_Products_ProductID",
                table: "StockMovements",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StockMovements_RawMaterials_RawMaterialID",
                table: "StockMovements",
                column: "RawMaterialID",
                principalTable: "RawMaterials",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
