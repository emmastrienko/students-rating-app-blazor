using Microsoft.EntityFrameworkCore;
using StudentRatingBlazor.Data;
using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;

        public TeacherService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetTeachersAsync()
        {
            return await _context.Teachers.Include(t => t.Subjects).ToListAsync();
        }

        public async Task<Teacher> GetTeacherAsync(int id)
        {
            return await _context.Teachers.Include(t => t.Subjects).FirstOrDefaultAsync(t => t.TeacherId == id);
        }

        public async Task AddTeacherAsync(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTeacherAsync(Teacher teacher)
        {
            var existingTeacher = await _context.Teachers.FindAsync(teacher.TeacherId);
            if (existingTeacher != null)
            {
                existingTeacher.FirstName = teacher.FirstName;
                existingTeacher.LastName = teacher.LastName;
                existingTeacher.MiddleName = teacher.MiddleName;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteTeacherAsync(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.Subjects)
                .FirstOrDefaultAsync(t => t.TeacherId == id);
                
            if (teacher != null)
            {
                // Check if teacher has subjects assigned
                if (teacher.Subjects.Any())
                {
                    throw new InvalidOperationException($"Cannot delete teacher {teacher.FirstName} {teacher.LastName} because they have subjects assigned. Please reassign subjects to another teacher first.");
                }
                
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
        }
    }
}
