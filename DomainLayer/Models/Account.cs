using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    public class Account
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public int Code { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Type { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public List<JournalEntryLine>? JournalEntryLines { get; set; }
    }
}
