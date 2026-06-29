namespace ClinicalFieldAssignment.Models.StudentSummaryReport
{
    public class StudentSummaryReportStudent
    {
        public int StudentID { get; set; }
        public string? IDCard { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public byte? SchoolYear { get; set; }
        public string? StudentInstituteDesc { get; set; }
        public List<StudentSummaryReportRow> Rows { get; set; } = new List<StudentSummaryReportRow>();
        public int TotalWeeks => Rows.Sum(r => r.WeekCount);
    }
}
