
namespace DomainLayer.DTOs
{
    public class PurchaseOrderDetailsDTO
    {
        public int ID { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
        public double SubTotal { get; set; }
        public double Tax { get; set; }
        public double TotalAmount { get; set; }
        public int TotalQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public string OrderStatus { get; set; }
        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierEmail { get; set; }
        public string SupplierPhone { get; set; }
        public bool IsSupplierActive { get; set; }
        public IEnumerable<RawMaterialDetailsDTO> RawMaterials { get; set; }
    }
}
