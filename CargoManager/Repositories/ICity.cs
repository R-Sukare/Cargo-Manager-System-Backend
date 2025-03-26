using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace CargoManager.Repositories
{
    public interface ICity
    {
        Task<City> GetByIdAsync(int cityId);
        Task<IEnumerable<City>> GetAllAsync();
        Task<City> GetCityByNameAsync(string cityName);
        Task<IEnumerable<City>> GetCitiesByStateAsync(string state);
        Task<IEnumerable<City>> SearchCitiesAsync(string query);
        Task<bool> AddAsync(City city);
        Task<bool> UpdateCityAsync(City city);
        Task<bool> DeleteAsync(string city);
    }
}