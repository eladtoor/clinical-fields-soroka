namespace ClinicalFieldAssignment.Models.StudentReport
{
    public class StudentReportRow
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public string? CoordinatorName { get; set; }
        public int WeekCount { get; set; }
    }
}
