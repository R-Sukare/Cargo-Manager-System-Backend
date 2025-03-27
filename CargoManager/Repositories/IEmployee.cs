using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmployee
{
    Task<Employee> GetByIdAsync(int employeeId);
    Task<bool> UpdateSelfRecordAsync(int id, string Name, string PhoneNo);
    Task<IEnumerable<Customer>> SearchCustomersAsync(string keyword);
    Task<IEnumerable<CargoOrder>> SearchOrdersAsync(int id);
    Task<IEnumerable<CargoType>> SearchCargoTypesAsync(string keyword);
    Task<IEnumerable<City>> SearchCitiesAsync(string keyword);
    Task<bool> AddCustomerAsync(Customer customer);

}
