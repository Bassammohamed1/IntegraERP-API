using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IRawMaterialsService
    {
        Task<RawMaterial> GetByID(int id);
        Task<RawMaterial> GetByName(string name);
        Task<IEnumerable<RawMaterial>> GetAll(int pageNumber, int pageSize, List<Filter> filters, string? sortBy, string? sortDirection);
        Task<DatabaseOperationsResult> AddRawMaterial(CreateRawMaterialDTO data);
        Task<DatabaseOperationsResult> AddRawMaterials(List<CreateRawMaterialDTO> data);
        Task<DatabaseOperationsResult> UpdateRawMaterial(int id, CreateRawMaterialDTO data);
        Task<DatabaseOperationsResult> DeleteRawMaterial(int id);
    }
}
