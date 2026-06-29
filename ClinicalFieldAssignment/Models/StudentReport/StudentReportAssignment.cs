namespace ClinicalFieldAssignment.Models.StudentReport
{
    public class StudentReportAssignment
    {
        public short Year { get; set; }
        public byte WeekNo { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public string? CoordinatorFirstName { get; set; }
        public string? CoordinatorLastName { get; set; }
    }
}
