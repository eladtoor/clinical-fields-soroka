namespace ClinicalFieldAssignment.Models.DivisionalReport
{
    public class DivisionalReportMonth
    {
        public byte MonthNum { get; set; }
        public string? MonthName { get; set; }
        public int WeekCount { get; set; }
        public List<DateTime?> WeekStartDates { get; set; } = new() { null, null, null, null, null };
        public List<DivisionalReportUnit> Units { get; set; } = new();
    }
}
