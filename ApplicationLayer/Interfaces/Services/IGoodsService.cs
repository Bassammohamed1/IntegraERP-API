using ApplicationLayer.Helpers;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IGoodsService
    {
        Task<ProcessResult> ReceiveGoods(int purchaseOrderID, int rawMaterialID, int quantity);
    }
}