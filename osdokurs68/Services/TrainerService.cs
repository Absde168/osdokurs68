using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class TrainerService
    {
        private readonly OsdocorpContext _context;

        public TrainerService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Trainer>> GetAllAsync()
        {
            return await _context.Trainers.ToListAsync(); // Работаем с DbSet<Trainer>
        }

        public async Task<Trainer> GetByIdAsync(int id)
        {
            return await _context.Trainers.FindAsync(id); // Работаем с DbSet<Trainer>
        }

        public async Task<bool> AddAsync(Trainer trainer)
        {
            if (trainer == null) return false;
            try
            {
                _context.Trainers.Add(trainer); // Работаем с DbSet<Trainer>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Trainer trainer)
        {
            if (trainer == null) return false;
            try
            {
                _context.Entry(trainer).State = EntityState.Modified; // Работаем с DbSet<Trainer>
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
                var trainer = await _context.Trainers.FindAsync(id); // Работаем с DbSet<Trainer>
                if (trainer != null)
                {
                    _context.Trainers.Remove(trainer); // Работаем с DbSet<Trainer>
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