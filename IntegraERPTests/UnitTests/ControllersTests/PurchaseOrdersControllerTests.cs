using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class PurchaseOrdersControllerTests
{
    private readonly IPurchaseOrdersService _service;
    private readonly PurchaseOrdersController _controller;

    public PurchaseOrdersControllerTests()
    {
        _service = A.Fake<IPurchaseOrdersService>();

        _controller = new PurchaseOrdersController(
            _service,
            A.Fake<ILogger<PurchaseOrdersController>>());
    }

    [Fact]
    public async Task CreatePurchaseOrder_Success_ReturnsOk()
    {
        var dto = new CreatePurchaseOrderDTO
        {
            SupplierID = 1,
            RawMaterialID = 1,
            Quantity = 10
        };

        var model = new object();

        A.CallTo(() => _service.CreatePurchaseOrder(dto))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CreatePurchaseOrder(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreatePurchaseOrder_ServiceFails_ReturnsBadRequest()
    {
        var dto = new CreatePurchaseOrderDTO
        {
            SupplierID = 1,
            RawMaterialID = 1,
            Quantity = 10
        };

        A.CallTo(() => _service.CreatePurchaseOrder(dto))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create purchase order."
            });

        var result = await _controller.CreatePurchaseOrder(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreatePurchaseOrder_InvalidModelState_ReturnsBadRequest()
    {
        _controller.ModelState.AddModelError("Quantity", "Invalid quantity.");

        var dto = new CreatePurchaseOrderDTO
        {
            SupplierID = 1,
            RawMaterialID = 1,
            Quantity = 10
        };

        var result = await _controller.CreatePurchaseOrder(dto);

        Assert.IsType<BadRequestResult>(result);

        A.CallTo(() => _service.CreatePurchaseOrder(A<CreatePurchaseOrderDTO>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ApprovePurchaseOrder_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.ApprovePurchaseOrder(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.ApprovePurchaseOrder(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ApprovePurchaseOrder_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ApprovePurchaseOrder(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ApprovePurchaseOrder(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ApprovePurchaseOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ApprovePurchaseOrder(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot approve purchase order."
            });

        var result = await _controller.ApprovePurchaseOrder(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CancelPurchaseOrder_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.CancelPurchaseOrder(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CancelPurchaseOrder(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CancelPurchaseOrder_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CancelPurchaseOrder(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CancelPurchaseOrder(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CancelPurchaseOrder_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CancelPurchaseOrder(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot cancel purchase order."
            });

        var result = await _controller.CancelPurchaseOrder(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetPurchaseOrderDetails_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.GetPurchaseOrderDetails(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.GetPurchaseOrderDetails(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task GetPurchaseOrderDetails_Success_ReturnsOk()
    {
        var model = new PurchaseOrderDetailsDTO();

        A.CallTo(() => _service.GetPurchaseOrderDetails(1))
            .Returns(Task.FromResult(model));

        var result = await _controller.GetPurchaseOrderDetails(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task GetPurchaseOrderDetails_NotFound_ReturnsNotFound()
    {
        A.CallTo(() => _service.GetPurchaseOrderDetails(1))
            .Returns(Task.FromResult<PurchaseOrderDetailsDTO>(null));

        var result = await _controller.GetPurchaseOrderDetails(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}