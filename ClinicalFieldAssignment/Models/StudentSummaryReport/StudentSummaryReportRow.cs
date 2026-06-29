namespace ClinicalFieldAssignment.Models.StudentSummaryReport
{
    public class StudentSummaryReportRow
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public int WeekCount { get; set; }
    }
}
