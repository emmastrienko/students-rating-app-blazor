using Microsoft.EntityFrameworkCore;
using StudentRatingBlazor.Data;
using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly AppDbContext _context;

        public SubjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subject>> GetSubjectsAsync()
        {
            return await _context.Subjects.Include(s => s.Teacher).ToListAsync();
        }

        public async Task<Subject> GetSubjectAsync(int id)
        {
            return await _context.Subjects.Include(s => s.Teacher).FirstOrDefaultAsync(s => s.SubjectId == id);
        }

        public async Task AddSubjectAsync(Subject subject)
        {
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSubjectAsync(Subject subject)
        {
            var existingSubject = await _context.Subjects.FindAsync(subject.SubjectId);
            if (existingSubject != null)
            {
                existingSubject.SubjectName = subject.SubjectName;
                existingSubject.MaxRating = subject.MaxRating;
                existingSubject.TeacherId = subject.TeacherId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteSubjectAsync(int id)
        {
            var subject = await _context.Subjects
                .Include(s => s.Ratings)
                .FirstOrDefaultAsync(s => s.SubjectId == id);
                
            if (subject != null)
            {
                // Remove all related ratings first to avoid foreign key constraint issues
                if (subject.Ratings.Any())
                {
                    _context.Ratings.RemoveRange(subject.Ratings);
                }
                
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
        }
    }
}
