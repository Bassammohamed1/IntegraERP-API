using ApplicationLayer.Helpers;
using Microsoft.AspNetCore.Identity;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IUsersService
    {
        string? CurrentUserID { get; }
        Task<IdentityUser> GetByID(string userID);
        Task<IdentityUser> GetByName(string userName);
        IEnumerable<IdentityUser> GetAll();
        Task<string> GetAdmin();
        Task<string> GetDeliverer();
        Task<List<string>> GetWarehouseManagers();
        Task<bool> IsUserExist(string userID);
        Task<DatabaseOperationsResult> AddToRole(string userID, string roleName);
        Task<DatabaseOperationsResult> RemoveFromRole(string userID, string roleName);
    }
}
