using CargoManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CargoManager.Repositories
{
    public class GatePassRepository : IGatePass
    {

        private readonly CargoManagerDbContext _context;

        public GatePassRepository(CargoManagerDbContext context)
        {
            _context = context;
        }

        public GatePassRepository() { }

        public async Task<GatePass> GetByIdAsync(int gatePassId)
        {

            var result = await _context.GatePasses.FirstOrDefaultAsync(x => x.GatePassId == gatePassId);
            if (result == null)
            {
                return new GatePass();
            }
            return result;
        }
        public async Task<IEnumerable<GatePass>> GetGatePassesByOrderIdAsync(int orderId)
        {
            var passesById = await _context.GatePasses
                                .Where(x => x.CargoOrderId == orderId)
                                .ToListAsync();

            return passesById;
        }
        public async Task<bool> AddAsync(GatePass gatePass)
        {
            if (gatePass == null) { return false; }
            _context.GatePasses.Add(gatePass);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> MarkGatePassInAsync(int gatePassId)
        {
            var gatePass = await _context.GatePasses.FirstOrDefaultAsync(gp => gp.GatePassId == gatePassId);
            if (gatePass == null) return false;

            gatePass.IsIn = true;
            gatePass.IssuedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkGatePassOutAsync(int gatePassId)
        {
            var gatePass = await _context.GatePasses.FirstOrDefaultAsync(gp => gp.GatePassId == gatePassId);
            if (gatePass == null) return false;

            gatePass.IsOut = true;
            gatePass.IssuedAt = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}