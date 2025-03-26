using CargoManager.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CargoManager.Repositories
{
    public class CustomerRepository: ICustomer
    {
        private readonly CargoManagerDbContext _context;
        public CustomerRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> GetByIdAsync(int customerId){
            var customerById = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == customerId);
            if (customerById == null)
                return new Customer();
            return customerById;
        }
        public async Task<bool> UpdateCustomerAsync( Customer customer){
            if(customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }
            var existingCustomer = await _context.Customers.FirstOrDefaultAsync(x => x.CustomerId == customer.CustomerId);
            if(existingCustomer == null)
            {
                return false;
            }
        //    existingCustomer.CustomerId = customer.CustomerId;
            existingCustomer.Name = customer.Name;
            existingCustomer.Email = customer.Email;
            existingCustomer.PhoneNumber = customer.PhoneNumber;
            

           await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<CargoOrder>> GetCustomerOrdersAsync(int customerId){
            var customerOrderById = await _context.CargoOrders.Where(x => x.CustomerId == customerId).ToListAsync();
            return customerOrderById;
        }

        public async Task<List<Customer>> GetCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }
    }
}
