using Microsoft.EntityFrameworkCore;
using StudentRatingBlazor.Data;
using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetStudentsAsync()
        {
            return await _context.Students.Include(s => s.Ratings).ToListAsync();
        }

        public async Task<Student> GetStudentAsync(int id)
        {
            return await _context.Students.Include(s => s.Ratings).FirstOrDefaultAsync(s => s.StudentId == id);
        }

        public async Task AddStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            var existingStudent = await _context.Students.FindAsync(student.StudentId);
            if (existingStudent != null)
            {
                existingStudent.FirstName = student.FirstName;
                existingStudent.LastName = student.LastName;
                existingStudent.MiddleName = student.MiddleName;
                existingStudent.Address = student.Address;
                existingStudent.Phone = student.Phone;
                existingStudent.BirthDate = student.BirthDate;
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.Students
                .Include(s => s.Ratings)
                .FirstOrDefaultAsync(s => s.StudentId == id);
                
            if (student != null)
            {
                // Remove all related ratings first to avoid foreign key constraint issues
                if (student.Ratings.Any())
                {
                    _context.Ratings.RemoveRange(student.Ratings);
                }
                
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }
}
