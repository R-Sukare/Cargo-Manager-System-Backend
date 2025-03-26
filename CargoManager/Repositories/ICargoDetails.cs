namespace CargoManager.Repositories
{
    public interface ICargoDetails
    {
        Task<CargoDetails> GetByIdAsync(int cargoDetailsId);
        Task<CargoDetails> GetByOrderIdAsync(int orderId);
        Task<CargoDetails> AddAsync(int cargoOrderId, int productId);
    }
}
