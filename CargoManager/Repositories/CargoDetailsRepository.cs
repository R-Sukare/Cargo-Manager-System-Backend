using System.Runtime.InteropServices;
using CargoManager.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace CargoManager.Repositories
{
    public class CargoDetailsRepository : ICargoDetails
    {
        private readonly CargoManagerDbContext _context;
        public CargoDetailsRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public CargoDetailsRepository() { }

        public async Task<CargoDetails> GetByIdAsync(int cargoDetailsId)
        {
            var cargoDetail = await _context.CargoDetails.FirstOrDefaultAsync(x => x.CargoDetailsId == cargoDetailsId);
            return cargoDetail;
        }
        public async Task<CargoDetails> GetByOrderIdAsync(int orderId)
        {
            var cargoDetail = await _context.CargoDetails.FirstOrDefaultAsync(x => x.CargoOrderId == orderId);
            return cargoDetail;
        }
        public async Task<CargoDetails> AddAsync(int cargoOrderId, int productId)
        {
            CargoDetails cargoDetail = new CargoDetails();
            cargoDetail.CargoOrderId = cargoOrderId;
            cargoDetail.ProductId = productId;
            _context.CargoDetails.Add(cargoDetail);
            _context.SaveChanges();
            return cargoDetail;
        }
       
        //public async Task DeleteAsync(int cargoDetailsId)
        //{

        //}
    }
}
