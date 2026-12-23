using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ApplicationLayer.Services
{
    public class RolesService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<RolesService> logger) : IRolesService
    {
        private readonly UserManager<IdentityUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole> _roleManager = roleManager;
        private readonly ILogger<RolesService> _logger = logger;

        public async Task<DatabaseOperationsResult> CreateRole(string roleName)
        {
            _logger.LogInformation("CreateRole method running.");

            var result = await _roleManager.CreateAsync(new IdentityRole { Name = roleName });

            if (result.Succeeded)
                return new DatabaseOperationsResult { Succeeded = true };
            else
            {
                _logger.LogError($"Process failed because {string.Join('-', result.Errors)}.");

                return new DatabaseOperationsResult { Succeeded = false, Error = result.Errors?.FirstOrDefault()?.Description };
            }
        }

        public IEnumerable<IdentityRole> GetRoles()
        {
            return _roleManager.Roles.ToList();
        }
    }
}
