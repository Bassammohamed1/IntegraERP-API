using System.ComponentModel.DataAnnotations;

namespace DomainLayer.DTOs
{
    public class CreateJournalEntryLineDTO
    {
        [Required, Range(0, int.MaxValue, ErrorMessage = "Debit must be greater than zero.")]
        public double Debit { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Credit must be greater than zero.")]
        public double Credit { get; set; }
        [Required, Range(0, int.MaxValue, ErrorMessage = "Account id must be greater than zero.")]
        public int AccountID { get; set; }
    }
}
