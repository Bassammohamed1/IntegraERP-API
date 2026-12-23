using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class Delivery
    {
        [Key]
        public int ID { get; set; }
        public string DeliveryNumber => $"D-{SalesOrderId}-{DeliveredBy}";
        [Required, Length(10, 50)]
        public string Notes { get; set; }
        [Required, ForeignKey(nameof(SalesOrderId)), Range(0, int.MaxValue)]
        public int SalesOrderId { get; set; }
        public SalesOrder? SalesOrder { get; set; }
        [Required]
        public DateOnly DeliveryDate { get; set; }
        [Required]
        public DeliveryStatus DeliveryStatus { get; set; }
        [Required, Range(0, int.MaxValue)]
        public string DeliveredBy { get; set; }
        public int TotalShippedQuantity { get; set; } = 0;
    }
}
