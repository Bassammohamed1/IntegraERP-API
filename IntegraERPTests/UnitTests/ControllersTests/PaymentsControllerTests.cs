using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class PaymentsControllerTests
{
    private readonly IPaymentsService _service;
    private readonly PaymentsController _controller;

    public PaymentsControllerTests()
    {
        _service = A.Fake<IPaymentsService>();
        _controller = new PaymentsController(
            _service,
            A.Fake<ILogger<PaymentsController>>());
    }

    [Fact]
    public async Task RecordPayment_InvalidSupplierID_ReturnsBadRequest()
    {
        var dto = new CreatePaymentDTO
        {
            IsPurchaseTransfer = true,
            SupplierID = 0
        };

        var result = await _controller.RecordPayment(dto);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.RecordPayment(A<CreatePaymentDTO>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task RecordPayment_Success_ReturnsOk()
    {
        var dto = new CreatePaymentDTO
        {
            IsPurchaseTransfer = true,
            SupplierID = 1
        };

        A.CallTo(() => _service.RecordPayment(dto))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.RecordPayment(dto);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
    }

    [Fact]
    public async Task RecordPayment_ServiceFails_ReturnsBadRequest()
    {
        var dto = new CreatePaymentDTO
        {
            IsPurchaseTransfer = true,
            SupplierID = 1
        };

        A.CallTo(() => _service.RecordPayment(dto))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to record payment."
            });

        var result = await _controller.RecordPayment(dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task RecordPayment_InvalidModelState_ReturnsBadRequest()
    {
        _controller.ModelState.AddModelError("Amount", "Invalid amount.");

        var dto = new CreatePaymentDTO
        {
            IsPurchaseTransfer = true,
            SupplierID = 1
        };

        A.CallTo(() => _service.RecordPayment(A<CreatePaymentDTO>._))
            .MustNotHaveHappened();

        var result = await _controller.RecordPayment(dto);

        Assert.IsType<BadRequestResult>(result);
    }
}