namespace ClinicalFieldAssignment.Models.StudentSummaryReport
{
    public class StudentSummaryReportAssignment
    {
        public int StudentID { get; set; }
        public string? IDCard { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public byte? SchoolYear { get; set; }
        public string? StudentInstituteDesc { get; set; }
        public short Year { get; set; }
        public byte WeekNo { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
    }
}
