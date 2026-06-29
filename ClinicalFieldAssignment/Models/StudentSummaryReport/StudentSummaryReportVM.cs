using ClinicalFieldAssignment.Models.Student;
using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment.Models.StudentSummaryReport
{
    public class StudentSummaryReportVM
    {
        public List<ScheduleYear> Years { get; set; } = new List<ScheduleYear>();
        public short? SelectedYear { get; set; }
        public List<StudentSummaryReportStudent> Students { get; set; } = new List<StudentSummaryReportStudent>();
        public List<StudentInstitute> StudentInstitutes { get; set; } = new List<StudentInstitute>();
        public int? SelectedStudentInstituteID { get; set; }
    }
}
