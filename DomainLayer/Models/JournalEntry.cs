using DomainLayer.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DomainLayer.Models
{
    public class JournalEntry
    {
        [Key]
        public int ID { get; set; }
        public string EntryNumber => $"JE-{ID}";
        [Required]
        public DateTime EntryDate { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public JournalEntryStatus JournalEntryStatus { get; set; }
        [ForeignKey(nameof(SalesInvoiceID))]
        public int? SalesInvoiceID { get; set; }
        public SalesInvoice? SalesInvoice { get; set; }
        public List<JournalEntryLine>? JournalEntryLines { get; set; }
    }
}