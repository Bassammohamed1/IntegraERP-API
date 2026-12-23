using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class NotificationsControllerTests
{
    private readonly INotificationsService _service;
    private readonly NotificationsController _controller;

    public NotificationsControllerTests()
    {
        _service = A.Fake<INotificationsService>();
        _controller = new NotificationsController(_service);
    }

    [Fact]
    public async Task CreateNotification_Success_ReturnsOk()
    {
        var model = new object();

        A.CallTo(() => _service.CreateNotification(null, 1, 2))
            .Returns(new ProcessResult
            {
                Succeeded = true,
                Model = model
            });

        var result = await _controller.CreateNotification(null, 1, 2);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
        Assert.Equal(model, response.Model);
    }

    [Fact]
    public async Task CreateNotification_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.CreateNotification(null, 1, 2))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to create notification."
            });

        var result = await _controller.CreateNotification(null, 1, 2);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreateNotification_InvalidRawMaterialID_ReturnsBadRequest()
    {
        var result = await _controller.CreateNotification(0, null, 1);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CreateNotification(
            A<int?>._, A<int?>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task CreateNotification_InvalidProductID_ReturnsBadRequest()
    {
        var result = await _controller.CreateNotification(null, 0, 1);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.CreateNotification(
            A<int?>._, A<int?>._, A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task GetNotification_ExistingNotification_ReturnsOk()
    {
        var notification = new Notification { ID = 1 };

        A.CallTo(() => _service.GetNotification(1))
            .Returns(notification);

        var result = await _controller.GetNotification(1);

        var ok = Assert.IsType<OkObjectResult>(result);

        Assert.Equal(200, ok.StatusCode);
    }

    [Fact]
    public async Task GetNotification_NotFound_ReturnsNotFound()
    {
        A.CallTo(() => _service.GetNotification(1))
            .Returns((Notification)null!);

        var result = await _controller.GetNotification(1);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetNotification_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.GetNotification(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.GetNotification(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task MarkNotificationAsRead_Success_ReturnsOk()
    {
        A.CallTo(() => _service.MarkNotificationAsRead(1))
            .Returns(new ProcessResult
            {
                Succeeded = true
            });

        var result = await _controller.MarkNotificationAsRead(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task MarkNotificationAsRead_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.MarkNotificationAsRead(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Unable to mark notification as read."
            });

        var result = await _controller.MarkNotificationAsRead(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task MarkNotificationAsRead_InvalidID_ReturnsBadRequest()
    {
        var result = await _controller.MarkNotificationAsRead(0);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.MarkNotificationAsRead(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task MarkUnreadedNotificationsAsRead_Success_ReturnsOk()
    {
        A.CallTo(() => _service.MarkUnreadedNotificationsAsRead())
            .Returns(new ProcessResult
            {
                Succeeded = true
            });

        var result = await _controller.MarkUnreadedNotificationsAsRead();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task MarkUnreadedNotificationsAsRead_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.MarkUnreadedNotificationsAsRead())
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "No notifications exist."
            });

        var result = await _controller.MarkUnreadedNotificationsAsRead();

        Assert.IsType<BadRequestObjectResult>(result);
    }
}