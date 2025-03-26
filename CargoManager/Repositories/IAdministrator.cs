using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAdministrator
{
    Task<bool> RegisterEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeAsync(int employeeId);
    Task<bool> UpdateEmployeeAsync(Employee employee);
    Task<IEnumerable<Employee>> SearchEmployeesAsync(string keyword);
    Task<bool> AddCargoTypeAsync(CargoType cargoType);
    Task<bool> UpdateCargoTypeAsync(int cargoTypeId, int basePrice, string name);
    Task<bool> UpdateCityAsync(string city, decimal price);
}