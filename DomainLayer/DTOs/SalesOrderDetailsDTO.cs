
namespace DomainLayer.DTOs
{
    public class SalesOrderDetailsDTO
    {
        public int ID { get; set; }
        public string OrderNumber { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
        public string SalesOrderStatus { get; set; }
        public int TotalQuantity { get; set; }
        public int DeliveredQuantity { get; set; } 
        public double SubTotal { get; set; }
        public double TaxAmount { get; set; }
        public double TotalAmount { get; set; }
        public string Notes { get; set; }
        public string CustomerID { get; set; }
        public IEnumerable<SalesOrderItemDetailsDTO>? SalesOrderItemsDetails { get; set; }
        public int InvoiceID { get; set; }
        public DateOnly InvoiceDate { get; set; }
        public DateOnly DueDate { get; set; }
        public string SalesInvoiceStatus { get; set; }
        public double PaidAmount { get; set; }
        public int DeliveryID { get; set; }
        public string DeliveryNumber { get; set; }
        public DateOnly DeliveryDate { get; set; }
        public string DeliveryStatus { get; set; }
        public int TotalShippedQuantity { get; set; }
    }
}
