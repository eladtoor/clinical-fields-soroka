namespace ClinicalFieldAssignment.Models.DivisionalReport
{
    public class DivisionalReportRow
    {
        public byte MonthNum { get; set; }
        public byte WeekInMonth { get; set; }
        public DateTime? StartDate { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public int? StudentID { get; set; }
        public string? IDCard { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public byte? SchoolYear { get; set; }
        public string? StudentInstituteDesc { get; set; }
    }
}
