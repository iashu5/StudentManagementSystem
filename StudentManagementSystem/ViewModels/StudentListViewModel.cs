namespace StudentManagementSystem.ViewModels
{
    public class StudentListViewModel
    {
        public List<StudentViewModel> Students { get; set; }
        public string SearchTerm { get; set; }
        public string SelectedCourse { get; set; }
        public List<string> AvailableCourses { get; set; }
        public string SortBy { get; set; } = "Name";
        public string SortOrder { get; set; } = "asc";
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; }
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
}