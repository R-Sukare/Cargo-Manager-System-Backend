//using CargoManager.Models;
//using Microsoft.EntityFrameworkCore;
//using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

//namespace CargoManager.Repositories
//{
//    public class CargoTypeRepository: ICargoType
//    {
//        private readonly CargoManagerDbContext _context;

//        public CargoTypeRepository(CargoManagerDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<CargoType> GetByIdAsync(int cargoTypeId){
//            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);
//            return cargoType;
//        }
//        public async Task<IEnumerable<CargoType>> GetAllAsync(){
//            return await _context.CargoTypes.ToListAsync();
//        }
//        public async Task<CargoType> GetByNameAsync(string name){
//            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);
//            return cargoType;
//        }
//        public async Task<bool> AddAsync(CargoType cargoType){
//            if (cargoType == null)
//            {
//                throw new ArgumentNullException(nameof(cargoType));
//            }
//            var isExists = await _context.CargoTypes.AnyAsync(x => x.CargoTypeId == cargoType.CargoTypeId);
//            if (!isExists)
//            {
//                await _context.AddAsync(cargoType);
//                await _context.SaveChangesAsync();
//                return true;
//            }
//            return false;
//        }
//        public async Task<bool> UpdateAsync(string name, decimal Bprice)
//        {
//            if (String.IsNullOrEmpty(name))
//            {
//                return false;
//            }
//            var cargoT = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);
//            if (cargoT != null)
//            {
//                cargoT.BasePrice = Bprice;
//                return true;
//            }
//            return false;
//        }
//        public async Task<bool> DeleteAsync(int cargoTypeId)
//        {
//            var isExists = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);
//            if (isExists != null)
//            {
//                _context.Remove(isExists);
//                await _context.SaveChangesAsync();
//                return true;
//            }
//            return false;
//        }
//    }
//}
using CargoManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CargoManager.Repositories
{
    public class CargoTypeRepository : ICargoType
    {
        private readonly CargoManagerDbContext _context;
        private readonly ILogger<CargoTypeRepository> _logger;

        public CargoTypeRepository(CargoManagerDbContext context, ILogger<CargoTypeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CargoType> GetByIdAsync(int cargoTypeId)
        {
            _logger.LogInformation($"Fetching CargoType with ID: {cargoTypeId}");
            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);

            if (cargoType == null)
            {
                _logger.LogWarning($"CargoType with ID: {cargoTypeId} not found.");
            }
            return cargoType;
        }

        public async Task<IEnumerable<CargoType>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all CargoTypes.");
            return await _context.CargoTypes.ToListAsync();
        }

        public async Task<CargoType> GetByNameAsync(string name)
        {
            _logger.LogInformation($"Fetching CargoType with name: {name}");
            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);

            if (cargoType == null)
            {
                _logger.LogWarning($"CargoType with name: {name} not found.");
            }
            return cargoType;
        }

        public async Task<bool> AddAsync(CargoType cargoType)
        {
            if (cargoType == null)
            {
                _logger.LogError("Attempted to add a null CargoType.");
                throw new ArgumentNullException(nameof(cargoType));
            }

            var isExists = await _context.CargoTypes.AnyAsync(x => x.CargoTypeId == cargoType.CargoTypeId);
            if (!isExists)
            {
                _logger.LogInformation($"Adding new CargoType: {cargoType.Name}");
                await _context.AddAsync(cargoType);
                await _context.SaveChangesAsync();
                return true;
            }

            _logger.LogWarning($"CargoType with ID: {cargoType.CargoTypeId} already exists.");
            return false;
        }

        public async Task<bool> UpdateAsync(string name, decimal Bprice)
        {
            _logger.LogInformation($"Updating CargoType: {name} with new price: {Bprice}");
            var cargoT = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);
            if (cargoT != null)
            {
                cargoT.BasePrice = Bprice;
                await _context.SaveChangesAsync();
                _logger.LogInformation($"CargoType: {name} updated successfully.");
                return true;
            }

            _logger.LogWarning($"CargoType: {name} not found for update.");
            return false;
        }

        public async Task<bool> DeleteAsync(int cargoTypeId)
        {
            _logger.LogInformation($"Deleting CargoType with ID: {cargoTypeId}");
            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);

            if (cargoType != null)
            {
                _context.Remove(cargoType);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"CargoType with ID: {cargoTypeId} deleted successfully.");
                return true;
            }

            _logger.LogWarning($"CargoType with ID: {cargoTypeId} not found for deletion.");
            return false;
        }
    }
}
