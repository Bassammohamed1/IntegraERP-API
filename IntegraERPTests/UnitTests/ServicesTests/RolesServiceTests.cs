
using ApplicationLayer.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ServicesTests
{
    public class RolesServiceTests
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly RolesService _service;

        public RolesServiceTests()
        {
            var roleStore = A.Fake<IRoleStore<IdentityRole>>();
            var lookupNormalizer = A.Fake<ILookupNormalizer>();

            _roleManager = A.Fake<RoleManager<IdentityRole>>(options =>
                options.WithArgumentsForConstructor(() =>
                    new RoleManager<IdentityRole>(
                        roleStore,
                        Array.Empty<IRoleValidator<IdentityRole>>(),
                        lookupNormalizer,
                        new IdentityErrorDescriber(),
                        A.Fake<ILogger<RoleManager<IdentityRole>>>())));

            _service = new RolesService(
                null!,
                _roleManager,
                A.Fake<ILogger<RolesService>>());
        }

        [Fact]
        public async Task CreateRole_Success_ReturnsSuccess()
        {
            A.CallTo(() => _roleManager.CreateAsync(
                    A<IdentityRole>.That.Matches(r => r.Name == "Admin")))
                .Returns(IdentityResult.Success);

            var result = await _service.CreateRole("Admin");

            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task CreateRole_Fails_ReturnsFailure()
        {
            var identityResult = IdentityResult.Failed(
                new IdentityError { Description = "Role creation failed." });

            A.CallTo(() => _roleManager.CreateAsync(
                    A<IdentityRole>.That.Matches(r => r.Name == "Admin")))
                .Returns(identityResult);

            var result = await _service.CreateRole("Admin");

            Assert.False(result.Succeeded);
            Assert.Contains("Role creation failed.", result.Error);
        }

        [Fact]
        public void GetRoles_ReturnsRoles()
        {
            var roles = new List<IdentityRole>
            {
                new() { Id = "1", Name = "Admin" },
                new() { Id = "2", Name = "WarehouseManager" }
            };

            A.CallTo(() => _roleManager.Roles)
                .Returns(roles.AsQueryable());

            var result = _service.GetRoles();

            Assert.Equal(2, result.Count());
            Assert.Contains(result, r => r.Name == "Admin");
            Assert.Contains(result, r => r.Name == "WarehouseManager");
        }
    }
}
