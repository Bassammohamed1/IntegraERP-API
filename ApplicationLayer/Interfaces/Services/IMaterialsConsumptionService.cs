using ApplicationLayer.Helpers;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IMaterialsConsumptionService
    {
        Task<ProcessResult> ConsumeMaterials(int productionOrderID);
    }
}
