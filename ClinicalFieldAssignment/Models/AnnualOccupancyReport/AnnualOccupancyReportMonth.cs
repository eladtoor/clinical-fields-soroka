namespace ClinicalFieldAssignment.Models.AnnualOccupancyReport
{
    public class AnnualOccupancyReportMonth
    {
        public byte MonthNum { get; set; }
        public string? MonthName { get; set; }
        public List<AnnualOccupancyReportWeek> WeekHeaders { get; set; } = new();
        public int WeekCount => WeekHeaders.Count;
    }
}
