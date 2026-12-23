using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateCategoryDTO
    {
        [Required, Length(4, 50)]
        public string Name { get; set; }
        [Required, Length(5, 100)]
        public string Description { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
