    using ApplicationLayer.Helpers;
    using ApplicationLayer.Interfaces.Services;
    using DomainLayer.DTOs;
    using DomainLayer.Models;
    using DomainLayer.Statics.FilteringAndSorting;
    using InfrastructureLayer.Repository.Interfaces;

    namespace ApplicationLayer.Services
    {
        public class ProductsService(IUnitOfWork unitOfWork) : IProductsService
        {
            private readonly IUnitOfWork _unitOfWork = unitOfWork;

            public async Task<Product> GetByID(int id)
            {
                return await _unitOfWork.Products.Get(id);
            }

            public async Task<Product> GetByName(string name)
            {
                return await _unitOfWork.Products.GetByPredicate(x => x.Name == name);
            }

            public async Task<IEnumerable<Product>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection)
            {
                return await _unitOfWork.Products.GetAll(pageNumber, pageSize, filters, sortBy, sortDirection);
            }

            public async Task<DatabaseOperationsResult> AddProduct(CreateProductDTO data)
            {
                var product = new Product
                {
                    Name = data.Name,
                    Description = data.Description,
                    UnitOfMeasure = data.UnitOfMeasure,
                    IsActive = data.IsActive,
                    SellingPrice = data.SellingPrice,
                    CostPrice = data.CostPrice,
                    CategoryID = data.CategoryID
                };

                var addedProduct = await _unitOfWork.Products.Add(product);

                var result = await _unitOfWork.Commit();

                return addedProduct is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedProduct } :
                    new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding product." };
            }

            public async Task<DatabaseOperationsResult> AddProducts(List<CreateProductDTO> data)
            {
                var entityList = new List<Product>();

                foreach (var item in data)
                {
                    var product = new Product
                    {
                        Name = item.Name,
                        Description = item.Description,
                        UnitOfMeasure = item.UnitOfMeasure,
                        IsActive = item.IsActive,
                        SellingPrice = item.SellingPrice,
                        CostPrice = item.CostPrice,
                        CategoryID = item.CategoryID
                    };

                    entityList.Add(product);
                }

                var addedProducts = await _unitOfWork.Products.Add(entityList);

                var result = await _unitOfWork.Commit();

                return addedProducts is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedProducts } :
                    new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding products." };
            }

            public async Task<DatabaseOperationsResult> UpdateProduct(int id, CreateProductDTO data)
            {
                var product = new Product
                {
                    ID = id,
                    Name = data.Name,
                    Description = data.Description,
                    UnitOfMeasure = data.UnitOfMeasure,
                    IsActive = data.IsActive,
                    SellingPrice = data.SellingPrice,
                    CostPrice = data.CostPrice,
                    CategoryID = data.CategoryID
                };

                var updatedProduct = _unitOfWork.Products.Update(product);

                var result = await _unitOfWork.Commit();

                return updatedProduct is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedProduct } :
                    new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating product." };
            }

            public async Task<DatabaseOperationsResult> DeleteProduct(int id)
            {
                var existingProduct = await _unitOfWork.Products.Get(id);

                if (existingProduct is null)
                    return new DatabaseOperationsResult { Succeeded = false, Error = $"No product exist with id: {id}." };

                var deletedProduct = _unitOfWork.Products.Delete(existingProduct);

                var result = await _unitOfWork.Commit();

                return deletedProduct is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedProduct } :
                    new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting product." };
            }
        }
    }
