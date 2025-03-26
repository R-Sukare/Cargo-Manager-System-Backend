using CargoManager.Models;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;

namespace CargoManager.Repositories
{
    public class CargoOrderRepository : ICargoOrder
    {

        private readonly CargoManagerDbContext _context;

        public CargoOrderRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public async Task<CargoOrder> GetByIdAsync(int orderId)
        {
            var order = await _context.CargoOrders.FirstOrDefaultAsync(x => x.CargoOrderId == orderId);
            return order;
        }
        public async Task<IEnumerable<CargoOrder>> GetAllAsync()
        {
            return await _context.CargoOrders.ToListAsync();
        }
        public async Task<IEnumerable<CargoOrder>> GetOrdersByCustomerIdAsync(int customerId)
        {
            var orders = await _context.CargoOrders.Where(x => x.CustomerId == customerId).ToListAsync();
            return orders;
        }
        public async Task<IEnumerable<CargoOrder>> GetOrdersByEmployeeIdAsync(int employeeId)
        {
            var orders = await _context.CargoOrders.Where(x => x.EmployeeId == employeeId).ToListAsync();
            return orders;
        }
        public async Task<bool> AddOrderWithProductsAsync(int employeeId, int customerId, int cargoTypeId, int destinationCityId, decimal totalPrice, List<Product> products)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create Cargo Order
                var newOrder = new CargoOrder
                {
                    EmployeeId = employeeId,
                    CustomerId = customerId,
                    CargoTypeId = cargoTypeId,
                    DestinationCityId = destinationCityId,
                    CargoCost = totalPrice,
                    Status = "Booked",
                    OrderDate = DateTime.UtcNow
                };

                _context.CargoOrders.Add(newOrder);
                await _context.SaveChangesAsync(); // Get Order ID

                // Add Products & CargoDetails
                var cargoDetailsList = new List<CargoDetails>();
                foreach (var product in products)
                {
                    var newProduct = new Product
                    {
                        CargoOrderId = newOrder.CargoOrderId,
                        ProductName = product.ProductName,
                        Weight = product.Weight,
                        Description = product.Description
                    };
                    _context.Products.Add(newProduct);
                }

                await _context.SaveChangesAsync(); // Get Product IDs

                // Fetch latest added products
                var addedProducts = await _context.Products.Where(p => p.CargoOrderId == newOrder.CargoOrderId).ToListAsync();

                foreach (var product in addedProducts)
                {
                    cargoDetailsList.Add(new CargoDetails
                    {
                        CargoOrderId = newOrder.CargoOrderId,
                        ProductId = product.ProductId
                    });
                }

                _context.CargoDetails.AddRange(cargoDetailsList);
                await _context.SaveChangesAsync();

                // Generate GatePasses
                var gatePassSource = new GatePass
                {
                    CargoOrderId = newOrder.CargoOrderId,
                    GatePassType = "Source",
                    IsIn = false,
                    IsOut = false,
                    IssuedAt = DateTime.UtcNow
                };

                var gatePassDestination = new GatePass
                {
                    CargoOrderId = newOrder.CargoOrderId,
                    GatePassType = "Destination",
                    IsIn = false,
                    IsOut = false,
                    IssuedAt = DateTime.UtcNow
                };

                _context.GatePasses.AddRange(gatePassSource, gatePassDestination);
                await _context.SaveChangesAsync();

                // Update CargoOrder with GatePass IDs
                newOrder.StartGatePassId = gatePassSource.GatePassId;
                newOrder.DestinationGatePassId = gatePassDestination.GatePassId;

                _context.CargoOrders.Update(newOrder);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId)
        {
            var orderAlreadyExists = await _context.CargoOrders.FirstOrDefaultAsync(x => x.CargoOrderId == orderId);
            if (orderAlreadyExists != null)
            {
                var gatePasses = await _context.GatePasses.Where(x => x.CargoOrderId == orderId).ToListAsync();
                GatePass SourceGetPass = gatePasses.FirstOrDefault(x => x.GatePassType == "Source");
                GatePass DestinationGetPass = gatePasses.FirstOrDefault(x => x.GatePassType == "Destination");

                if (SourceGetPass == null && DestinationGetPass == null)
                {
                    return false;
                }

                if (SourceGetPass.IsIn && SourceGetPass.IsOut && DestinationGetPass.IsIn && DestinationGetPass.IsOut)
                {
                    orderAlreadyExists.Status = "Delieverd";
                }
                else if (SourceGetPass.IsIn && SourceGetPass.IsOut && DestinationGetPass.IsIn && !DestinationGetPass.IsOut)
                {
                    orderAlreadyExists.Status = "Arrived at Destination";
                }
                else if (SourceGetPass.IsIn && SourceGetPass.IsOut && !DestinationGetPass.IsIn && !DestinationGetPass.IsOut)
                {
                    orderAlreadyExists.Status = "Shipped";
                }
                else if (SourceGetPass.IsIn && !SourceGetPass.IsOut && !DestinationGetPass.IsIn && !DestinationGetPass.IsOut)
                {
                    orderAlreadyExists.Status = "Arrived at Source";
                }
                else if (!SourceGetPass.IsIn && !SourceGetPass.IsOut && !DestinationGetPass.IsIn && !DestinationGetPass.IsOut)
                {
                    orderAlreadyExists.Status = "Booked";
                }
                else
                {
                    orderAlreadyExists.Status = "Error";
                }

                _context.SaveChanges();
                return true;

            }
            return false;

        }
        public async Task<bool> updateGatePassIdInCargoOrder(int sourceGatePassId, int destinationGatePassId, int orderId)
        {
            var cargoOrder = await _context.CargoOrders.FirstOrDefaultAsync(x => x.CargoOrderId == orderId);
            if (cargoOrder == null)
            {
                return false;
            }
            cargoOrder.StartGatePassId = sourceGatePassId;
            cargoOrder.DestinationGatePassId = destinationGatePassId;
            _context.SaveChanges();
            return true;
        }

     
    }
}
