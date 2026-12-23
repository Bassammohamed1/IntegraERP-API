using DomainLayer.Models;
using InfrastructureLayer.Repository;
using Xunit;

namespace IntegraERP.Tests.IntegrationTests.Repositories;

public class SalesOrderRepositoryTests : IClassFixture<RepositoryTestFixture>
{
    private readonly RepositoryTestFixture _fixture;

    public SalesOrderRepositoryTests(RepositoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetSalesOrderWithAllDependencies_ShouldLoadAllDependencies()
    {
        using var context = _fixture.CreateContext();

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        var product = new Product
        {
            Name = "Laptop",
            Description = "Business laptop",
            SellingPrice = 1000,
            CostPrice = 700,
            IsActive = true,
            Category = category
        };

        var salesOrder = new SalesOrder
        {
            OrderDate = DateOnly.FromDateTime(DateTime.Today),
            ExpectedDeliveryDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
            TotalQuantity = 2,
            DeliveredQuantity = 0,
            SubTotal = 2000,
            TaxAmount = 200,
            Notes = "Test sales order",
            CustomerID = "customer-1",
            SalesOrderItems = new List<SalesOrderItem>
            {
                new()
                {
                    Quantity = 2,
                    UnitPrice = 1000,
                    Discount = 0,
                    Tax = 200,
                    Product = product
                }
            },
            SalesInvoice = new SalesInvoice
            {
                InvoiceDate = DateOnly.FromDateTime(DateTime.Today),
                DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
                SubTotal = 2000,
                TaxAmount = 200,
                TotalAmount = 2200,
                PaidAmount = 0,
                CustomerID = "customer-1"
            },
            Delivery = new Delivery
            {
                Notes = "Test delivery notes",
                DeliveryDate = DateOnly.FromDateTime(DateTime.Today),
                DeliveryStatus = 0,
                DeliveredBy = "Employee-1",
                TotalShippedQuantity = 0
            }
        };

        context.SalesOrders.Add(salesOrder);
        await context.SaveChangesAsync();

        context.ChangeTracker.Clear();

        var repository = new SalesOrderRepository(context);

        var result = await repository.GetSalesOrderWithAllDependencies(
            salesOrder.ID);

        Assert.NotNull(result);

        // Delivery
        Assert.NotNull(result.Delivery);
        Assert.Equal("Employee-1", result.Delivery.DeliveredBy);

        // Sales Invoice
        Assert.NotNull(result.SalesInvoice);
        Assert.Equal(2200, result.SalesInvoice.TotalAmount);

        // Sales Order Items
        Assert.NotNull(result.SalesOrderItems);
        Assert.Single(result.SalesOrderItems);

        var item = result.SalesOrderItems.First();

        // Product
        Assert.NotNull(item.Product);
        Assert.Equal("Laptop", item.Product.Name);
    }

    [Fact]
    public async Task GetSalesOrderWithAllDependencies_ShouldReturnNull_WhenNotFound()
    {
        using var context = _fixture.CreateContext();

        var repository = new SalesOrderRepository(context);

        var result = await repository.GetSalesOrderWithAllDependencies(999);

        Assert.Null(result);
    }
}