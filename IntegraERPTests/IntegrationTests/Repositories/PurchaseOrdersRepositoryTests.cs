using DomainLayer.Models;
using InfrastructureLayer.Repository;
using Xunit;

namespace IntegraERP.Tests.IntegrationTests.Repositories;

public class PurchaseOrdersRepositoryTests : IClassFixture<RepositoryTestFixture>
{
    private readonly RepositoryTestFixture _fixture;

    public PurchaseOrdersRepositoryTests(RepositoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetPurchaseOrderWithAllDependencies_ShouldLoadAllDependencies()
    {
        using var context = _fixture.CreateContext();

        var supplier = new Supplier
        {
            Name = "ABC Supplier",
            Address = "Cairo",
            Email = "abc@example.com",
            Phone = "01000000000",
            IsActive = true
        };

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic materials",
            IsActive = true
        };

        var rawMaterial = new RawMaterial
        {
            Name = "Copper",
            Description = "Copper material",
            PurchasePrice = 100,
            MinimumStockLevel = 10,
            IsActive = true,
            Category = category
        };

        var purchaseOrder = new PurchaseOrder
        {
            ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
            TotalQuantity = 10,
            Notes = "Test purchase order",
            SubTotal = 1000,
            TaxAmount = 100,
            Supplier = supplier,
            PurchaseOrderItems = new List<PurchaseOrderItem>
            {
                new()
                {
                    Quantity = 10,
                    UnitPrice = 100,
                    Discount = 0,
                    Tax = 100,
                    RawMaterial = rawMaterial
                }
            }
        };

        context.PurchaseOrders.Add(purchaseOrder);
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();

        var repository = new PurchaseOrdersRepository(context);

        var result = await repository.GetPurchaseOrderWithAllDependencies(
            purchaseOrder.ID);

        Assert.NotNull(result);

        // Supplier
        Assert.NotNull(result.Supplier);
        Assert.Equal("ABC Supplier", result.Supplier.Name);

        // Purchase Order Items
        Assert.NotNull(result.PurchaseOrderItems);
        Assert.Single(result.PurchaseOrderItems);

        var item = result.PurchaseOrderItems.First();

        // Raw Material
        Assert.NotNull(item.RawMaterial);
        Assert.Equal("Copper", item.RawMaterial.Name);
    }

    [Fact]
    public async Task GetPurchaseOrderWithAllDependencies_ShouldReturnNull_WhenNotFound()
    {
        using var context = _fixture.CreateContext();

        var repository = new PurchaseOrdersRepository(context);

        var result = await repository.GetPurchaseOrderWithAllDependencies(999);

        Assert.Null(result);
    }
}