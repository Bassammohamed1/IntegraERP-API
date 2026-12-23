using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Services
{
    public interface ICategoriesService
    {
        Task<Category> GetByID(int id);
        Task<Category> GetByName(string name);
        Task<IEnumerable<Category>> GetAll(int pageNumber, int pageSize);
        Task<DatabaseOperationsResult> AddCategory(CreateCategoryDTO data);
        Task<DatabaseOperationsResult> AddCategories(List<CreateCategoryDTO> data);
        Task<DatabaseOperationsResult> UpdateCategory(int id, CreateCategoryDTO data);
        Task<DatabaseOperationsResult> DeleteCategory(int id);
    }
}
