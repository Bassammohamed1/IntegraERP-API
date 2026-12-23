using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class AccountsControllerTests
{
    private readonly IAccountsService _accountsService;
    private readonly AccountsController _controller;

    public AccountsControllerTests()
    {
        _accountsService = A.Fake<IAccountsService>();

        _controller = new AccountsController(
            _accountsService,
            A.Fake<ILogger<AccountsController>>());
    }

    [Fact]
    public async Task AccountBalance_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.AccountBalance(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _accountsService.AccountBalance(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task AccountBalance_Success_ReturnsOk()
    {
        var model = new { Balance = 1500.0 };

        A.CallTo(() => _accountsService.AccountBalance(1))
            .Returns(new ProcessResult
            {
                Succeeded = true,
                Model = model
            });

        var result = await _controller.AccountBalance(1);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(okResult.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(200, response.StatusCode);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task AccountBalance_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _accountsService.AccountBalance(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Account not found."
            });

        var result = await _controller.AccountBalance(1);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);

        Assert.False(response.Succeeded);
        Assert.Equal("Account not found.", response.Message);
    }

    [Fact]
    public async Task TrialBalance_ReturnsOk()
    {
        var model = new { TotalDebit = 1000.0, TotalCredit = 1000.0 };

        A.CallTo(() => _accountsService.TrialBalance())
            .Returns(new ProcessResult
            {
                Succeeded = true,
                Model = model
            });

        var result = await _controller.TrialBalance();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(okResult.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }
}