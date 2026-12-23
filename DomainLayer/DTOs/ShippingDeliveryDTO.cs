
namespace DomainLayer.DTOs
{
    public class ShippingDeliveryDTO
    {
        public int SalesOrderID { get; set; }
        public List<ShippingOrderItemDTO> ShippingOrderItems { get; set; }
    }
}