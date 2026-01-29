
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> GetByEmailAsync(string email)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task AddAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            student.UpdatedAt = DateTime.UtcNow;
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await GetByIdAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Students.AnyAsync(s => s.Id == id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            if (excludeId.HasValue)
            {
                return await _context.Students.AnyAsync(s => s.Email == email && s.Id != excludeId.Value);
            }
            return await _context.Students.AnyAsync(s => s.Email == email);
        }

        public async Task<IEnumerable<Student>> GetFilteredAsync(string searchTerm, string course, string sortBy, string sortOrder)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Name.Contains(searchTerm) || s.Email.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(course))
            {
                query = query.Where(s => s.Course == course);
            }

            query = sortBy?.ToLower() switch
            {
                "dateofbirth" => sortOrder == "desc"
                    ? query.OrderByDescending(s => s.DateOfBirth)
                    : query.OrderBy(s => s.DateOfBirth),
                _ => sortOrder == "desc"
                    ? query.OrderByDescending(s => s.Name)
                    : query.OrderBy(s => s.Name)
            };

            return await query.ToListAsync();
        }

        public async Task<(IEnumerable<Student> students, int totalCount)> GetPaginatedAsync(
            int pageNumber, int pageSize, string searchTerm, string course, string sortBy, string sortOrder)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Name.Contains(searchTerm) || s.Email.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(course))
            {
                query = query.Where(s => s.Course == course);
            }

            query = sortBy?.ToLower() switch
            {
                "dateofbirth" => sortOrder == "desc"
                    ? query.OrderByDescending(s => s.DateOfBirth)
                    : query.OrderBy(s => s.DateOfBirth),
                _ => sortOrder == "desc"
                    ? query.OrderByDescending(s => s.Name)
                    : query.OrderBy(s => s.Name)
            };

            var totalCount = await query.CountAsync();
            var students = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (students, totalCount);
        }

        public async Task<IEnumerable<string>> GetDistinctCoursesAsync()
        {
            return await _context.Students
                .Select(s => s.Course)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
    }
}