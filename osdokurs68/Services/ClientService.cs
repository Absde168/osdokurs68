using Microsoft.EntityFrameworkCore;
using osdokurs68.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace osdokurs68.Services
{
    public class ClientService
    {
        private readonly  OsdocorpContext _context; // Предполагаем, что AppDbContext внедряется

        public ClientService(OsdocorpContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Client>> GetAllAsync()
        {
            return await _context.Clients.ToListAsync(); // Работаем с DbSet<Client>
        }

        public async Task<Client> GetByIdAsync(int id)
        {
            return await _context.Clients.FindAsync(id); // Работаем с DbSet<Client>
        }

        public async Task<bool> AddAsync(Client client)
        {
            if (client == null) return false;
            try
            {
                _context.Clients.Add(client); // Работаем с DbSet<Client>
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(Client client)
        {
            if (client == null) return false;
            try
            {
                _context.Entry(client).State = EntityState.Modified; // Работаем с DbSet<Client>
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
                var client = await _context.Clients.FindAsync(id); // Работаем с DbSet<Client>
                if (client != null)
                {
                    _context.Clients.Remove(client); // Работаем с DbSet<Client>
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