using CargoManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CargoManager.Repositories
{
    public class EmployeeRepository : IEmployee
    {
        private readonly CargoManagerDbContext _context;
        public EmployeeRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public async Task<Employee> GetByIdAsync(int employeeId)
        {
            if (employeeId == 0)
            {
                return new Employee();
            }
            var employeeById = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == employeeId);
            if (employeeById != null)
                return employeeById;
            return new Employee();
        }
        public async Task<bool> UpdateSelfRecordAsync(int id, string Name, string PhoneNo)
        {
            //if (employee == null)
            //{
            //    throw new ArgumentNullException(nameof(employee));
            //}
            var empAlreadyExists = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == id);
            if (empAlreadyExists != null)
            {

                empAlreadyExists.Name = Name;
                empAlreadyExists.PhoneNumber = PhoneNo;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<IEnumerable<Customer>> SearchCustomersAsync(string name)
        {

            var customerByName = await _context.Customers.Where(x => x.Name == name).ToListAsync();
            return customerByName;
        }
        public async Task<IEnumerable<CargoOrder>> SearchOrdersAsync(int id)
        {
            var cargoOrderById = await _context.CargoOrders.Where(x => x.CargoOrderId == id).ToListAsync();
            return cargoOrderById;
        }
        public async Task<IEnumerable<CargoType>> SearchCargoTypesAsync(string name)
        {
            var cargoTypeByName = await _context.CargoTypes.Where(x => x.Name == name).ToListAsync();
            return cargoTypeByName;
        }
        public async Task<IEnumerable<City>> SearchCitiesAsync(string name)
        {
            var citiesByName = await _context.Cities.Where(x => x.Name == name).ToListAsync();
            return citiesByName;
        }
        public async Task<bool> ChangeOutOfSourceGatePass(GatePass gatePass)
        {
            foreach (var it in _context.GatePasses)
            {
                if (it.CargoOrderId == gatePass.CargoOrderId && it.GatePassType == "Source")
                {
                    it.IsOut = true;
                    return true;
                }
            }
            return false;
        }
        public async Task<bool> ChangeInDestinationGatePass(GatePass gatePass)
        {
            foreach (var it in _context.GatePasses)
            {
                if (it.CargoOrderId == gatePass.CargoOrderId && it.GatePassType == "Destination")
                {
                    it.IsIn = true;
                    return true;
                }
            }
            return false;
        }
        public async Task<bool> ChangeOutOfDestinationGatePass(GatePass gatePass)
        {
            foreach (var it in _context.GatePasses)
            {
                if (it.CargoOrderId == gatePass.CargoOrderId && it.GatePassType == "Destination")
                {
                    it.IsOut = true;
                    return true;
                }
            }
            return false;
        }
        //public async Task<bool> AddCustomerAsync(Customer customer)
        //{

        //    var passwordHasher = new PasswordHasher<Customer>();
        //    customer.PasswordHash = passwordHasher.HashPassword(customer, password);

        //    _context.Customers.Add(customer);
        //    await _context.SaveChangesAsync();
        //    return true;
        //}

        public async Task<bool> AddCustomerAsync(Customer customer)
        {
            bool customerAlreadyExists = await _context.Customers.AnyAsync(x => x.Email == customer.Email);
            if (!customerAlreadyExists)
            {
                var passwordHasher = new PasswordHasher<Customer>();
                var newCustomer = new Customer()
                {
                    Name = customer.Name,
                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber
                };

                newCustomer.PasswordHash = passwordHasher.HashPassword(newCustomer, customer.PasswordHash);

                await _context.Customers.AddAsync(newCustomer);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

    }
}