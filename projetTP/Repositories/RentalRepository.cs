using Microsoft.EntityFrameworkCore;
using projetTP.Models;

namespace projetTP.Repositories
{
    public class RentalRepository : GenericRepository<Rental, RentalDbContext>, IRentalRepository
    {
        public RentalRepository(RentalDbContext context) : base(context) { }

        public async Task<IEnumerable<Rental>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbSet.Where(r => r.CustomerId == customerId)
                               .AsNoTracking()
                               .ToListAsync();
        }
    }
}