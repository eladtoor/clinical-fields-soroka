using ClinicalFieldAssignment.Models.Student;
using ClinicalFieldAssignment.Models.StudentAssignment;
using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment.Models.DivisionalReport
{
    public class DivisionalReportVM
    {
        public List<Division> Divisions { get; set; } = new();
        public List<ScheduleYear> Years { get; set; } = new();
        public short? SelectedYear { get; set; }
        public int? SelectedDivisionID { get; set; }
        public string? SelectedDivisionDesc { get; set; }
        public List<StudentInstitute> StudentInstitutes { get; set; } = new();
        public int? SelectedStudentInstituteID { get; set; }
        public List<DivisionalReportMonth> Months { get; set; } = new();
    }
}
