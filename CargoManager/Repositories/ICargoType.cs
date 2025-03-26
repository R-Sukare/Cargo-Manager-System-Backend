namespace CargoManager.Repositories
{
    public interface ICargoType
    {
        Task<CargoType> GetByIdAsync(int cargoTypeId);
        Task<IEnumerable<CargoType>> GetAllAsync();
        Task<CargoType> GetByNameAsync(string name);
        Task<bool> AddAsync(CargoType cargoType);
        Task<bool> UpdateAsync(string name, decimal Bprice);
        Task<bool> DeleteAsync(int cargoTypeId);
    }
}
