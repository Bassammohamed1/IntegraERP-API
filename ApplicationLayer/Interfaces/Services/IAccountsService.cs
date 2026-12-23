using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IAccountsService
    {
        Task<Account> GetByID(int id);
        Task<Account> GetByName(string name);
        Task<IEnumerable<Account>> GetAll(int pageNumber, int pageSize);
        Task<DatabaseOperationsResult> AddAccount(CreateAccountDTO data);
        Task<DatabaseOperationsResult> AddAccounts(List<CreateAccountDTO> data);
        Task<DatabaseOperationsResult> UpdateAccount(int id, CreateAccountDTO data);
        Task<DatabaseOperationsResult> DeleteAccount(int id);
        Task<ProcessResult> AccountBalance(int accountID);
        Task<ProcessResult> TrialBalance();
    }
}
