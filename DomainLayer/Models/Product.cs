using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public UnitOfMeasure UnitOfMeasure { get; set; }
        [Required]
        public bool IsActive { get; set; }
        [Required, Range(0, int.MaxValue)]
        public double SellingPrice { get; set; }
        [Required]
        public double CostPrice { get; set; }
        [ForeignKey(nameof(CategoryID)), Required]
        public int CategoryID { get; set; }
        public Category? Category { get; set; }
        public BillOfMaterial? BillOfMaterial { get; set; }
        public ProductionOrder? ProductionOrder { get; set; }
        public ProductionOutput? ProductionOutput { get; set; }
        public SalesOrderItem? SalesOrderItem { get; set; }
        public List<Notification>? Notifications { get; set; }
    }
}
