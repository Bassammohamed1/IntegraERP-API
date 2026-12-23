using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models
{
    public class UserConnection
    {
        [Key]
        public int ID { get; set; }
        [Required, MaxLength(25)]
        public string UserID { get; set; }
        [Required, MaxLength(25)]
        public string ConnectionID { get; set; }
    }
}
