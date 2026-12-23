using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class ProductionOrdersControllerTests
{
    private readonly IProductionOrdersService _service;
    private readonly ProductionOrdersController _controller;

    public ProductionOrdersControllerTests()
    {
        _service = A.Fake<IProductionOrdersService>();

        _controller = new ProductionOrdersController(
            _service,
            A.Fake<ILogger<ProductionOrdersController>>());
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 0)]
    [InlineData(-1, 5)]
    public async Task CreateProductionOrder_InvalidInput_ReturnsBadRequest(
        int productID, int quantity)
    {
        var result = await _controller.CreateProductionOrder(productID, quantity);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CreateProductionOrder(A<int>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateProductionOrder_Success_ReturnsOk()
    {
        var model = new object();

        A.CallTo(() => _service.CreateProductionOrder(1, 5))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CreateProductionOrder(1, 5);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreateProductionOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CreateProductionOrder(1, 5))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create production order."
            });

        var result = await _controller.CreateProductionOrder(1, 5);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task StartProduction_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.StartProduction(id);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.StartProduction(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task StartProduction_Success_ReturnsOk()
    {
        A.CallTo(() => _service.StartProduction(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.StartProduction(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task StartProduction_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.StartProduction(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot start production."
            });

        var result = await _controller.StartProduction(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CompleteProduction_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.CompleteProduction(id);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CompleteProduction(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CompleteProduction_Success_ReturnsOk()
    {
        var model = new object();

        A.CallTo(() => _service.CompleteProduction(1))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CompleteProduction(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CompleteProduction_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CompleteProduction(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot complete production."
            });

        var result = await _controller.CompleteProduction(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CancelProductionOrder_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.CancelProductionOrder(id);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CancelProductionOrder(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CancelProductionOrder_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CancelProductionOrder(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CancelProductionOrder(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CancelProductionOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CancelProductionOrder(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot cancel production order."
            });

        var result = await _controller.CancelProductionOrder(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}