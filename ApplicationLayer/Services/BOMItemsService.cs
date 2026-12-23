using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Models;
using DomainLayer.Statics.FilteringAndSorting;
using InfrastructureLayer.Repository.Interfaces;

namespace ApplicationLayer.Services
{
    public class BOMItemsService(IUnitOfWork unitOfWork) : IBOMItemsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<BillOfMaterialItem> GetByID(int id)
        {
            return await _unitOfWork.BillOfMaterialItems.Get(id);
        }

        public async Task<IEnumerable<BillOfMaterialItem>> GetAll(int pageNumber, int pageSize)
        {
            return await _unitOfWork.BillOfMaterialItems.GetAll(pageNumber, pageSize, new List<Filter>(), null, null);
        }

        public async Task<DatabaseOperationsResult> AddBillOfMaterialItem(CreateBillOfMaterialItemDTO data)
        {
            var billOfMaterialItem = new BillOfMaterialItem
            {
                BillOfMaterialID = data.BillOfMaterialID,
                Quantity = data.Quantity,
                RawMaterialID = data.RawMaterialID
            };

            var addedBillOfMaterialItem = await _unitOfWork.BillOfMaterialItems.Add(billOfMaterialItem);

            var result = await _unitOfWork.Commit();

            return addedBillOfMaterialItem is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = addedBillOfMaterialItem } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding bill of material item." };
        }

        public async Task<DatabaseOperationsResult> AddBillOfMaterialItems(List<CreateBillOfMaterialItemDTO> data)
        {
            var entityList = new List<BillOfMaterialItem>();

            foreach (var item in data)
            {
                var billOfMaterialItem = new BillOfMaterialItem
                {
                    BillOfMaterialID = item.BillOfMaterialID,
                    Quantity = item.Quantity,
                    RawMaterialID = item.RawMaterialID
                };

                entityList.Add(billOfMaterialItem);
            }

            var addedBillOfMaterialItems = await _unitOfWork.BillOfMaterialItems.Add(entityList);

            var result = await _unitOfWork.Commit();

            return addedBillOfMaterialItems is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true ,Model = addedBillOfMaterialItems } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while adding bill of material items." };
        }

        public async Task<DatabaseOperationsResult> UpdateBillOfMaterialItem(int id, CreateBillOfMaterialItemDTO data)
        {
            var billOfMaterialItem = new BillOfMaterialItem
            {
                ID = id,
                BillOfMaterialID = data.BillOfMaterialID,
                Quantity = data.Quantity,
                RawMaterialID = data.RawMaterialID
            };

            var updatededBillOfMaterialItem = _unitOfWork.BillOfMaterialItems.Update(billOfMaterialItem);

            var result = await _unitOfWork.Commit();

            return updatededBillOfMaterialItem is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = updatededBillOfMaterialItem } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while updating bill of material item." };
        }

        public async Task<DatabaseOperationsResult> DeleteBillOfMaterialItem(int id)
        {
            var existingBillOfMaterialItem = await _unitOfWork.BillOfMaterialItems.Get(id);

            if (existingBillOfMaterialItem is null)
                return new DatabaseOperationsResult { Succeeded = false, Error = $"No bill of material item exist with id: {id}." };

            var deletedBillOfMaterialItem = _unitOfWork.BillOfMaterialItems.Delete(existingBillOfMaterialItem);

            var result = await _unitOfWork.Commit();

            return deletedBillOfMaterialItem is not null && result > 0 ? new DatabaseOperationsResult { Succeeded = true, Model = deletedBillOfMaterialItem } :
                new DatabaseOperationsResult { Succeeded = false, Error = "Something went wrong while deleting bill of material item." };
        }
    }
}
