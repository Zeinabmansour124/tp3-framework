using projetTP.Models;

namespace projetTP.Repositories
{
    public interface IRentalRepository : IGenericRepository<Rental>
    {
        Task<IEnumerable<Rental>> GetByCustomerIdAsync(int customerId);
    }
}