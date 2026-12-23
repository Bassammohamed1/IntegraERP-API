using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class SalesInvoicesControllerTests
{
    private readonly ISalesInvoicesService _service;
    private readonly SalesInvoicesController _controller;

    public SalesInvoicesControllerTests()
    {
        _service = A.Fake<ISalesInvoicesService>();
        _controller = new SalesInvoicesController(
            _service,
            A.Fake<ILogger<SalesInvoicesController>>());
    }

    [Fact]
    public async Task CreateSalesInvoice_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.CreateSalesInvoice(0);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CreateSalesInvoice(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateSalesInvoice_Success_ReturnsOk()
    {
        var model = new object();

        A.CallTo(() => _service.CreateSalesInvoice(1))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CreateSalesInvoice(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreateSalesInvoice_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CreateSalesInvoice(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create invoice."
            });

        var result = await _controller.CreateSalesInvoice(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CancelInvoice_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.CancelInvoice(0);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CancelInvoice(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CancelInvoice_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CancelInvoice(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.CancelInvoice(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CancelInvoice_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CancelInvoice(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to cancel invoice."
            });

        var result = await _controller.CancelInvoice(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CheckInvoiceDueDate_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.CheckInvoiceDueDate(0);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CheckInvoiceDueDate(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CheckInvoiceDueDate_Success_ReturnsOk()
    {
        A.CallTo(() => _service.CheckInvoiceDueDate(1))
            .Returns(new ProcessResult { Succeeded = true, Model = true });

        var result = await _controller.CheckInvoiceDueDate(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CheckInvoiceDueDate_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CheckInvoiceDueDate(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to check due date."
            });

        var result = await _controller.CheckInvoiceDueDate(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetInvoiceBalance_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.GetInvoiceBalance(0);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.GetInvoiceBalance(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task GetInvoiceBalance_Success_ReturnsOk()
    {
        A.CallTo(() => _service.GetInvoiceBalance(1))
            .Returns(new ProcessResult { Succeeded = true, Model = 500.0 });

        var result = await _controller.GetInvoiceBalance(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetInvoiceBalance_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.GetInvoiceBalance(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Invoice not found."
            });

        var result = await _controller.GetInvoiceBalance(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetCustomerOutstandingBalance_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.GetCustomerOutstandingBalance("");

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.GetCustomerOutstandingBalance(A<string>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task GetCustomerOutstandingBalance_Success_ReturnsOk()
    {
        A.CallTo(() => _service.GetCustomerOutstandingBalance("customer-1"))
            .Returns(new ProcessResult { Succeeded = true, Model = 1000.0 });

        var result = await _controller.GetCustomerOutstandingBalance("customer-1");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task GetCustomerOutstandingBalance_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.GetCustomerOutstandingBalance("customer-1"))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Customer not found."
            });

        var result = await _controller.GetCustomerOutstandingBalance("customer-1");

        Assert.IsType<BadRequestObjectResult>(result);
    }
}