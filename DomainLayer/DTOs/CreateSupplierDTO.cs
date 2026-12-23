using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateSupplierDTO
    {
        [Required, Length(5, 25)]
        public string Name { get; set; }
        [Required, Length(5, 35)]
        public string Address { get; set; }
        [Required, EmailAddress, MaxLength(30)]
        public string Email { get; set; }
        [Required, MaxLength(15), Phone]
        public string Phone { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
