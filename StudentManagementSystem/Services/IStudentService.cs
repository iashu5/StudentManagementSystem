
using StudentManagementSystem.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagementSystem.Services
{
    public interface IStudentService
    {
        Task<StudentListViewModel> GetStudentsAsync(StudentListViewModel model);
        Task<StudentViewModel> GetStudentByIdAsync(int id);
        Task<bool> CreateStudentAsync(StudentViewModel model);
        Task<bool> UpdateStudentAsync(StudentViewModel model);
        Task<bool> DeleteStudentAsync(int id);
        Task<List<string>> GetAvailableCoursesAsync();
        Task<(bool success, string message, List<StudentViewModel> validStudents, List<string> errors)>
            ImportFromExcelAsync(byte[] fileData);
        Task<byte[]> ExportToExcelAsync(List<StudentViewModel> students);
    }
}