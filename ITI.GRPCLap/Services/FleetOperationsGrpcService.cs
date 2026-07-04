using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITI.FleetPulse.OrderService.Protos;
using ITI.GRPCLap.Data;

namespace ITI.GRPCLap.Services
{
    public class FleetOperationsGrpcService : FleetOperationsService.FleetOperationsServiceBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public FleetOperationsGrpcService(IOrderRepository orderRepository
            , IVehicleRepository vehicleRepository)
        {
            _orderRepository = orderRepository;
            _vehicleRepository = vehicleRepository;
        }

        public override async Task<OrderReply> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.CustomerName))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Customer name is required"));

            if (request.Items.Count == 0)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Order must contain at least one item"));

            var order = MapCreateRequestToOrder(request);

            var createdOrder = await _orderRepository.CreateAsync(order);

            return new OrderReply
            {
                Order = createdOrder
            };
        }

        public override async Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.OrderId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "OrderId is required"));

            var order = await _orderRepository.GetByIdAsync(request.OrderId);

            if (order is null)
                throw new RpcException(new Status(StatusCode.NotFound, $"Order with id '{request.OrderId}' was not found"));

            return new OrderReply
            {
                Order = order
            };
        }

        public override async Task<OrderReply> UpdateOrderStatus(UpdateOrderStatusRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.OrderId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "OrderId is required"));

            if (request.NewStatus == DeliveryStatus.Unspecified)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "New status is invalid"));

            var updatedOrder = await _orderRepository.UpdateStatusAsync(request.OrderId, request.NewStatus);

            if (updatedOrder is null)
                throw new RpcException(new Status(StatusCode.NotFound, $"Order with id '{request.OrderId}' was not found"));

            return new OrderReply
            {
                Order = updatedOrder
            };
        }

        public override async Task<ListOrdersReply> ListOrders(ListOrdersRequest request, ServerCallContext context)
        {
            DeliveryStatus? filter = null;

            if (request.StatusFilter != DeliveryStatus.Unspecified)
                filter = request.StatusFilter;

            var orders = await _orderRepository.GetAllAsync(filter);

            var response = new ListOrdersReply();
            response.Orders.AddRange(orders);

            return response;
        }

        private static Order MapCreateRequestToOrder(CreateOrderRequest request)
        {
            var order = new Order
            {
                OrderId = Guid.NewGuid().ToString(),
                CustomerName = request.CustomerName,
                Status = DeliveryStatus.Pending,
                RequestedAt = Timestamp.FromDateTime(DateTime.UtcNow),
                EstimatedDeliveryTime = Duration.FromTimeSpan(TimeSpan.FromHours(2))
            };

            order.Items.AddRange(request.Items);

            // extra info
            order.ExtraInfo.Add(request.ExtraInfo);

            if (!string.IsNullOrWhiteSpace(request.DeliveryNotes))
            {
                order.DeliveryNotes = request.DeliveryNotes;
            }
            switch (request.PackageDetailsCase)
            {
                case CreateOrderRequest.PackageDetailsOneofCase.FragilePackage:
                    order.FragilePackage = new FragilePackage
                    {
                        NeedsSpecialPadding = request.FragilePackage.NeedsSpecialPadding
                    };
                    break;

                case CreateOrderRequest.PackageDetailsOneofCase.ColdPackage:
                    order.ColdPackage = new ColdPackage
                    {
                        TemperatureCelsius = request.ColdPackage.TemperatureCelsius
                    };
                    break;

                case CreateOrderRequest.PackageDetailsOneofCase.StandardPackage:
                    order.StandardPackage = new StandardPackage();
                    break;

                case CreateOrderRequest.PackageDetailsOneofCase.None:
                default:
                    order.StandardPackage = new StandardPackage();
                    break;
            }

            return order;
        }
        public override async Task<VehicleReply> RegisterVehicle(RegisterVehicleRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.PlateNumber))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Plate number is required"));

            if (request.VehicleType == VehicleType.Unknown)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Vehicle type is required"));

            if (request.CapacityKg <= 0)
                throw new RpcException(new Status(StatusCode.InvalidArgument, "CapacityKg must be greater than 0"));

            var vehicle = new Vehicle
            {
                VehicleId = Guid.NewGuid().ToString(),
                PlateNumber = request.PlateNumber,
                VehicleType = request.VehicleType,
                CapacityKg = request.CapacityKg,
                IsActive = true
            };

            var createdVehicle = await _vehicleRepository.RegisterAsync(vehicle);

            return new VehicleReply
            {
                Vehicle = createdVehicle
            };
        }

        public override async Task<VehicleReply> GetVehicle(GetVehicleRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.VehicleId))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "VehicleId is required"));

            var vehicle = await _vehicleRepository.GetByIdAsync(request.VehicleId);

            if (vehicle is null)
                throw new RpcException(new Status(StatusCode.NotFound, $"Vehicle with id '{request.VehicleId}' was not found"));

            return new VehicleReply
            {
                Vehicle = vehicle
            };
        }
    }
}
