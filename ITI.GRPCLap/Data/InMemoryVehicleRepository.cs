using ITI.FleetPulse.OrderService.Protos;
using System.Collections.Concurrent;

namespace ITI.GRPCLap.Data
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<string, Vehicle> _vehicles = new();

        public Task<Vehicle> RegisterAsync(Vehicle vehicle)
        {
            _vehicles[vehicle.VehicleId] = vehicle;
            return Task.FromResult(vehicle);
        }

        public Task<Vehicle?> GetByIdAsync(string vehicleId)
        {
            _vehicles.TryGetValue(vehicleId, out var vehicle);
            return Task.FromResult(vehicle);
        }
    }
}
