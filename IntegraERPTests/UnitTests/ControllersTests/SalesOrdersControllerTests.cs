using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class SalesOrdersControllerTests
{
    private readonly ISalesOrdersService _service;
    private readonly SalesOrdersController _controller;

    public SalesOrdersControllerTests()
    {
        _service = A.Fake<ISalesOrdersService>();

        _controller = new SalesOrdersController(
            _service,
            A.Fake<ILogger<SalesOrdersController>>());
    }

    [Fact]
    public async Task CreateSalesOrder_Success_ReturnsOk()
    {
        var dto = new CreateSalesOrderDTO
        {
            ProductID = 1,
            Quantity = 5
        };

        var model = new object();

        A.CallTo(() => _service.CreateSalesOrder(dto))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CreateSalesOrder(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreateSalesOrder_ServiceFails_ReturnsBadRequest()
    {
        var dto = new CreateSalesOrderDTO { ProductID = 1, Quantity = 5 };

        A.CallTo(() => _service.CreateSalesOrder(dto))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create sales order."
            });

        var result = await _controller.CreateSalesOrder(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);

        Assert.False(response.Succeeded);
    }

    [Fact]
    public async Task CreateSalesOrder_InvalidModelState_ReturnsBadRequest()
    {
        _controller.ModelState.AddModelError("ProductID", "Invalid product.");

        var dto = new CreateSalesOrderDTO { ProductID = 1, Quantity = 5 };

        var result = await _controller.CreateSalesOrder(dto);

        Assert.IsType<BadRequestResult>(result);

        A.CallTo(() => _service.CreateSalesOrder(A<CreateSalesOrderDTO>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ConfirmSalesOrder_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.ConfirmSalesOrder(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.ConfirmSalesOrder(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ConfirmSalesOrder_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ConfirmSalesOrder(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ConfirmSalesOrder(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ConfirmSalesOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ConfirmSalesOrder(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot confirm order."
            });

        var result = await _controller.ConfirmSalesOrder(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CancelSalesOrder_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.CancelSalesOrder(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CancelSalesOrder(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CancelSalesOrder_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CancelSalesOrder(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CancelSalesOrder(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CancelSalesOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CancelSalesOrder(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot cancel order."
            });

        var result = await _controller.CancelSalesOrder(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetSalesOrderDetails_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.GetSalesOrderDetails(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.GetSalesOrderDetails(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task GetSalesOrderDetails_Success_ReturnsOk()
    {
        var model = new SalesOrderDetailsDTO();

        A.CallTo(() => _service.GetSalesOrderDetails(1))
            .Returns(model);

        var result = await _controller.GetSalesOrderDetails(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task GetSalesOrderDetails_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.GetSalesOrderDetails(1))
            .Returns(Task.FromResult<SalesOrderDetailsDTO>(null));

        var result = await _controller.GetSalesOrderDetails(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}