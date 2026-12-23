using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class JournalEntriesControllerTests
{
    private readonly IJournalEntriesService _service;
    private readonly JournalEntriesController _controller;

    public JournalEntriesControllerTests()
    {
        _service = A.Fake<IJournalEntriesService>();
        _controller = new JournalEntriesController(
            _service,
            A.Fake<ILogger<JournalEntriesController>>());
    }

    [Fact]
    public async Task CreateJournalEntry_InvalidInvoiceID_ReturnsBadRequest()
    {
        var result = await _controller.CreateJournalEntry(
            0, new List<CreateJournalEntryLineDTO>());

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.CreateJournalEntry(
            A<int?>._, A<List<CreateJournalEntryLineDTO>>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateJournalEntry_Success_ReturnsOk()
    {
        var lines = new List<CreateJournalEntryLineDTO>();
        var model = new object();

        A.CallTo(() => _service.CreateJournalEntry(null, lines))
            .Returns(new ProcessResult { Succeeded = true, Model = model });

        var result = await _controller.CreateJournalEntry(null, lines);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreateJournalEntry_ServiceFails_ReturnsBadRequest()
    {
        var lines = new List<CreateJournalEntryLineDTO>();

        A.CallTo(() => _service.CreateJournalEntry(null, lines))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create journal entry."
            });

        var result = await _controller.CreateJournalEntry(null, lines);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreateJournalEntry_InvalidModelState_ReturnsBadRequest()
    {
        _controller.ModelState.AddModelError("Lines", "Invalid lines.");

        A.CallTo(() => _service.CreateJournalEntry(
         A<int?>._, A<List<CreateJournalEntryLineDTO>>._))
         .MustNotHaveHappened();

        var result = await _controller.CreateJournalEntry(
            null, new List<CreateJournalEntryLineDTO>());

        Assert.IsType<BadRequestResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PostJournalEntry_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.PostJournalEntry(id);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.PostJournalEntry(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task PostJournalEntry_Success_ReturnsOk()
    {
        A.CallTo(() => _service.PostJournalEntry(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.PostJournalEntry(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task PostJournalEntry_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.PostJournalEntry(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot post journal entry."
            });

        var result = await _controller.PostJournalEntry(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ReverseJournalEntry_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.ReverseJournalEntry(id);

        Assert.IsType<BadRequestObjectResult>(result);
        A.CallTo(() => _service.ReverseJournalEntry(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ReverseJournalEntry_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ReverseJournalEntry(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ReverseJournalEntry(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task ReverseJournalEntry_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ReverseJournalEntry(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Cannot reverse journal entry."
            });

        var result = await _controller.ReverseJournalEntry(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}