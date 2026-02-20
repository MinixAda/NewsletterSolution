using Core.Entities;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    /// <summary>
    /// Interface pour le repository des abonnés.
    /// </summary>
    public interface ISubscriberRepository
    {
        Task<Subscriber> GetByEmailAsync(string email);
        Task AddOrUpdateAsync(Subscriber subscriber);
        Task DeleteAsync(string email);
    }
}