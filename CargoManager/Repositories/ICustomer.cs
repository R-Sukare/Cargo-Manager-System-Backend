using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

public interface ICustomer
{
    Task<Customer> GetByIdAsync(int customerId);
    Task<bool> UpdateCustomerAsync(Customer customer);
    Task<IEnumerable<CargoOrder>> GetCustomerOrdersAsync(int customerId);
    Task<List<Customer>> GetCustomersAsync();

}
