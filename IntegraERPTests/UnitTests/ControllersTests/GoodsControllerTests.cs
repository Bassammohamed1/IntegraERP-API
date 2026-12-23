using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class GoodsControllerTests
{
    private readonly IGoodsService _service;
    private readonly GoodsController _controller;

    public GoodsControllerTests()
    {
        _service = A.Fake<IGoodsService>();

        _controller = new GoodsController(
            _service,
            A.Fake<ILogger<GoodsController>>());
    }

    [Theory]
    [InlineData(0, 1, 5)]
    [InlineData(1, 0, 5)]
    [InlineData(1, 1, 0)]
    [InlineData(-1, 1, 5)]
    public async Task ReceiveGoods_InvalidInput_ReturnsBadRequest(
        int purchaseOrderID, int rawMaterialID, int quantity)
    {
        var result = await _controller.ReceiveGoods(
            purchaseOrderID, rawMaterialID, quantity);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.ReceiveGoods(
            A<int>._, A<int>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ReceiveGoods_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ReceiveGoods(1, 2, 10))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ReceiveGoods(1, 2, 10);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
    }

    [Fact]
    public async Task ReceiveGoods_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ReceiveGoods(1, 2, 10))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to receive goods."
            });

        var result = await _controller.ReceiveGoods(1, 2, 10);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}