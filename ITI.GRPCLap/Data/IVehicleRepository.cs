using ITI.FleetPulse.OrderService.Protos;

namespace ITI.GRPCLap.Data
{
    public interface IVehicleRepository
    {
        Task<Vehicle> RegisterAsync(Vehicle vehicle);
        Task<Vehicle?> GetByIdAsync(string vehicleId);
    }
}
