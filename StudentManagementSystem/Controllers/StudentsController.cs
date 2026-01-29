
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagementSystem.Services;
using StudentManagementSystem.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: Students
        public async Task<IActionResult> Index(StudentListViewModel model)
        {
            model = await _studentService.GetStudentsAsync(model);
            ViewBag.Courses = new SelectList(await _studentService.GetAvailableCoursesAsync());
            return View(model);
        }

        // GET: Students/Create
        public async Task<IActionResult> Create()
        {
            var courses = await _studentService.GetAvailableCoursesAsync();
            ViewBag.Courses = new SelectList(courses);
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _studentService.CreateStudentAsync(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "Student created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("Email", "Email already exists");
            }

            var courses = await _studentService.GetAvailableCoursesAsync();
            ViewBag.Courses = new SelectList(courses);
            return View(model);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var courses = await _studentService.GetAvailableCoursesAsync();
            ViewBag.Courses = new SelectList(courses);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await _studentService.UpdateStudentAsync(model);
                if (result)
                {
                    TempData["SuccessMessage"] = "Student updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("Email", "Email already exists");
            }

            var courses = await _studentService.GetAvailableCoursesAsync();
            ViewBag.Courses = new SelectList(courses);
            return View(model);
        }

        // POST: Students/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Student not found!";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Students/Import
        public IActionResult Import()
        {
            return View();
        }

        // POST: Students/Import
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file");
                return View();
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "Only .xlsx files are allowed");
                return View();
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var fileData = stream.ToArray();

            var (success, message, validStudents, errors) = await _studentService.ImportFromExcelAsync(fileData);

            ViewBag.Message = message;
            ViewBag.Errors = errors;
            ViewBag.ValidCount = validStudents?.Count ?? 0;

            if (success)
            {
                TempData["SuccessMessage"] = message;
            }
            else
            {
                TempData["ErrorMessage"] = message;
            }

            return View();
        }

        // POST: Students/Export
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Export(string searchTerm, string selectedCourse)
        {
            var model = new StudentListViewModel
            {
                SearchTerm = searchTerm,
                SelectedCourse = selectedCourse
            };

            var result = await _studentService.GetStudentsAsync(model);
            var excelData = await _studentService.ExportToExcelAsync(result.Students);

            return File(excelData,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Students_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }

        // POST: Students/BulkDelete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BulkDelete([FromBody] int[] selectedStudents)
        {
            if (selectedStudents == null || selectedStudents.Length == 0)
            {
                TempData["ErrorMessage"] = "No students selected for deletion";
                return RedirectToAction(nameof(Index));
            }

            int deletedCount = 0;
            foreach (var id in selectedStudents)
            {
                if (await _studentService.DeleteStudentAsync(id))
                {
                    deletedCount++;
                }
            }
            TempData["SuccessMessage"] = "Student deleted successfully!";
            TempData["SuccessMessage"] = $"Successfully deleted {deletedCount} student(s)";
            return RedirectToAction(nameof(Index));
        }
    }
}