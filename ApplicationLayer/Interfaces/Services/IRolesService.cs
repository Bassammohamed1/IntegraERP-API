using ApplicationLayer.Helpers;
using Microsoft.AspNetCore.Identity;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IRolesService
    {
        Task<DatabaseOperationsResult> CreateRole(string roleName);
        IEnumerable<IdentityRole> GetRoles();
    }
}
