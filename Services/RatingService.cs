using Microsoft.EntityFrameworkCore;
using StudentRatingBlazor.Data;
using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public class RatingService : IRatingService
    {
        private readonly AppDbContext _context;

        public RatingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Rating>> GetRatingsAsync()
        {
            return await _context.Ratings.Include(r => r.Student).Include(r => r.Subject).ToListAsync();
        }

        public async Task<Rating> GetRatingAsync(int id)
        {
            return await _context.Ratings.Include(r => r.Student).Include(r => r.Subject).FirstOrDefaultAsync(r => r.RatingId == id);
        }

        public async Task AddRatingAsync(Rating rating)
        {
            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRatingAsync(Rating rating)
        {
            var existingRating = await _context.Ratings.FindAsync(rating.RatingId);
            if (existingRating != null)
            {
                existingRating.StudentId = rating.StudentId;
                existingRating.SubjectId = rating.SubjectId;
                existingRating.RatingMonth = rating.RatingMonth;
                existingRating.RatingValue = rating.RatingValue;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteRatingAsync(int id)
        {
            var rating = await _context.Ratings.FindAsync(id);
            if (rating != null)
            {
                _context.Ratings.Remove(rating);
                await _context.SaveChangesAsync();
            }
        }
    }
}
