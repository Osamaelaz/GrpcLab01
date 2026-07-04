using Grpc.Net.Client;
using ITI.FleetPulse.OrderService.Protos;

namespace ITI.GRPCLap.Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7196");
            var client = new FleetOperationsService.FleetOperationsServiceClient(channel);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========== Fleet Operations gRPC Client ==========");
                Console.WriteLine("1) Create Order");
                Console.WriteLine("2) Get Order By Id");
                Console.WriteLine("3) Update Order Status");
                Console.WriteLine("4) List Orders");
                Console.WriteLine("5) Register Vehicle");
                Console.WriteLine("6) Get Vehicle By Id");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await CreateOrderAsync(client);
                            break;

                        case "2":
                            await GetOrderAsync(client);
                            break;

                        case "3":
                            await UpdateOrderStatusAsync(client);
                            break;

                        case "4":
                            await ListOrdersAsync(client);
                            break;

                        case "5":
                            await RegisterVehicleAsync(client);
                            break;

                        case "6":
                            await GetVehicleAsync(client);
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        #region Order Methods

        private static async Task CreateOrderAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== Create Order ==========");

            Console.Write("Customer Name: ");
            var customerName = Console.ReadLine() ?? string.Empty;

            var request = new CreateOrderRequest
            {
                CustomerName = customerName
            };

            // Delivery Notes
            Console.Write("Delivery Notes (optional): ");
            var notes = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(notes))
            {
                request.DeliveryNotes = notes;
            }

            // Extra Info
            Console.Write("How many extra info entries? ");
            if (int.TryParse(Console.ReadLine(), out int extraCount) && extraCount > 0)
            {
                for (int i = 0; i < extraCount; i++)
                {
                    Console.Write($"Extra Key #{i + 1}: ");
                    var key = Console.ReadLine() ?? string.Empty;

                    Console.Write($"Extra Value #{i + 1}: ");
                    var value = Console.ReadLine() ?? string.Empty;

                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        request.ExtraInfo[key] = value;
                    }
                }
            }

            // Items
            Console.Write("How many items? ");
            if (!int.TryParse(Console.ReadLine(), out int itemsCount) || itemsCount <= 0)
            {
                Console.WriteLine("Invalid items count.");
                return;
            }

            for (int i = 0; i < itemsCount; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Item #{i + 1} ---");

                Console.Write("Product Name: ");
                var productName = Console.ReadLine() ?? string.Empty;

                Console.Write("Quantity: ");
                long quantity = long.TryParse(Console.ReadLine(), out var q) ? q : 1;

                Console.Write("Price: ");
                double price = double.TryParse(Console.ReadLine(), out var p) ? p : 0;

                Console.Write("Weight (kg): ");
                double weight = double.TryParse(Console.ReadLine(), out var w) ? w : 0;

                request.Items.Add(new OrderItem
                {
                    ProductName = productName,
                    Quantity = quantity,
                    Price = price,
                    WeightKg = weight
                });
            }

            // Package Type
            Console.WriteLine();
            Console.WriteLine("Package Type:");
            Console.WriteLine("1) Standard");
            Console.WriteLine("2) Fragile");
            Console.WriteLine("3) Cold");
            Console.Write("Choose package type: ");
            var packageChoice = Console.ReadLine();

            switch (packageChoice)
            {
                case "2":
                    Console.Write("Needs special padding? (y/n): ");
                    var fragileInput = Console.ReadLine();

                    request.FragilePackage = new FragilePackage
                    {
                        NeedsSpecialPadding = fragileInput?.Trim().ToLower() == "y"
                    };
                    break;

                case "3":
                    Console.Write("Temperature Celsius: ");
                    double temp = double.TryParse(Console.ReadLine(), out var t) ? t : 0;

                    request.ColdPackage = new ColdPackage
                    {
                        TemperatureCelsius = temp
                    };
                    break;

                case "1":
                default:
                    request.StandardPackage = new StandardPackage();
                    break;
            }

            var response = await client.CreateOrderAsync(request);

            Console.WriteLine();
            Console.WriteLine("Order Created Successfully");
            Console.WriteLine("========================================");
            PrintOrder(response.Order);
            Console.WriteLine("========================================");
        }

        private static async Task GetOrderAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== Get Order ==========");

            Console.Write("Order Id: ");
            var orderId = Console.ReadLine() ?? string.Empty;

            var request = new GetOrderRequest
            {
                OrderId = orderId
            };

            var response = await client.GetOrderAsync(request);

            Console.WriteLine();
            Console.WriteLine("========================================");
            PrintOrder(response.Order);
            Console.WriteLine("========================================");
        }

        private static async Task UpdateOrderStatusAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== Update Order Status ==========");

            Console.Write("Order Id: ");
            var orderId = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Choose New Status:");
            Console.WriteLine("1) Pending");
            Console.WriteLine("2) In Transit");
            Console.WriteLine("3) Delivered");
            Console.WriteLine("4) Cancelled");
            Console.Write("Choice: ");
            var statusChoice = Console.ReadLine();

            DeliveryStatus status = statusChoice switch
            {
                "1" => DeliveryStatus.Pending,
                "2" => DeliveryStatus.InTransit,
                "3" => DeliveryStatus.Delivered,
                "4" => DeliveryStatus.Cancelled,
                _ => DeliveryStatus.Unspecified
            };

            var request = new UpdateOrderStatusRequest
            {
                OrderId = orderId,
                NewStatus = status
            };

            var response = await client.UpdateOrderStatusAsync(request);

            Console.WriteLine();
            Console.WriteLine("Order Status Updated Successfully");
            Console.WriteLine("========================================");
            PrintOrder(response.Order);
            Console.WriteLine("========================================");
        }

        private static async Task ListOrdersAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== List Orders ==========");

            Console.WriteLine("Filter By Status:");
            Console.WriteLine("0) All");
            Console.WriteLine("1) Pending");
            Console.WriteLine("2) In Transit");
            Console.WriteLine("3) Delivered");
            Console.WriteLine("4) Cancelled");
            Console.Write("Choice: ");

            var choice = Console.ReadLine();

            DeliveryStatus filter = choice switch
            {
                "1" => DeliveryStatus.Pending,
                "2" => DeliveryStatus.InTransit,
                "3" => DeliveryStatus.Delivered,
                "4" => DeliveryStatus.Cancelled,
                _ => DeliveryStatus.Unspecified
            };

            var request = new ListOrdersRequest
            {
                StatusFilter = filter
            };

            var response = await client.ListOrdersAsync(request);

            Console.WriteLine();
            Console.WriteLine($"Orders Count = {response.Orders.Count}");
            Console.WriteLine("========================================");

            if (response.Orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                return;
            }

            foreach (var order in response.Orders)
            {
                PrintOrder(order);
                Console.WriteLine("========================================");
            }
        }

        #endregion

        #region Vehicle Methods

        private static async Task RegisterVehicleAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== Register Vehicle ==========");

            Console.Write("Plate Number: ");
            var plateNumber = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Vehicle Type:");
            Console.WriteLine("1) VAN");
            Console.WriteLine("2) TRUCK");
            Console.WriteLine("3) MOTORBIKE");
            Console.Write("Choose: ");
            var vehicleTypeChoice = Console.ReadLine();

            VehicleType vehicleType = vehicleTypeChoice switch
            {
                "1" => VehicleType.Van,
                "2" => VehicleType.Truck,
                "3" => VehicleType.Motorbike,
                _ => VehicleType.Unknown
            };

            Console.Write("Capacity (Kg): ");
            float capacityKg = float.TryParse(Console.ReadLine(), out var cap) ? cap : 0;

            var request = new RegisterVehicleRequest
            {
                PlateNumber = plateNumber,
                VehicleType = vehicleType,
                CapacityKg = capacityKg
            };

            var response = await client.RegisterVehicleAsync(request);

            Console.WriteLine();
            Console.WriteLine("Vehicle Registered Successfully");
            Console.WriteLine("========================================");
            PrintVehicle(response.Vehicle);
            Console.WriteLine("========================================");
        }

        private static async Task GetVehicleAsync(FleetOperationsService.FleetOperationsServiceClient client)
        {
            Console.Clear();
            Console.WriteLine("========== Get Vehicle ==========");

            Console.Write("Vehicle Id: ");
            var vehicleId = Console.ReadLine() ?? string.Empty;

            var request = new GetVehicleRequest
            {
                VehicleId = vehicleId
            };

            var response = await client.GetVehicleAsync(request);

            Console.WriteLine();
            Console.WriteLine("========================================");
            PrintVehicle(response.Vehicle);
            Console.WriteLine("========================================");
        }

        #endregion

        #region Print Helpers

        private static void PrintOrder(Order order)
        {
            Console.WriteLine($"Order Id       : {order.OrderId}");
            Console.WriteLine($"Customer Name  : {order.CustomerName}");
            Console.WriteLine($"Status         : {order.Status}");

            if (order.RequestedAt is not null)
            {
                Console.WriteLine($"Requested At   : {order.RequestedAt.ToDateTime():yyyy-MM-dd HH:mm:ss}");
            }

            if (order.EstimatedDeliveryTime is not null)
            {
                Console.WriteLine($"ETA            : {order.EstimatedDeliveryTime.ToTimeSpan()}");
            }

            if (!string.IsNullOrWhiteSpace(order.DeliveryNotes))
            {
                Console.WriteLine($"Notes          : {order.DeliveryNotes}");
            }

            if (order.ExtraInfo.Count > 0)
            {
                Console.WriteLine("Extra Info:");
                foreach (var item in order.ExtraInfo)
                {
                    Console.WriteLine($"  - {item.Key} = {item.Value}");
                }
            }

            if (order.Items.Count > 0)
            {
                Console.WriteLine("Items:");
                foreach (var item in order.Items)
                {
                    Console.WriteLine($"  - Product  : {item.ProductName}");
                    Console.WriteLine($"    Quantity : {item.Quantity}");
                    Console.WriteLine($"    Price    : {item.Price}");
                    Console.WriteLine($"    WeightKg : {item.WeightKg}");
                }
            }

            Console.WriteLine($"Package Type   : {GetPackageType(order)}");
        }

        private static string GetPackageType(Order order)
        {
            return order.PackageDetailsCase switch
            {
                Order.PackageDetailsOneofCase.FragilePackage => "Fragile Package",
                Order.PackageDetailsOneofCase.ColdPackage => "Cold Package",
                Order.PackageDetailsOneofCase.StandardPackage => "Standard Package",
                _ => "Unknown"
            };
        }

        private static void PrintVehicle(Vehicle vehicle)
        {
            Console.WriteLine($"Vehicle Id     : {vehicle.VehicleId}");
            Console.WriteLine($"Plate Number   : {vehicle.PlateNumber}");
            Console.WriteLine($"Vehicle Type   : {vehicle.VehicleType}");
            Console.WriteLine($"Capacity (Kg)  : {vehicle.CapacityKg}");
            Console.WriteLine($"Is Active      : {vehicle.IsActive}");
        }

        #endregion
    }
}