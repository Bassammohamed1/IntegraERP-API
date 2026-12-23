using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateWarehouseDTO
    {
        [Required, Length(5, 25)]
        public string Name { get; set; }
        [Required, Length(5, 35)]
        public string Address { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
