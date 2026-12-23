using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository;
using Xunit;

namespace IntegraERP.Tests.IntegrationTests.Repositories;

public class RepositoryTests : IClassFixture<RepositoryTestFixture>
{
    private readonly RepositoryTestFixture _fixture;

    public RepositoryTests(RepositoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Add_ShouldAddEntity()
    {
        using var context = _fixture.CreateContext();
        var repository = new Repository<Category>(context);

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        await repository.Add(category);
        await context.SaveChangesAsync();

        var result = await repository.Get(category.ID);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.Name);
    }

    [Fact]
    public async Task AddRange_ShouldAddMultipleEntities()
    {
        using var context = _fixture.CreateContext();
        var repository = new Repository<Category>(context);

        var categories = new List<Category>
        {
            new()
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new()
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            }
        };

        await repository.Add(categories);
        await context.SaveChangesAsync();

        var result = await repository.GetAll();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task Get_ShouldReturnEntity_WhenExists()
    {
        using var context = _fixture.CreateContext();

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.Get(category.ID);

        Assert.NotNull(result);
        Assert.Equal(category.ID, result.ID);
    }

    [Fact]
    public async Task Get_ShouldReturnNull_WhenNotExists()
    {
        using var context = _fixture.CreateContext();
        var repository = new Repository<Category>(context);

        var result = await repository.Get(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByPredicate_ShouldReturnMatchingEntity()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetByPredicate(
            x => x.Name == "Electronics");

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.Name);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllEntities()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetAll();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllByPredicate_ShouldReturnMatchingEntities()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = false
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetAllByPredicate(
            x => x.IsActive);

        Assert.Single(result);
        Assert.Equal("Electronics", result.First().Name);
    }

    [Fact]
    public async Task GetAll_WithFilter_ShouldReturnMatchingEntities()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Electronic Products",
                Description = "Electronics",
                IsActive = true
            },
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var filters = new List<Filter>
        {
            new()
            {
                FilterName = "Name",
                FilterValue = "Electronic"
            }
        };

        var result = await repository.GetAll(
            0, 0, filters, null, null);

        Assert.Single(result);
        Assert.Equal("Electronic Products", result.First().Name);
    }

    [Fact]
    public async Task GetAll_WithAscendingSort_ShouldReturnSortedEntities()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            },
            new Category
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new Category
            {
                Name = "Clothing",
                Description = "Clothing products",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetAll(
            0, 0, new List<Filter>(), "Name", "asc");

        var categories = result.ToList();

        Assert.Equal("Clothing", categories[0].Name);
        Assert.Equal("Electronics", categories[1].Name);
        Assert.Equal("Furniture", categories[2].Name);
    }

    [Fact]
    public async Task GetAll_WithDescendingSort_ShouldReturnSortedEntities()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            },
            new Category
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new Category
            {
                Name = "Clothing",
                Description = "Clothing products",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetAll(
            0, 0, new List<Filter>(), "Name", "des");

        var categories = result.ToList();

        Assert.Equal("Furniture", categories[0].Name);
        Assert.Equal("Electronics", categories[1].Name);
        Assert.Equal("Clothing", categories[2].Name);
    }

    [Fact]
    public async Task GetAll_WithPagination_ShouldReturnRequestedPage()
    {
        using var context = _fixture.CreateContext();

        context.Categories.AddRange(
            new Category
            {
                Name = "A",
                Description = "A",
                IsActive = true
            },
            new Category
            {
                Name = "B",
                Description = "B",
                IsActive = true
            },
            new Category
            {
                Name = "C",
                Description = "C",
                IsActive = true
            },
            new Category
            {
                Name = "D",
                Description = "D",
                IsActive = true
            },
            new Category
            {
                Name = "E",
                Description = "E",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        var result = await repository.GetAll(
            2, 2, new List<Filter>(), "Name", "asc");

        var categories = result.ToList();

        Assert.Equal(2, categories.Count);
        Assert.Equal("C", categories[0].Name);
        Assert.Equal("D", categories[1].Name);
    }

    [Fact]
    public async Task Update_ShouldUpdateEntity()
    {
        using var context = _fixture.CreateContext();

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        category.Name = "Updated Electronics";

        repository.Update(category);
        await context.SaveChangesAsync();

        var result = await repository.Get(category.ID);

        Assert.Equal("Updated Electronics", result.Name);
    }

    [Fact]
    public async Task Delete_ShouldRemoveEntity()
    {
        using var context = _fixture.CreateContext();

        var category = new Category
        {
            Name = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        repository.Delete(category);
        await context.SaveChangesAsync();

        var result = await repository.Get(category.ID);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteRange_ShouldRemoveMultipleEntities()
    {
        using var context = _fixture.CreateContext();

        var categories = new List<Category>
        {
            new()
            {
                Name = "Electronics",
                Description = "Electronic products",
                IsActive = true
            },
            new()
            {
                Name = "Furniture",
                Description = "Furniture products",
                IsActive = true
            }
        };

        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var repository = new Repository<Category>(context);

        repository.Delete(categories);
        await context.SaveChangesAsync();

        var result = await repository.GetAll();

        Assert.Empty(result);
    }
}