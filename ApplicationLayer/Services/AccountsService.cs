using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class AccountsService(IUnitOfWork unitOfWork, ILogger<AccountsService> logger) : IAccountsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<AccountsService> _logger = logger;

        public async Task<Account> GetByID(int id)
        {
            return await _unitOfWork.Accounts.Get(id);
        }

        public async Task<Account> GetByName(string name)
        {
            return await _unitOfWork.Accounts.GetByPredicate(x => x.Name == name);
        }

        public async Task<IEnumerable<Account>> GetAll(int pageNumber, int pageSize)
        {
            return await _unitOfWork.Accounts.GetAll(pageNumber, pageSize, new List<Filter>(), null, null);
        }

        public async Task<DatabaseOperationsResult> AddAccount(CreateAccountDTO data)
        {
            var account = new Account
            {
                Name = data.Name,
                Code = data.Code,
                IsActive = data.IsActive,
                Type = data.Type
            };

            var addedAccount = await _unitOfWork.Accounts.Add(account);

            var result = await _unitOfWork.Commit();

            return addedAccount is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedAccount } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding account." };
        }

        public async Task<DatabaseOperationsResult> AddAccounts(List<CreateAccountDTO> data)
        {
            var entityList = new List<Account>();

            foreach (var item in data)
            {
                var account = new Account
                {
                    Name = item.Name,
                    Code = item.Code,
                    IsActive = item.IsActive,
                    Type = item.Type
                };

                entityList.Add(account);
            }

            var addedAccounts = await _unitOfWork.Accounts.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedAccounts is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedAccounts } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding accounts." };
        }

        public async Task<DatabaseOperationsResult> UpdateAccount(int id, CreateAccountDTO data)
        {
            var account = new Account
            {
                ID = id,
                Name = data.Name,
                Code = data.Code,
                IsActive = data.IsActive,
                Type = data.Type
            };

            var updatedAccount = _unitOfWork.Accounts.Update(account);

            var result = await _unitOfWork.Commit();

            return updatedAccount is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedAccount } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating account." };
        }

        public async Task<DatabaseOperationsResult> DeleteAccount(int id)
        {
            var existingAccount = await _unitOfWork.Accounts.Get(id);

            if (existingAccount is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No account exist with id: {id}." };

            var deletedAccount = _unitOfWork.Accounts.Delete(existingAccount);

            var result = await _unitOfWork.Commit();

            return deletedAccount is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedAccount } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting account." };
        }

        public async Task<ProcessResult> AccountBalance(int accountID)
        {
            _logger.LogInformation("AccountBalance method running.");

            var existingAccount = await _unitOfWork.Accounts.Get(accountID);

            if (existingAccount is null)
            {
                _logger.LogError($"Process failed because No account exist with id: {accountID}.");

                return new ProcessResult { Succeeded = false, Error = $"No account exist with id: {accountID}." };
            }

            var accountJournalEntryLines = await _unitOfWork.JournalEntryLines.GetAllByPredicate(jel => jel.AccountID == accountID);

            if (accountJournalEntryLines.Any())
            {
                var totalDebit = accountJournalEntryLines.Sum(a => a.Debit);
                var totalCredit = accountJournalEntryLines.Sum(a => a.Credit);

                if (AccountsTypes.SetOne.Any(a => a == existingAccount.Type))
                    return new ProcessResult() { Succeeded = true, Model = new { AccountBalance = totalDebit - totalCredit } };
                else
                    return new ProcessResult() { Succeeded = true, Model = new { AccountBalance = totalCredit - totalDebit } };
            }

            return new ProcessResult() { Succeeded = true, Model = new { AccountBalance = 0 } };
        }

        public async Task<ProcessResult> TrialBalance()
        {
            _logger.LogInformation("TrialBalance method running.");

            var journalEntryLines = await _unitOfWork.JournalEntryLines.GetAll();

            var totalDebit = journalEntryLines.Sum(a => a.Debit);
            var totalCredit = journalEntryLines.Sum(a => a.Credit);

            return new ProcessResult
            {
                Succeeded = true,
                Model = new
                {
                    TotalDebit = totalDebit,
                    TotalCredit = totalCredit
                }
            };
        }
    }
}