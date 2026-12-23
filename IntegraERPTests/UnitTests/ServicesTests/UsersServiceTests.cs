
using ApplicationLayer.Services;
using DomainLayer.Statics;
using FakeItEasy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.Metrics;
using System.Diagnostics.Metrics;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class UsersServiceTests
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UsersService _service;

        public UsersServiceTests()
        {
            var services = new ServiceCollection();

            services.AddMetrics();

            var serviceProvider = services.BuildServiceProvider();

            _httpContextAccessor = A.Fake<IHttpContextAccessor>();

            var userStore = A.Fake<IUserStore<IdentityUser>>();
            var passwordHasher = A.Fake<IPasswordHasher<IdentityUser>>();
            var lookupNormalizer = A.Fake<ILookupNormalizer>();
            var userLogger = A.Fake<ILogger<UserManager<IdentityUser>>>();

            _userManager = A.Fake<UserManager<IdentityUser>>(options =>
            options.WithArgumentsForConstructor(() =>
             new UserManager<IdentityUser>(
             A.Fake<IUserStore<IdentityUser>>(),
             Options.Create(new IdentityOptions()),
             A.Fake<IPasswordHasher<IdentityUser>>(),
             Array.Empty<IUserValidator<IdentityUser>>(),
             Array.Empty<IPasswordValidator<IdentityUser>>(),
             A.Fake<ILookupNormalizer>(),
             new IdentityErrorDescriber(),
             serviceProvider,
             A.Fake<ILogger<UserManager<IdentityUser>>>()
         )));

            var roleStore = A.Fake<IRoleStore<IdentityRole>>();
            var roleLogger = A.Fake<ILogger<RoleManager<IdentityRole>>>();

            _roleManager = A.Fake<RoleManager<IdentityRole>>(options =>
                options.WithArgumentsForConstructor(() =>
                    new RoleManager<IdentityRole>(
                        roleStore,
                        Array.Empty<IRoleValidator<IdentityRole>>(),
                        lookupNormalizer,
                        new IdentityErrorDescriber(),
                        roleLogger)));

            _service = new UsersService(
                _httpContextAccessor,
                _userManager,
                _roleManager,
                A.Fake<ILogger<UsersService>>());
        }

        [Fact]
        public void CurrentUserID_ReturnsCurrentUserId()
        {
            var user = new ClaimsPrincipal(
                new ClaimsIdentity(new[]
                {
                    new System.Security.Claims.Claim(
                        System.Security.Claims.ClaimTypes.NameIdentifier,
                        "user-1")
                }));

            _httpContextAccessor.HttpContext =
                new DefaultHttpContext { User = user };

            Assert.Equal("user-1", _service.CurrentUserID);
        }

        [Fact]
        public void CurrentUserID_NoHttpContext_ReturnsNull()
        {
            _httpContextAccessor.HttpContext = null;

            Assert.Null(_service.CurrentUserID);
        }

        [Fact]
        public async Task GetByID_ReturnsUser()
        {
            var user = new IdentityUser { Id = "user-1" };

            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(user));

            var result = await _service.GetByID("user-1");

            Assert.Equal(user, result);
        }

        [Fact]
        public async Task GetByName_ReturnsUser()
        {
            var user = new IdentityUser { UserName = "Bassam" };

            A.CallTo(() => _userManager.FindByNameAsync("Bassam"))
                .Returns(Task.FromResult(user));

            var result = await _service.GetByName("Bassam");

            Assert.Equal(user, result);
        }

        [Fact]
        public void GetAll_ReturnsUsers()
        {
            var users = new List<IdentityUser>
            {
                new() { Id = "1" },
                new() { Id = "2" }
            };

            A.CallTo(() => _userManager.Users)
                .Returns(users.AsQueryable());

            var result = _service.GetAll();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAdmin_ReturnsAdminId()
        {
            var user = new IdentityUser { Id = "admin-1" };

            A.CallTo(() => _userManager.Users)
                .Returns(new[] { user }.AsQueryable());

            A.CallTo(() => _userManager.IsInRoleAsync(user, RolesNames.Admin))
                .Returns(true);

            var result = await _service.GetAdmin();

            Assert.Equal("admin-1", result);
        }

        [Fact]
        public async Task GetAdmin_NoAdmin_ReturnsEmptyString()
        {
            A.CallTo(() => _userManager.Users)
                .Returns(Array.Empty<IdentityUser>().AsQueryable());

            var result = await _service.GetAdmin();

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task GetDeliverer_ReturnsDelivererId()
        {
            var user = new IdentityUser { Id = "deliverer-1" };

            A.CallTo(() => _userManager.Users)
                .Returns(new[] { user }.AsQueryable());

            A.CallTo(() => _userManager.IsInRoleAsync(user, RolesNames.Deliverer))
                .Returns(true);

            var result = await _service.GetDeliverer();

            Assert.Equal("deliverer-1", result);
        }

        [Fact]
        public async Task GetWarehouseManagers_WhenWarehouseManagersIsNotExist_ReturnsEmptyStringList()
        {
            var user = new IdentityUser { Id = "manager-1" };

            A.CallTo(() => _userManager.Users)
                .Returns(new[] { user }.AsQueryable());

            A.CallTo(() => _userManager.IsInRoleAsync(
                    user, RolesNames.WarehouseManager))
                .Returns(false);

            var result = await _service.GetWarehouseManagers();

            Assert.Equal(new List<string>(), result);
        }

        [Fact]
        public async Task GetWarehouseManagers_WhenWarehouseManagersExist_ReturnsWarehouseManagersIDs()
        {
            var user = new IdentityUser { Id = "manager-1" };

            A.CallTo(() => _userManager.Users)
                .Returns(new[] { user }.AsQueryable());

            A.CallTo(() => _userManager.IsInRoleAsync(
                    user, RolesNames.WarehouseManager))
                .Returns(true);

            var result = await _service.GetWarehouseManagers();

            Assert.Equal("manager-1", result[0]);
        }

        [Fact]
        public async Task IsUserExist_UserExists_ReturnsTrue()
        {
            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(new IdentityUser { Id = "user-1" }));

            var result = await _service.IsUserExist("user-1");

            Assert.True(result);
        }

        [Fact]
        public async Task IsUserExist_UserDoesNotExist_ReturnsFalse()
        {
            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult<IdentityUser>(null!));

            var result = await _service.IsUserExist("user-1");

            Assert.False(result);
        }

        [Fact]
        public async Task AddToRole_UserDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult<IdentityUser>(null!));

            var result = await _service.AddToRole("user-1", "Admin");

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddToRole_RoleDoesNotExist_ReturnsFailure()
        {
            var user = new IdentityUser { Id = "user-1" };

            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(user));

            A.CallTo(() => _roleManager.FindByNameAsync("Admin"))
                .Returns(Task.FromResult<IdentityRole>(null!));

            var result = await _service.AddToRole("user-1", "Admin");

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task AddToRole_Success_ReturnsSuccess()
        {
            var user = new IdentityUser { Id = "user-1" };
            var role = new IdentityRole { Name = "Admin" };

            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(user));

            A.CallTo(() => _roleManager.FindByNameAsync("Admin"))
                .Returns(Task.FromResult(role));

            A.CallTo(() => _userManager.AddToRoleAsync(user, "Admin"))
                .Returns(IdentityResult.Success);

            var result = await _service.AddToRole("user-1", "Admin");

            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task RemoveFromRole_UserDoesNotExist_ReturnsFailure()
        {
            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult<IdentityUser>(null!));

            var result = await _service.RemoveFromRole("user-1", "Admin");

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task RemoveFromRole_RoleDoesNotExist_ReturnsFailure()
        {
            var user = new IdentityUser { Id = "user-1" };

            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(user));

            A.CallTo(() => _roleManager.FindByNameAsync("Admin"))
                .Returns(Task.FromResult<IdentityRole>(null!));

            var result = await _service.RemoveFromRole("user-1", "Admin");

            Assert.False(result.Succeeded);
        }

        [Fact]
        public async Task RemoveFromRole_Success_ReturnsSuccess()
        {
            var user = new IdentityUser { Id = "user-1" };
            var role = new IdentityRole { Name = "Admin" };

            A.CallTo(() => _userManager.FindByIdAsync("user-1"))
                .Returns(Task.FromResult(user));

            A.CallTo(() => _roleManager.FindByNameAsync("Admin"))
                .Returns(Task.FromResult(role));

            A.CallTo(() => _userManager.RemoveFromRoleAsync(user, "Admin"))
                .Returns(IdentityResult.Success);

            var result = await _service.RemoveFromRole("user-1", "Admin");

            Assert.True(result.Succeeded);
        }
    }
}
