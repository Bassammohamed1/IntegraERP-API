using ApplicationLayer.Helpers;
using DomainLayer.DTOs;
using DomainLayer.Models;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IBOMItemsService
    {
        Task<BillOfMaterialItem> GetByID(int id);
        Task<IEnumerable<BillOfMaterialItem>> GetAll(int pageNumber, int pageSize);
        Task<DatabaseOperationsResult> AddBillOfMaterialItem(CreateBillOfMaterialItemDTO data);
        Task<DatabaseOperationsResult> AddBillOfMaterialItems(List<CreateBillOfMaterialItemDTO> data);
        Task<DatabaseOperationsResult> UpdateBillOfMaterialItem(int id, CreateBillOfMaterialItemDTO data);
        Task<DatabaseOperationsResult> DeleteBillOfMaterialItem(int id);
    }
}
