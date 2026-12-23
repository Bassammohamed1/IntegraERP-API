using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateAccountDTO
    {
        [Required, Range(0, int.MaxValue, ErrorMessage = "Code must be greater than zero.")]
        public int Code { get; set; }
        [Required, Length(4, 25)]
        public string Name { get; set; }
        [Required, Length(4, 20)]
        public string Type { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
