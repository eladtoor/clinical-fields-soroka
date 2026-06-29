namespace ClinicalFieldAssignment.Models.StudentReport
{
    public class StudentReportVM
    {
        public List<Student.Student> Students { get; set; } = new List<Student.Student>();
        public Student.Student? SelectedStudent { get; set; }
        public List<StudentReportRow> Rows { get; set; } = new List<StudentReportRow>();
    }
}
