namespace ClinicalFieldAssignment.Models.Calendar
{
    public class Schedule
    {
        public int ScheduleID { get; set; }
        public short Year { get; set; }
        public byte WeekNo { get; set; }
        public string? SectorCode { get; set; }
        public DateTime? StartDate { get; set; }
        public bool? IsDeleted { get; set; }
        public bool HasAssignedStudents { get; set; }
    }
}
