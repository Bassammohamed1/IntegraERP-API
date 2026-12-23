using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Statics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace ApplicationLayer.Services
{
    public class UsersService(IHttpContextAccessor httpContextAccessor, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<UsersService> logger) : IUsersService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        private readonly ILogger<UsersService> _logger = logger;

        public string? CurrentUserID => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public async Task<IdentityUser> GetByID(string userID)
        {
            return await _userManager.FindByIdAsync(userID);
        }

        public async Task<IdentityUser> GetByName(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public IEnumerable<IdentityUser> GetAll()
        {
            return _userManager.Users.ToList();
        }

        public async Task<string> GetAdmin()
        {
            foreach (var user in _userManager.Users.ToList())
            {
                if (await _userManager.IsInRoleAsync(user, RolesNames.Admin))
                    return user.Id;
            }

            return string.Empty;
        }

        public async Task<string> GetDeliverer()
        {
            foreach (var user in _userManager.Users.ToList())
            {
                if (await _userManager.IsInRoleAsync(user, RolesNames.Deliverer))
                    return user.Id;
            }

            return string.Empty;
        }

        public async Task<List<string>> GetWarehouseManagers()
        {
            var warehouseManagerIDs = new List<string>();

            foreach (var user in _userManager.Users.ToList())
            {
                if (await _userManager.IsInRoleAsync(user, RolesNames.WarehouseManager))
                    warehouseManagerIDs.Add(user.Id);
            }

            return warehouseManagerIDs;
        }

        public async Task<bool> IsUserExist(string userID)
        {
            return await _userManager.FindByIdAsync(userID) != null;
        }

        public async Task<DatabaseOperationsResult> AddToRole(string userID, string roleName)
        {
            _logger.LogInformation("AddToRole method running.");

            var user = await _userManager.FindByIdAsync(userID);

            if (user is null)
            {
                _logger.LogError($"Process failed because no user exist with id: {userID}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = $"No user exist with id: {userID}." };
            }

            var role = await _roleManager.FindByNameAsync(roleName);

            if (role is null)
            {
                _logger.LogError($"Process failed because no role exist with name: {roleName}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = $"No role exist with name: {roleName}." };
            }

            var result = await _userManager.AddToRoleAsync(user, role.Name);

            if
                (result.Succeeded) return new DatabaseOperationsResult { Succeeded = true };
            else
            {
                _logger.LogError($"Process failed because{string.Join('-', result.Errors)}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = string.Join('-', result.Errors) };
            }
        }

        public async Task<DatabaseOperationsResult> RemoveFromRole(string userID, string roleName)
        {
            _logger.LogInformation("CreateDelivery method running.");

            var user = await _userManager.FindByIdAsync(userID);

            if (user is null)
            {
                _logger.LogError($"Process failed because no user exist with id: {userID}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = $"No user exist with id: {userID}." };
            }

            var role = await _roleManager.FindByNameAsync(roleName);

            if (role is null)
            {
                _logger.LogError($"Process failed because no role exist with name: {roleName}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = $"No role exist with name: {roleName}." };
            }

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);

            if (result.Succeeded) return new DatabaseOperationsResult { Succeeded = true };
            else
            {
                _logger.LogError($"Process failed because{string.Join('-', result.Errors)}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = string.Join('-', result.Errors) };
            }
        }
    }
}
