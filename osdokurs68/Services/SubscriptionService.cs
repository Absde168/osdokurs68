using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class SubscriptionService
    {
        private readonly OsdocorpContext _context;

        public SubscriptionService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Subscription>> GetAllAsync()
        {
            return await _context.Subscriptions.ToListAsync(); // Работаем с DbSet<Subscription>
        }

        public async Task<Subscription> GetByIdAsync(int id)
        {
            return await _context.Subscriptions.FindAsync(id); // Работаем с DbSet<Subscription>
        }

        public async Task<bool> AddAsync(Subscription subscription)
        {
            if (subscription == null) return false;
            try
            {
                _context.Subscriptions.Add(subscription); // Работаем с DbSet<Subscription>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Subscription subscription)
        {
            if (subscription == null) return false;
            try
            {
                _context.Entry(subscription).State = EntityState.Modified; // Работаем с DbSet<Subscription>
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
                var subscription = await _context.Subscriptions.FindAsync(id); // Работаем с DbSet<Subscription>
                if (subscription != null)
                {
                    _context.Subscriptions.Remove(subscription); // Работаем с DbSet<Subscription>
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