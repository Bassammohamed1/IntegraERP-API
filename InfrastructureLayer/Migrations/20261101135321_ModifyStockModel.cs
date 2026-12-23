using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class ModifyStockModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Products_ProductID",
                table: "Stocks");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_RawMaterials_RawMaterialID",
                table: "Stocks");

            migrationBuilder.AlterColumn<int>(
                name: "RawMaterialID",
                table: "Stocks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "Stocks",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Products_ProductID",
                table: "Stocks",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_RawMaterials_RawMaterialID",
                table: "Stocks",
                column: "RawMaterialID",
                principalTable: "RawMaterials",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_Products_ProductID",
                table: "Stocks");

            migrationBuilder.DropForeignKey(
                name: "FK_Stocks_RawMaterials_RawMaterialID",
                table: "Stocks");

            migrationBuilder.AlterColumn<int>(
                name: "RawMaterialID",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProductID",
                table: "Stocks",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_Products_ProductID",
                table: "Stocks",
                column: "ProductID",
                principalTable: "Products",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Stocks_RawMaterials_RawMaterialID",
                table: "Stocks",
                column: "RawMaterialID",
                principalTable: "RawMaterials",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
