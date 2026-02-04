using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class PaymentService
    {
        private readonly OsdocorpContext _context;

        public PaymentService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments.ToListAsync(); // Работаем с DbSet<Payment>
        }

        public async Task<Payment> GetByIdAsync(int id)
        {
            return await _context.Payments.FindAsync(id); // Работаем с DbSet<Payment>
        }

        public async Task<bool> AddAsync(Payment payment)
        {
            if (payment == null) return false;
            try
            {
                _context.Payments.Add(payment); // Работаем с DbSet<Payment>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Payment payment)
        {
            if (payment == null) return false;
            try
            {
                _context.Entry(payment).State = EntityState.Modified; // Работаем с DbSet<Payment>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id) // Удаляем по ID
        {
            try
            {
                var payment = await _context.Payments.FindAsync(id); // Работаем с DbSet<Payment>
                if (payment != null)
                {
                    _context.Payments.Remove(payment); // Работаем с DbSet<Payment>
                    await _context.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}