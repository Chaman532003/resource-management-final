using Microsoft.EntityFrameworkCore;
using ResourceManagement.Data_Access_Layer.Models;
using ResourceManagement.Data_Access_Layer.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ResourceManagement.Data_Access_Layer.Repositories
{
    public class PayRollRepository : IPayRollRepository
    {
        private readonly ResourceManagementDbContext _context;

        public PayRollRepository(ResourceManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payroll>> GetAllPayRollAsync()
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.ProcessedByNavigation)
                .ToListAsync();
        }

        public async Task<Payroll?> GetPayRollByIdAsync(string payrollId)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.ProcessedByNavigation)
                .FirstOrDefaultAsync(p => p.PayrollId == payrollId);
        }

        public async Task<IEnumerable<Payroll>> GetPayRollByEmployeeIdAsync(string employeeId)
        {
            return await _context.Payrolls
                .Where(p => p.EmployeeId == employeeId)
                .Include(p => p.Employee)
                .ToListAsync();
        }

        public async Task<Payroll> CreatePayRollAsync(Payroll payroll)
        {
            await _context.Payrolls.AddAsync(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task<Payroll?> UpdatePayRollAsync(Payroll payroll)
        {
            var existing = await _context.Payrolls
                .FirstOrDefaultAsync(p => p.PayrollId == payroll.PayrollId);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(payroll);
            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<Payroll?> DeletePayRollAsync(string payrollId)
        {
            var existing = await _context.Payrolls
                .FirstOrDefaultAsync(p => p.PayrollId == payrollId);

            if (existing == null)
                return null;

            _context.Payrolls.Remove(existing);
            await _context.SaveChangesAsync();

            return existing;
        }
    }
}
