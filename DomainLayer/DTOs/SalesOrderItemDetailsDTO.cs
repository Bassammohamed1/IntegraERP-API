
namespace DomainLayer.DTOs
{
    public class SalesOrderItemDetailsDTO
    {
        public int ID { get; set; }
        public int Quantity { get; set; }
        public int Delivered { get; set; } 
        public double UnitPrice { get; set; }
        public double Discount { get; set; }
        public double Tax { get; set; }
        public double Total { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string UnitOfMeasure { get; set; }
        public bool IsActive { get; set; }
        public double SellingPrice { get; set; }
        public double CostPrice { get; set; }
        public int CategoryID { get; set; }
    }
}
