using osdokurs68.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class GroupService
    {
        private readonly OsdocorpContext _context;

        public GroupService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await _context.Groups.ToListAsync(); // Работаем с DbSet<Group>
        }

        public async Task<Group> GetByIdAsync(int number) // Предполагаем, что PK - GroupNumber
        {
            return await _context.Groups.FindAsync(number); // Работаем с DbSet<Group>
        }

        public async Task<bool> AddAsync(Group group)
        {
            if (group == null) return false;
            try
            {
                _context.Groups.Add(group); // Работаем с DbSet<Group>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Group group)
        {
            if (group == null) return false;
            try
            {
                _context.Entry(group).State = EntityState.Modified; // Работаем с DbSet<Group>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int number) // Удаляем по GroupNumber
        {
            try
            {
                var group = await _context.Groups.FindAsync(number); // Работаем с DbSet<Group>
                if (group != null)
                {
                    _context.Groups.Remove(group); // Работаем с DbSet<Group>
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