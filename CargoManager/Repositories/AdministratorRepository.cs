using CargoManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace CargoManager.Repositories
{
    public class AdministratorRepository : IAdministrator
    {

        private readonly CargoManagerDbContext _context;
        public AdministratorRepository(CargoManagerDbContext context)
        {
            _context = context;
        }


        public async Task<bool> RegisterEmployeeAsync(Employee employee)
        {
            bool empAlreadyExists = await _context.Employees.AnyAsync(x => x.Email == employee.Email);
            if (!empAlreadyExists)
            {
                var passwordHasher = new PasswordHasher<Employee>();
                var newEmployee = new Employee()
                {

                    Name = employee.Name,
                    Email = employee.Email,
                    PhoneNumber = employee.PhoneNumber,
                    Position = employee.Position,

                    AdministratorId = employee.AdministratorId
                };

                newEmployee.PasswordHash = passwordHasher.HashPassword(newEmployee, employee.PasswordHash);

                await _context.Employees.AddAsync(newEmployee);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            if (employeeId == 0)
            {
                return false;
            }
            var empAlreadyExists = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == employeeId);
            if (empAlreadyExists != null)
            {
                _context.Employees.Remove(empAlreadyExists);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        { //empId will be available

            var empAlreadyExists = await _context.Employees.FirstOrDefaultAsync(x => x.EmployeeId == employee.EmployeeId);

            if (empAlreadyExists != null)
            {
                empAlreadyExists.Name = employee.Name;

                empAlreadyExists.Position = employee.Position;

                empAlreadyExists.Email = employee.Email;

                empAlreadyExists.PhoneNumber = employee.PhoneNumber;

                await _context.SaveChangesAsync();

                return true;
            }
            return false;
        }
        public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string keyword)
        {
            List<Employee> employees = await _context.Employees.Where(x => x.Name == keyword).ToListAsync();
            return employees;
        }

        public async Task<bool> AddCargoTypeAsync(CargoType cargoType)
        {
            if (cargoType == null)
            {
                throw new ArgumentNullException(nameof(cargoType));
            }
            bool cargoAlreadyExists = await _context.CargoTypes.AnyAsync(x => x.Name == cargoType.Name);
            if (!cargoAlreadyExists)
            {
                await _context.CargoTypes.AddAsync(cargoType);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> UpdateCargoTypeAsync(int cargoTypeId, int basePrice, string name)
        {
            var cargoAlreadyExists = await _context.CargoTypes.FirstOrDefaultAsync(x => x.CargoTypeId == cargoTypeId);
            if (cargoAlreadyExists != null)
            {
                cargoAlreadyExists.BasePrice = basePrice;  //Need to review
                cargoAlreadyExists.Name = name;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<bool> UpdateCityAsync(string city, decimal price)
        {
            var cityAlreadyExists = await _context.Cities.FirstOrDefaultAsync(x => x.Name == city);
            if (cityAlreadyExists != null)
            {
                cityAlreadyExists.Price = price;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}