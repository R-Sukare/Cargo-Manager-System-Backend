namespace CargoManager.Repositories
{
    public interface IGatePass
    {
        Task<GatePass> GetByIdAsync(int gatePassId);
        Task<IEnumerable<GatePass>> GetGatePassesByOrderIdAsync(int orderId);
        Task<bool> AddAsync(GatePass gatePass);
        Task<bool> MarkGatePassInAsync(int gatePassId);
        Task<bool> MarkGatePassOutAsync(int gatePassId);
    }
}
