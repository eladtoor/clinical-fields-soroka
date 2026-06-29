namespace ClinicalFieldAssignment.Models.AnnualOccupancyReport
{
    public class AnnualOccupancyReportRow
    {
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public byte WeekNo { get; set; }
        public DateTime? StartDate { get; set; }
        public byte MonthNum { get; set; }
        public byte WeekInMonth { get; set; }
        public int AssignedCount { get; set; }
        public int Capacity { get; set; }
        public bool IsLocked { get; set; }
        public int UniqueStudentCount { get; set; }
        public int DivisionUniqueStudentCount { get; set; }
    }
}
