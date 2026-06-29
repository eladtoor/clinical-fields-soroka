using ClinicalFieldAssignment.Models.Student;
using ClinicalFieldAssignment.Models.StudentAssignment;
using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment.Models.AnnualOccupancyReport
{
    public class AnnualOccupancyReportVM
    {
        public List<Division> Divisions { get; set; } = new();
        public List<ScheduleYear> Years { get; set; } = new();
        public short? SelectedYear { get; set; }
        public int? SelectedDivisionID { get; set; }
        public string? SelectedDivisionDesc { get; set; }
        public List<StudentInstitute> StudentInstitutes { get; set; } = new();
        public int? SelectedStudentInstituteID { get; set; }
        public string? SelectedStudentInstituteDesc { get; set; }
        public List<AnnualOccupancyReportMonth> Months { get; set; } = new();
        public List<AnnualOccupancyReportUnit> Units { get; set; } = new();
        public List<AnnualOccupancyReportColumnTotal> WeekTotals { get; set; } = new();
        public decimal? AvgActiveWeekCount { get; set; }
        public decimal? AvgOfAvgAssigned { get; set; }
        public decimal? AvgOfAvgCapacity { get; set; }
        public int TotalAssignedAll { get; set; }
        public int TotalCapacityAll { get; set; }
        public decimal? OccupancyPercentAll { get; set; }
        public int DivisionUniqueStudentCount { get; set; }
    }
}
