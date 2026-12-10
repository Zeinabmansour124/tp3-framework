using projetTP.ViewModels;

namespace projetTP.Services
{
    public interface IRentalService
    {
        Task<IEnumerable<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);
    }
}