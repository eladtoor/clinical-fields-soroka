namespace ClinicalFieldAssignment.Models.AnnualOccupancyReport
{
    public class AnnualOccupancyReportWeek
    {
        public byte WeekNo { get; set; }
        public DateTime? StartDate { get; set; }
        public byte MonthNum { get; set; }
        public byte WeekInMonth { get; set; }
        public int AssignedCount { get; set; }
        public int Capacity { get; set; }
        public bool IsLocked { get; set; }
    }
}
