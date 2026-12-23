using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPaymentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BusinessPartnerID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "PaymentNumber",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ReferenceNumber",
                table: "Payments");

            migrationBuilder.RenameColumn(
                name: "Subtotal",
                table: "SalesInvoices",
                newName: "SubTotal");

            migrationBuilder.AddColumn<string>(
                name: "CustomerID",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierID",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SupplierID",
                table: "Payments",
                column: "SupplierID",
                unique: true,
                filter: "[SupplierID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Suppliers_SupplierID",
                table: "Payments",
                column: "SupplierID",
                principalTable: "Suppliers",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Suppliers_SupplierID",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_SupplierID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CustomerID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "SupplierID",
                table: "Payments");

            migrationBuilder.RenameColumn(
                name: "SubTotal",
                table: "SalesInvoices",
                newName: "Subtotal");

            migrationBuilder.AddColumn<string>(
                name: "BusinessPartnerID",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentNumber",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReferenceNumber",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
