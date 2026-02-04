using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class ExerciseService
    {
        private readonly OsdocorpContext _context;

        public ExerciseService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Exercise>> GetAllAsync()
        {
            return await _context.Exercises.ToListAsync(); // Работаем с DbSet<Exercise>
        }

        public async Task<Exercise> GetByIdAsync(string name) // Предполагаем, что PK - строка
        {
            return await _context.Exercises.FindAsync(name); // Работаем с DbSet<Exercise>
        }

        public async Task<bool> AddAsync(Exercise exercise)
        {
            if (exercise == null) return false;
            try
            {
                _context.Exercises.Add(exercise); // Работаем с DbSet<Exercise>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Exercise exercise)
        {
            if (exercise == null) return false;
            try
            {
                _context.Entry(exercise).State = EntityState.Modified; // Работаем с DbSet<Exercise>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string name) // Удаляем по строковому ID
        {
            try
            {
                var exercise = await _context.Exercises.FindAsync(name); // Работаем с DbSet<Exercise>
                if (exercise != null)
                {
                    _context.Exercises.Remove(exercise); // Работаем с DbSet<Exercise>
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