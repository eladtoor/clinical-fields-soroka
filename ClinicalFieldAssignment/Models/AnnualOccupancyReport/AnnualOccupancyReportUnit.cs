namespace ClinicalFieldAssignment.Models.AnnualOccupancyReport
{
    public class AnnualOccupancyReportUnit
    {
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public List<AnnualOccupancyReportCoordinator> Coordinators { get; set; } = new();
        public List<AnnualOccupancyReportWeek> Weeks { get; set; } = new();
        public int ActiveWeekCount { get; set; }
        public int UniqueStudentCount { get; set; }
        public decimal? AvgAssigned { get; set; }
        public decimal? AvgCapacity { get; set; }
        public int TotalAssigned { get; set; }
        public int TotalCapacity { get; set; }
        public decimal? OccupancyPercent { get; set; }
    }
}
