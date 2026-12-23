using ApplicationLayer.Helpers;
using DomainLayer.DTOs;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IJournalEntriesService
    {
        Task<ProcessResult> CreateJournalEntry(int? salesInvoiceID, IEnumerable<CreateJournalEntryLineDTO> data);
        Task<ProcessResult> PostJournalEntry(int journalEntryID);
        Task<ProcessResult> ReverseJournalEntry(int journalEntryID);
    }
}