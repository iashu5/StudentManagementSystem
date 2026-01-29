using StudentManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagementSystem.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(int id);
        Task<Student> GetByEmailAsync(string email);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
        Task<IEnumerable<Student>> GetFilteredAsync(string searchTerm, string course, string sortBy, string sortOrder);
        Task<(IEnumerable<Student> students, int totalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string searchTerm, string course, string sortBy, string sortOrder);
        Task<IEnumerable<string>> GetDistinctCoursesAsync();
    }
}