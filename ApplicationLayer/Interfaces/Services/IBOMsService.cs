using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IBOMsService
    {
        Task<BillOfMaterial> GetByID(int id);
        Task<IEnumerable<BillOfMaterial>> GetAll(int pageNumber, int pageSize);
        Task<DatabaseOperationsResult> AddBillOfMaterial(CreateBillOfMaterialDTO data);
        Task<DatabaseOperationsResult> AddBillOfMaterials(List<CreateBillOfMaterialDTO> data);
        Task<DatabaseOperationsResult> UpdateBillOfMaterial(int id, CreateBillOfMaterialDTO data);
        Task<DatabaseOperationsResult> DeleteBillOfMaterial(int id);
    }
}
