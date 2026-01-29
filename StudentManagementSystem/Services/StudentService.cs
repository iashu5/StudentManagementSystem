using ClosedXML.Excel;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;
using StudentManagementSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<StudentListViewModel> GetStudentsAsync(StudentListViewModel model)
        {
            var (students, totalCount) = await _studentRepository.GetPaginatedAsync(model.CurrentPage,model.PageSize,model.SearchTerm,model.SelectedCourse,model.SortBy,model.SortOrder );

            var studentViewModels = students.Select(MapToViewModel).ToList();
            var availableCourses = await _studentRepository.GetDistinctCoursesAsync();

            return new StudentListViewModel
            {
                Students = studentViewModels,
                SearchTerm = model.SearchTerm,
                SelectedCourse = model.SelectedCourse,
                AvailableCourses = availableCourses.ToList(),
                SortBy = model.SortBy,
                SortOrder = model.SortOrder,
                CurrentPage = model.CurrentPage,
                TotalPages = (int)Math.Ceiling(totalCount / (double)model.PageSize),
                PageSize = model.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<StudentViewModel> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            return student == null ? null : MapToViewModel(student);
        }

        public async Task<bool> CreateStudentAsync(StudentViewModel model)
        {
            if (await _studentRepository.EmailExistsAsync(model.Email))
            {
                return false;
            }

            var student = MapToModel(model);
            await _studentRepository.AddAsync(student);
            return true;
        }

        public async Task<bool> UpdateStudentAsync(StudentViewModel model)
        {
            if (await _studentRepository.EmailExistsAsync(model.Email, model.Id))
            {
                return false;
            }

            var student = await _studentRepository.GetByIdAsync(model.Id);
            if (student == null) return false;

            student.Name = model.Name;
            student.Email = model.Email;
            student.DateOfBirth = model.DateOfBirth;
            student.Course = model.Course;
            student.MobileNumber = model.MobileNumber;

            await _studentRepository.UpdateAsync(student);
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            if (!await _studentRepository.ExistsAsync(id))
            {
                return false;
            }

            await _studentRepository.DeleteAsync(id);
            return true;
        }

        public async Task<List<string>> GetAvailableCoursesAsync()
        {
            var courses = await _studentRepository.GetDistinctCoursesAsync();
            return courses.ToList();
        }

        public async Task<(bool success, string message, List<StudentViewModel> validStudents, List<string> errors)>  ImportFromExcelAsync(byte[] fileData)
        {
            var errors = new List<string>();
            var validStudents = new List<StudentViewModel>();

            try
            {
                using var stream = new MemoryStream(fileData);
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().Skip(1); // Skip header

                int rowNumber = 2;
                foreach (var row in rows)
                {
                    try
                    {
                        var student = new StudentViewModel
                        {
                            Name = row.Cell(1).GetString().Trim(),
                            Email = row.Cell(2).GetString().Trim(),
                            DateOfBirth = row.Cell(3).GetDateTime(),
                            Course = row.Cell(4).GetString().Trim(),
                            MobileNumber = row.Cell(5).GetString().Trim()
                        };

                        // Validate
                        var validationResults = ValidateStudent(student);
                        if (validationResults.Any())
                        {
                            errors.Add($"Row {rowNumber}: {string.Join(", ", validationResults)}");
                        }
                        else if (await _studentRepository.EmailExistsAsync(student.Email))
                        {
                            errors.Add($"Row {rowNumber}: Email already exists");
                        }
                        else
                        {
                            validStudents.Add(student);
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Row {rowNumber}: Invalid data format - {ex.Message}");
                    }
                    rowNumber++;
                }

                if (validStudents.Any())
                {
                    foreach (var student in validStudents)
                    {
                        await CreateStudentAsync(student);
                    }
                }

                return (true, $"Imported {validStudents.Count} students. {errors.Count} errors found.", validStudents, errors);
            }
            catch (Exception ex)
            {
                return (false, $"Error processing Excel file: {ex.Message}", null, errors);
            }
        }

        public async Task<byte[]> ExportToExcelAsync(List<StudentViewModel> students)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Students");

            // Header
            worksheet.Cell(1, 1).Value = "Name";
            worksheet.Cell(1, 2).Value = "Email";
            worksheet.Cell(1, 3).Value = "Date of Birth";
            worksheet.Cell(1, 4).Value = "Course";
            worksheet.Cell(1, 5).Value = "Mobile Number";

            // Style header
            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            // Data
            int row = 2;
            foreach (var student in students)
            {
                worksheet.Cell(row, 1).Value = student.Name;
                worksheet.Cell(row, 2).Value = student.Email;
                worksheet.Cell(row, 3).Value = student.DateOfBirth;
                worksheet.Cell(row, 4).Value = student.Course;
                worksheet.Cell(row, 5).Value = student.MobileNumber;
                row++;
            }

            // Auto fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private List<string> ValidateStudent(StudentViewModel student)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(student.Name))
                errors.Add("Name is required");

            if (string.IsNullOrWhiteSpace(student.Email) || !IsValidEmail(student.Email))
                errors.Add("Valid email is required");

            if (student.DateOfBirth > DateTime.Now.AddYears(-10))
                errors.Add("Student must be at least 10 years old");

            if (string.IsNullOrWhiteSpace(student.Course))
                errors.Add("Course is required");

            if (string.IsNullOrWhiteSpace(student.MobileNumber) ||
                !System.Text.RegularExpressions.Regex.IsMatch(student.MobileNumber, @"^[0-9]{10}$"))
                errors.Add("Valid 10-digit mobile number is required");

            return errors;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private StudentViewModel MapToViewModel(Student student)
        {
            return new StudentViewModel
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth,
                Course = student.Course,
                MobileNumber = student.MobileNumber
            };
        }

        private Student MapToModel(StudentViewModel model)
        {
            return new Student
            {
                Id = model.Id,
                Name = model.Name,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth,
                Course = model.Course,
                MobileNumber = model.MobileNumber
            };
        }
    }
}