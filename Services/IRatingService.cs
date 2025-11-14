using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public interface IRatingService
    {
        Task<List<Rating>> GetRatingsAsync();
        Task<Rating> GetRatingAsync(int id);
        Task AddRatingAsync(Rating rating);
        Task UpdateRatingAsync(Rating rating);
        Task DeleteRatingAsync(int id);
    }
}
