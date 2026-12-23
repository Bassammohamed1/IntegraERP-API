using APILayer.Controllers;
using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IntegraERPTests.UnitTests.ControllersTests;

public class MaterialsConsumptionControllerTests
{
    private readonly IMaterialsConsumptionService _service;
    private readonly MaterialsConsumptionController _controller;

    public MaterialsConsumptionControllerTests()
    {
        _service = A.Fake<IMaterialsConsumptionService>();

        _controller = new MaterialsConsumptionController(
            _service,
            A.Fake<ILogger<MaterialsConsumptionController>>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ConsumeMaterials_InvalidID_ReturnsBadRequest(int id)
    {
        var result = await _controller.ConsumeMaterials(id);

        Assert.IsType<BadRequestObjectResult>(result);

        A.CallTo(() => _service.ConsumeMaterials(A<int>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task ConsumeMaterials_Success_ReturnsOk()
    {
        A.CallTo(() => _service.ConsumeMaterials(1))
            .Returns(new ProcessResult { Succeeded = true });

        var result = await _controller.ConsumeMaterials(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<APIResponse>(ok.Value);

        Assert.True(response.Succeeded);
    }

    [Fact]
    public async Task ConsumeMaterials_ServiceFails_ReturnsBadRequest()
    {
        A.CallTo(() => _service.ConsumeMaterials(1))
            .Returns(new ProcessResult
            {
                Succeeded = false,
                Error = "Insufficient raw material stock."
            });

        var result = await _controller.ConsumeMaterials(1);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}