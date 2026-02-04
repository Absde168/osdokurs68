using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class ScheduleService
    {
        private readonly OsdocorpContext _context;

        public ScheduleService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Schedule>> GetAllAsync()
        {
            return await _context.Schedules.ToListAsync(); // Работаем с DbSet<Schedule>
        }

        public async Task<Schedule> GetByIdAsync(int id)
        {
            return await _context.Schedules.FindAsync(id); // Работаем с DbSet<Schedule>
        }

        public async Task<bool> AddAsync(Schedule schedule)
        {
            if (schedule == null) return false;
            try
            {
                _context.Schedules.Add(schedule); // Работаем с DbSet<Schedule>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Schedule schedule)
        {
            if (schedule == null) return false;
            try
            {
                _context.Entry(schedule).State = EntityState.Modified; // Работаем с DbSet<Schedule>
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
                var schedule = await _context.Schedules.FindAsync(id); // Работаем с DbSet<Schedule>
                if (schedule != null)
                {
                    _context.Schedules.Remove(schedule); // Работаем с DbSet<Schedule>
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