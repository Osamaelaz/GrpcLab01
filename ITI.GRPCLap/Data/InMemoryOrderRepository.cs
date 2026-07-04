using Google.Protobuf.WellKnownTypes;
using ITI.FleetPulse.OrderService.Protos;
using System.Collections.Concurrent;

namespace ITI.GRPCLap.Data
{
        public class InMemoryOrderRepository : IOrderRepository
        {
            private readonly ConcurrentDictionary<string, Order> _orders = new();

            public Task<Order> CreateAsync(Order order)
            {
                _orders[order.OrderId] = order;
                return Task.FromResult(order);
            }

            public Task<Order?> GetByIdAsync(string orderId)
            {
                _orders.TryGetValue(orderId, out var order);
                return Task.FromResult(order);
            }

            public Task<Order?> UpdateStatusAsync(string orderId, DeliveryStatus newStatus)
            {
                if (!_orders.TryGetValue(orderId, out var order))
                    return Task.FromResult<Order?>(null);

                order.Status = newStatus;
                _orders[orderId] = order;

                return Task.FromResult<Order?>(order);
            }

            public Task<List<Order>> GetAllAsync(DeliveryStatus? statusFilter = null)
            {
                IEnumerable<Order> query = _orders.Values;

                if (statusFilter.HasValue)
                    query = query.Where(o => o.Status == statusFilter.Value);

                return Task.FromResult(query.ToList());
            }
        }
    }
