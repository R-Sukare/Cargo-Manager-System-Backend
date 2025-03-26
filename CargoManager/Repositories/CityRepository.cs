using CargoManager.Models;
using CargoManager.Repositories;
using Microsoft.EntityFrameworkCore;



namespace CargoManager.Repositories
{
    public class CityRepository : ICity
    {
        private readonly CargoManagerDbContext _context;

        public CityRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public async Task<City> GetByIdAsync(int cityId)
        {
            var cityById = await _context.Cities.FirstOrDefaultAsync(p => p.CityId == cityId);
            if (cityById == null)
            {
                return new City();
            }
            return cityById;
        }

        public async Task<City> GetCityByNameAsync(string cityName)
        {
            var cityByName = await _context.Cities.FirstOrDefaultAsync(p => p.Name == cityName);
            if (cityByName == null)
            {
                return new City();
            }
            return cityByName;
        }

        public async Task<IEnumerable<City>> GetAllAsync()
        {
            return await _context.Cities.ToListAsync();
        }
        public async Task<IEnumerable<City>> GetCitiesByStateAsync(string state)
        {
            var cities = await _context.Cities
                        .Where(p => p.State.ToLower() == state.ToLower()) //For Case-InSensitive
                        .ToListAsync();
            return cities;
        }

        public async Task<IEnumerable<City>> SearchCitiesAsync(string query)
        {
            return await _context.Cities
                .Where(c => c.Name.ToLower().Contains(query.ToLower())) // Match substring
                .Take(5) // Limit to 5 results
                .ToListAsync();
        }
        public async Task<bool> AddAsync(City city)
        {
            if (city == null)
                return false;
            await _context.Cities.AddAsync(city);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateCityAsync(City updatedCity)
        {
            var city = await _context.Cities.FirstOrDefaultAsync(x => x.CityId == updatedCity.CityId);

            if (city != null)
            {
                city.Name = updatedCity.Name;
                city.Price = updatedCity.Price;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteAsync(string city)
        {
            var cityAlreadyExists = await _context.Cities.FirstOrDefaultAsync(x => x.Name == city);
            if (cityAlreadyExists != null)
            {
                _context.Cities.Remove(cityAlreadyExists);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}