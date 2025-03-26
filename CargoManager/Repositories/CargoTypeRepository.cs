using CargoManager.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace CargoManager.Repositories
{
    public class CargoTypeRepository: ICargoType
    {
        private readonly CargoManagerDbContext _context;

        public CargoTypeRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public async Task<CargoType> GetByIdAsync(int cargoTypeId){
            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);
            return cargoType;
        }
        public async Task<IEnumerable<CargoType>> GetAllAsync(){
            return await _context.CargoTypes.ToListAsync();
        }
        public async Task<CargoType> GetByNameAsync(string name){
            var cargoType = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);
            return cargoType;
        }
        public async Task<bool> AddAsync(CargoType cargoType){
            if (cargoType == null)
            {
                throw new ArgumentNullException(nameof(cargoType));
            }
            var isExists = await _context.CargoTypes.AnyAsync(x => x.CargoTypeId == cargoType.CargoTypeId);
            if (!isExists)
            {
                await _context.AddAsync(cargoType);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> UpdateAsync(string name, decimal Bprice)
        {
            if (String.IsNullOrEmpty(name))
            {
                return false;
            }
            var cargoT = await _context.CargoTypes.FirstOrDefaultAsync(x => x.Name == name);
            if (cargoT != null)
            {
                cargoT.BasePrice = Bprice;
                return true;
            }
            return false;
        }
        public async Task<bool> DeleteAsync(int cargoTypeId)
        {
            var isExists = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);
            if (isExists != null)
            {
                _context.Remove(isExists);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
