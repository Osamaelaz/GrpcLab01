
using ITI.FleetPulse.OrderService.Protos;

namespace ITI.GRPCLap.Data
{
    public interface IOrderRepository
    {
        Task<Order> CreateAsync(Order order);
        Task<Order?> GetByIdAsync(string orderId);
        Task<Order?> UpdateStatusAsync(string orderId, DeliveryStatus newStatus);
        Task<List<Order>> GetAllAsync(DeliveryStatus? statusFilter = null);

    }
}
