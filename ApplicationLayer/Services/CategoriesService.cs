using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class CategoriesService(IUnitOfWork unitOfWork) : ICategoriesService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Category> GetByID(int id)
        {
            return await _unitOfWork.Categories.Get(id);
        }

        public async Task<Category> GetByName(string name)
        {
            return await _unitOfWork.Categories.GetByPredicate(x => x.Name == name);
        }

        public async Task<IEnumerable<Category>> GetAll(int pageNumber, int pageSize)
        {
            return await _unitOfWork.Categories.GetAll(pageNumber, pageSize, new List<Filter>(), null, null);
        }

        public async Task<DatabaseOperationsResult> AddCategory(CreateCategoryDTO data)
        {
            var category = new Category
            {
                Name = data.Name,
                Description = data.Description,
                IsActive = data.IsActive
            };

            var addedCategory = await _unitOfWork.Categories.Add(category);

            var result = await _unitOfWork.Commit();

            return addedCategory is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedCategory } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding category." };
        }

        public async Task<DatabaseOperationsResult> AddCategories(List<CreateCategoryDTO> data)
        {
            var entityList = new List<Category>();

            foreach (var item in data)
            {
                var Category = new Category
                {
                    Name = item.Name,
                    Description = item.Description,
                    IsActive = item.IsActive
                };

                entityList.Add(Category);
            }

            var addedCategories = await _unitOfWork.Categories.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedCategories is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true,Model = addedCategories } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding categories." };
        }

        public async Task<DatabaseOperationsResult> UpdateCategory(int id, CreateCategoryDTO data)
        {
            var category = new Category
            {
                ID = id,
                Name = data.Name,
                Description = data.Description,
                IsActive = data.IsActive
            };

            var updatedCategory = _unitOfWork.Categories.Update(category);

            var result = await _unitOfWork.Commit();

            return updatedCategory is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatedCategory } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating category." };
        }

        public async Task<DatabaseOperationsResult> DeleteCategory(int id)
        {
            var existingCategory = await _unitOfWork.Categories.Get(id);

            if (existingCategory is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No category exist with id: {id}." };

            var deletedCategory = _unitOfWork.Categories.Delete(existingCategory);

            var result = await _unitOfWork.Commit();

            return deletedCategory is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedCategory } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting category." };
        }
    }
}