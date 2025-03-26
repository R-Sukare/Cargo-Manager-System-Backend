namespace ProductMicroServices.Repository
{
    public interface IProduct
    {
        Task<Product> GetByIdAsync(int productId);
        Task<IEnumerable<Product>> GetProductsByOrderIdAsync(int orderId);
        Task<bool> AddAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int productId);
    }
}
