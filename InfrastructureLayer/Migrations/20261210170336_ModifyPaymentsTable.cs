using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfrastructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class ModifyPaymentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaymentMethods",
                table: "Payments",
                newName: "PaymentMethod");

            migrationBuilder.AddColumn<int>(
                name: "SalesInvoiceID",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_SalesInvoiceID",
                table: "Payments",
                column: "SalesInvoiceID",
                unique: true,
                filter: "[SalesInvoiceID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_SalesInvoiceID",
                table: "JournalEntries",
                column: "SalesInvoiceID",
                unique: false,
                filter: "[SalesInvoiceID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_SalesInvoices_SalesInvoiceID",
                table: "Payments",
                column: "SalesInvoiceID",
                principalTable: "SalesInvoices",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_SalesInvoices_SalesInvoiceID",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_SalesInvoiceID",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_SalesInvoiceID",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "SalesInvoiceID",
                table: "Payments");

            migrationBuilder.RenameColumn(
                name: "PaymentMethod",
                table: "Payments",
                newName: "PaymentMethods");
        }
    }
}
