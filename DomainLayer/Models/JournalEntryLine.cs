using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class JournalEntryLine
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public double Debit { get; set; }
        [Required]
        public double Credit { get; set; }
        [ForeignKey(nameof(JournalEntryID)), Required]
        public int JournalEntryID { get; set; }
        public JournalEntry? JournalEntry { get; set; }
        [ForeignKey(nameof(AccountID)), Required]
        public int AccountID { get; set; }
        public Account? Account { get; set; }
    }
}
