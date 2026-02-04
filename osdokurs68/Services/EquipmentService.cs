using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class EquipmentService
    {
        private readonly OsdocorpContext _context;

        public EquipmentService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Equipment>> GetAllAsync()
        {
            return await _context.Equipment.ToListAsync(); // Работаем с DbSet<Equipment>
        }

        public async Task<Equipment> GetByIdAsync(int id)
        {
            return await _context.Equipment.FindAsync(id); // Работаем с DbSet<Equipment>
        }

        public async Task<bool> AddAsync(Equipment equipment)
        {
            if (equipment == null) return false;
            try
            {
                _context.Equipment.Add(equipment); // Работаем с DbSet<Equipment>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Equipment equipment)
        {
            if (equipment == null) return false;
            try
            {
                _context.Entry(equipment).State = EntityState.Modified; // Работаем с DbSet<Equipment>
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
                var equipment = await _context.Equipment.FindAsync(id); // Работаем с DbSet<Equipment>
                if (equipment != null)
                {
                    _context.Equipment.Remove(equipment); // Работаем с DbSet<Equipment>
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