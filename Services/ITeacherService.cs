using StudentRatingBlazor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentRatingBlazor.Services
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetTeachersAsync();
        Task<Teacher> GetTeacherAsync(int id);
        Task AddTeacherAsync(Teacher teacher);
        Task UpdateTeacherAsync(Teacher teacher);
        Task DeleteTeacherAsync(int id);
    }
}
