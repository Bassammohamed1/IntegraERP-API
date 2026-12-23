using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class DeliveriesControllerTests
{
    private readonly IDeliveriesService _service;
    private readonly DeliveriesController _controller;

    public DeliveriesControllerTests()
    {
        _service = A.Fake<IDeliveriesService>();
        _controller = new DeliveriesController(
            _service,
            A.Fake<ILogger<DeliveriesController>>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateDelivery_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.CreateDelivery(id);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CreateDelivery(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateDelivery_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CreateDelivery(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CreateDelivery(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CreateDelivery_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CreateDelivery(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create delivery."
            });

        var result = await _controller.CreateDelivery(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task ShipDelivery_InvalidSalesOrderID_ReturnsBadRequest()
    {
        var dto = new ShippingDeliveryDTO { SalesOrderID = 0 };

        var result = await _controller.ShipDelivery(dto);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.ShipDelivery(A<ShippingDeliveryDTO>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ShipDelivery_Success_ReturnsOk()
    {
        var dto = new ShippingDeliveryDTO
        {
            SalesOrderID = 1,
            ShippingOrderItems = new List<ShippingOrderItemDTO>
            {
                new() { ProductID = 1, Quantity = 5 }
            }
        };

        A.CallTo(() => _service.ShipDelivery(dto))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ShipDelivery(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ShipDelivery_ServiceFails_ReturnsBadRequest()
    {
        var dto = new ShippingDeliveryDTO
        {
            SalesOrderID = 1,
            ShippingOrderItems = new List<ShippingOrderItemDTO>
            {
                new() { ProductID = 1, Quantity = 5 }
            }
        };

        A.CallTo(() => _service.ShipDelivery(dto))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to ship delivery."
            });

        var result = await _controller.ShipDelivery(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CompleteSalesOrderDelivery_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.CompleteSalesOrderDelivery(id);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CompleteSalesOrderDelivery(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CompleteSalesOrderDelivery_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CompleteSalesOrderDelivery(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CompleteSalesOrderDelivery(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CompleteSalesOrderDelivery_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CompleteSalesOrderDelivery(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to complete delivery."
            });

        var result = await _controller.CompleteSalesOrderDelivery(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}