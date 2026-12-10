using projetTP.ViewModels;

namespace projetTP.Services
{
    public interface IRentalService
    {
        Task<IEnumerable<RentalHistoryVm>> GetRentalHistoryAsync(int customerId);
        Task<(bool Success, string Message)> RentMovieAsync(int customerId, int movieId);
    }
}