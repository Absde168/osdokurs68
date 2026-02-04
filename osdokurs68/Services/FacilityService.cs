using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class FacilityService
    {
        private readonly OsdocorpContext _context;

        public FacilityService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Facility>> GetAllAsync()
        {
            return await _context.Facilities.ToListAsync(); // Работаем с DbSet<Facility>
        }

        public async Task<Facility> GetByIdAsync(int id)
        {
            return await _context.Facilities.FindAsync(id); // Работаем с DbSet<Facility>
        }

        public async Task<bool> AddAsync(Facility facility)
        {
            if (facility == null) return false;
            try
            {
                _context.Facilities.Add(facility); // Работаем с DbSet<Facility>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Facility facility)
        {
            if (facility == null) return false;
            try
            {
                _context.Entry(facility).State = EntityState.Modified; // Работаем с DbSet<Facility>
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
                var facility = await _context.Facilities.FindAsync(id); // Работаем с DbSet<Facility>
                if (facility != null)
                {
                    _context.Facilities.Remove(facility); // Работаем с DbSet<Facility>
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