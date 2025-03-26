using Microsoft.EntityFrameworkCore;
using ProductMicroServices.Models;

namespace ProductMicroServices.Repository
{
    public class ProductRepository : IProduct
    {

        private readonly CargoManagerDbContext _context;

        public ProductRepository(CargoManagerDbContext context)
        {
            _context = context;
        }
        public async Task<Product> GetByIdAsync(int productId)
        {
            var productById = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (productById == null)
            {
                return new Product();
            }
            return productById;
        }
        public async Task<IEnumerable<Product>> GetProductsByOrderIdAsync(int orderId)
        {
            var getProductsById = await _context.Products.Where(p => p.CargoOrderId == orderId).ToListAsync();

            return getProductsById;
        }
        public async Task<bool> AddAsync(Product product)
        {
            if (product == null)
                return false;
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }
            var existingProduct = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == product.ProductId);
            if (existingProduct == null)
            {
                return false;
            }
            existingProduct = product;
            return true;
        }
        public async Task<bool> DeleteAsync(int productId)
        {
            if (productId == 0)
            {
                return false;
            }
            var productAlreadyExists = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == productId);
            if (productAlreadyExists != null)
            {
                _context.Products.Remove(productAlreadyExists);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
