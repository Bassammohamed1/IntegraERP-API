using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Enums;
using DomainLayer.Models;
using DomainLayer.Statics;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class JournalEntriesService(IUnitOfWork unitOfWork, ILogger<JournalEntriesService> logger) : IJournalEntriesService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<JournalEntriesService> _logger = logger;

        public async Task<ProcessResult> CreateJournalEntry(int? salesInvoiceID, IEnumerable<CreateJournalEntryLineDTO> data)
        {
            _logger.LogInformation("CreateJournalEntry method running.");

            if (salesInvoiceID.HasValue)
            {
                var existingSalesInvoice = await _unitOfWork.SalesInvoices.Get(salesInvoiceID ?? 0);

                if (existingSalesInvoice is null)
                {
                    _logger.LogError($"Process failed because no sales invoice exist with id: {salesInvoiceID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No sales invoice exist with id: {salesInvoiceID}." };
                }
            }

            var journalEntry = new JournalEntry
            {
                EntryDate = DateTime.Now,
                Description = $"Creating a journal entry for accounts with id: {string.Join('-', data.Select(d => d.AccountID))} at {DateTime.Now}.",
                SalesInvoiceID = salesInvoiceID,
                JournalEntryStatus = JournalEntryStatus.Pending
            };

            var addedJournalEntry = await _unitOfWork.JournalEntries.Add(journalEntry);

            var resultOne = await _unitOfWork.Commit();

            if (addedJournalEntry is null || resultOne <= 0)
            {
                _logger.LogError($"Process failed because an error occurred while adding journal entry.");

                return new ProcessResult { Succeeded = false, Error = $"An error occurred while adding journal entry." };
            }

            foreach (var item in data)
            {
                var account = await _unitOfWork.Accounts.Get(item.AccountID);

                if (account is null)
                {
                    _unitOfWork.JournalEntries.Delete(addedJournalEntry);

                    await _unitOfWork.Commit();

                    _logger.LogError($"Process failed because no account exist with id: {item.AccountID}.");

                    return new ProcessResult { Succeeded = false, Error = $"No account exist with id: {item.AccountID}." };
                }

                var journalEntryLine = new JournalEntryLine
                {
                    Debit = item.Debit,
                    Credit = item.Credit,
                    AccountID = item.AccountID,
                    JournalEntryID = addedJournalEntry.ID,
                    Description = $"Creating a journal entry line for account id: {item.AccountID} at {DateTime.Now}."
                };

                var addedJournalEntryLine = await _unitOfWork.JournalEntryLines.Add(journalEntryLine);

                if (addedJournalEntryLine is null)
                {
                    _logger.LogError($"Process failed because no error occurred while adding journal entry line.");

                    return new ProcessResult { Succeeded = false, Error = $"No error occurred while adding journal entry line." };
                }
            }

            var resultTwo = await _unitOfWork.Commit();

            if (resultTwo <= 0)
            {
                _logger.LogError($"Process failed because an error occurred while saving the operations in db.");

                return new ProcessResult { Succeeded = false, Error = $"An error occurred while saving the operations in db." };
            }

            return new ProcessResult
            {
                Succeeded = true,
                Model = new
                {
                    ID = addedJournalEntry.ID,
                    EntryDate = addedJournalEntry.EntryDate,
                    Description = addedJournalEntry.Description,
                    SalesInvoiceID = addedJournalEntry.SalesInvoiceID,
                    JournalEntryStatus = addedJournalEntry.JournalEntryStatus.ToString(),
                    JournalEntryLines = data.Select(d => new
                    {
                        Debit = d.Debit,
                        Credit = d.Credit,
                        AccountID = d.AccountID,
                    })
                }
            };
        }

        public async Task<ProcessResult> PostJournalEntry(int journalEntryID)
        {
            _logger.LogInformation("PostJournalEntry method running.");

            bool flag = true;
            string error = "";

            var existingJournalEntry = await _unitOfWork.JournalEntries.Get(journalEntryID, nameof(Dependencies.JournalEntryLines));

            if (existingJournalEntry is null)
            {
                _logger.LogError($"Process failed because no journal entry exist with id: {journalEntryID}");

                return new ProcessResult() { Succeeded = false, Error = $"No journal entry exist with id: {journalEntryID}" };
            }

            if (existingJournalEntry.JournalEntryLines.Count < 2)
            {
                flag = false;
                error = "Journal entry should have at least two lines.";
            }

            if (existingJournalEntry.JournalEntryLines.Sum(jel => jel.Debit) != existingJournalEntry.JournalEntryLines.Sum(jel => jel.Credit))
            {
                flag = false;
                error = $"Debit and credit balance aren't equal for journal entry with id: {journalEntryID}.";
            }

            var journalEntryLinesWithDistinctAndOrder = existingJournalEntry.JournalEntryLines.DistinctBy(jel => jel.AccountID).OrderBy(jel => jel.AccountID);
            var journalEntryLinesWithOrder = existingJournalEntry.JournalEntryLines.OrderBy(jel => jel.AccountID);

            if (journalEntryLinesWithDistinctAndOrder.Count() != journalEntryLinesWithOrder.Count())
            {
                flag = false;
                error = "Account IDs can't be unequal.";
            }

            foreach (var journalEntryLine in existingJournalEntry.JournalEntryLines)
            {
                if (journalEntryLine.Debit != 0 && journalEntryLine.Credit != 0)
                {
                    flag = false;
                    error = "Debit and credit balance must one of them equal zero.";
                }
            }

            if (!flag)
            {
                _logger.LogError($"Process failed because {error}.");

                return new ProcessResult { Succeeded = flag, Error = error };
            }

            existingJournalEntry.JournalEntryStatus = JournalEntryStatus.Posted;

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult() { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error while saving the operaions in db.");

                return new ProcessResult() { Succeeded = false, Error = "An error while saving the operaions in db." };
            }
        }

        public async Task<ProcessResult> ReverseJournalEntry(int journalEntryID)
        {
            _logger.LogInformation("ReverseJournalEntry method running.");

            var existingJournalEntry = await _unitOfWork.JournalEntries.Get(journalEntryID, nameof(Dependencies.JournalEntryLines));

            if (existingJournalEntry is null)
            {
                _logger.LogError($"Process failed because no journal entry exist with id: {journalEntryID}.");

                return new ProcessResult() { Succeeded = false, Error = $"No journal entry exist with id: {journalEntryID}." };
            }

            if (existingJournalEntry.JournalEntryStatus == JournalEntryStatus.Pending || existingJournalEntry.JournalEntryStatus == JournalEntryStatus.Reversed)
            {
                _logger.LogError($"Process failed because journal entry with id: {journalEntryID} is {existingJournalEntry.JournalEntryStatus.ToString()}");

                return new ProcessResult() { Succeeded = false, Error = $"Journal entry with id: {journalEntryID} is {existingJournalEntry.JournalEntryStatus.ToString()}." };
            }

            foreach (var journalEntryLine in existingJournalEntry.JournalEntryLines.ToList())
            {
                var reversedJournalEntryLine = new JournalEntryLine
                {
                    JournalEntryID = existingJournalEntry.ID,
                    Description = $"Creating a journal entry line for account id: {journalEntryLine.AccountID} at {DateTime.Now}.",
                    AccountID = journalEntryLine.AccountID,
                    Credit = journalEntryLine.Debit,
                    Debit = journalEntryLine.Credit
                };

                var addedReversedJournalEntryLine = await _unitOfWork.JournalEntryLines.Add(reversedJournalEntryLine);

                if (addedReversedJournalEntryLine is null)
                {
                    _logger.LogError("Process failed because an error occurred while adding reversed journal entry line.");

                    return new ProcessResult() { Succeeded = false, Error = "An error occurred while adding reversed journal entry line." };
                }
            }

            existingJournalEntry.JournalEntryStatus = JournalEntryStatus.Reversed;

            var result = await _unitOfWork.Commit();

            if (result > 0)
                return new ProcessResult() { Succeeded = true };
            else
            {
                _logger.LogError("Process failed because an error occurred while saving the operaions in db.");

                return new ProcessResult() { Succeeded = false, Error = "An error occurred while saving the operaions in db." };
            }
        }
    }
}