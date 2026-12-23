using ApplicationLayer.Helpers;
using DomainLayer.DTOs;

namespace ApplicationLayer.Interfaces.Services
{
    public interface IPaymentsService
    {
        Task<ProcessResult> RecordPayment(CreatePaymentDTO data);
    }
}
