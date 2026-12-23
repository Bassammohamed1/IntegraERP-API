using ApplicationLayer.Helpers;
using DomainLayer.DTOs;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IDeliveriesService
    {
        Task<ProcessResult> CreateDelivery(int salesOrderID);
        Task<ProcessResult> ShipDelivery(ShippingDeliveryDTO data);
        Task<ProcessResult> CompleteSalesOrderDelivery(int salesOrderID);
    }
}