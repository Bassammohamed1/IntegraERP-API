using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class StocksControllerTests
{
    private readonly IStocksService _service;
    private readonly StocksController _controller;

    public StocksControllerTests()
    {
        _service = A.Fake<IStocksService>();
        _controller = new StocksController(
            _service,
            A.Fake<ILogger<StocksController>>());
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 0)]
    [InlineData(-1, 5)]
    public async Task ReserveStock_InvalidInput_ReturnsBadRequest(int productID, int quantity)
    {
        var result = await _controller.ReserveStock(productID, quantity);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.ReserveStock(A<int>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ReserveStock_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ReserveStock(1, 5))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ReserveStock(1, 5);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ReserveStock_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ReserveStock(1, 5))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Insufficient stock."
            });

        var result = await _controller.ReserveStock(1, 5);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task ReleaseReservedStock_InvalidInput_ReturnsBadRequest()
    {
        var result = await _controller.ReleaseReservedStock(0, 5);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.ReleaseReservedStock(A<int>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ReleaseReservedStock_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ReleaseReservedStock(1, 5))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ReleaseReservedStock(1, 5);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ReleaseReservedStock_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ReleaseReservedStock(1, 5))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to release reserved stock."
            });

        var result = await _controller.ReleaseReservedStock(1, 5);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AdjustProductStock_InvalidInput_ReturnsBadRequest()
    {
        var result = await _controller.AdjustProductStock(0, 5, true, "Adjustment");

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.AdjustProductStock(
            A<int>._, A<int>._, A<bool>._, A<string>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task AdjustProductStock_Success_ReturnsOk()
    {
        A.CallTo(() => _service.AdjustProductStock(1, 5, true, "Adjustment"))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.AdjustProductStock(1, 5, true, "Adjustment");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task AdjustProductStock_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.AdjustProductStock(1, 5, true, "Adjustment"))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to adjust product stock."
            });

        var result = await _controller.AdjustProductStock(1, 5, true, "Adjustment");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task AdjustRawMaterialStock_InvalidInput_ReturnsBadRequest()
    {
        var result = await _controller.AdjustRawMaterialStock(0, 5, true, "Adjustment");

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.AdjustRawMaterialStock(
            A<int>._, A<int>._, A<bool>._, A<string>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task AdjustRawMaterialStock_Success_ReturnsOk()
    {
        A.CallTo(() => _service.AdjustRawMaterialStock(1, 5, true, "Adjustment"))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.AdjustRawMaterialStock(1, 5, true, "Adjustment");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task AdjustRawMaterialStock_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.AdjustRawMaterialStock(1, 5, true, "Adjustment"))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to adjust raw material stock."
            });

        var result = await _controller.AdjustRawMaterialStock(1, 5, true, "Adjustment");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CheckMaterialAvailability_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.CheckMaterialAvailability(id);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CheckMaterialAvailability(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CheckMaterialAvailability_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CheckMaterialAvailability(1))
            .Returns(new ProcessResult { Succeeded = true, Model = true });

        var result = await _controller.CheckMaterialAvailability(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CheckMaterialAvailability_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CheckMaterialAvailability(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Materials are unavailable."
            });

        var result = await _controller.CheckMaterialAvailability(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetProductStock_Success_ReturnsOk()
    {
        A.CallTo(() => _service.GetProductStock(1))
            .Returns(new StockDetailsDTO { });

        var result = await _controller.GetProductStock(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetRawMaterialStock_CallsCorrectServiceMethod()
    {
        A.CallTo(() => _service.GetRawMaterialStock(1))
            .Returns(new StockDetailsDTO { });

        var result = await _controller.GetRawMaterialStock(1);

        Assert.IsType<OkObjectResult>(result);

        A.CallTo(() => _service.GetRawMaterialStock(1))
            .MustHaveHappenedOnceExactly();

        A.CallTo(() => _service.GetProductStock(1))
            .MustNotHaveHappened();
    }
}