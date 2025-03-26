using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Repositories
{
    public interface ICargoOrder
    {
        Task<CargoOrder> GetByIdAsync(int orderId);
        Task<IEnumerable<CargoOrder>> GetAllAsync();
        Task<IEnumerable<CargoOrder>> GetOrdersByCustomerIdAsync(int customerId);
        Task<IEnumerable<CargoOrder>> GetOrdersByEmployeeIdAsync(int employeeId);
        Task<bool> AddOrderWithProductsAsync(int employeeId, int customerId, int cargoTypeId, int destinationCityId, decimal totalPrice, List<Product> products); 
        //Task<bool> UpdateOrderStatusAsync(int orderId);
        Task<bool> updateGatePassIdInCargoOrder(int sourceGatePassId, int destinationGatePassId, int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId);

    }
}
