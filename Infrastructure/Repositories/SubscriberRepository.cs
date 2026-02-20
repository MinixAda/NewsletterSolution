using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    // Implémentation du repository des abonnés.
   
    public class SubscriberRepository : ISubscriberRepository
    {
        private readonly AppDbContext _context;

        public SubscriberRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Subscriber> GetByEmailAsync(string email)
        {
            return await _context.Subscribers
                .Include(s => s.Subscriptions)
                .FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task AddOrUpdateAsync(Subscriber subscriber)
        {
            if (subscriber.Id == Guid.Empty)
                _context.Subscribers.Add(subscriber);
            else
                _context.Subscribers.Update(subscriber);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string email)
        {
            var subscriber = await GetByEmailAsync(email);
            if (subscriber != null)
            {
                _context.Subscribers.Remove(subscriber);
                await _context.SaveChangesAsync();
            }
        }
    }
}