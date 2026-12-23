
namespace DomainLayer.DTOs
{
    public class StockDetailsDTO
    {
        public int Quantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity { get; set; }
        public int? ProductID { get; set; }
        public int? RawMaterialID { get; set; }
        public int WarehouseID { get; set; }
    }
}
