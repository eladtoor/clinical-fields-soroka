namespace ClinicalFieldAssignment.Models.StudentAssignment
{
    public class AssignmentCell
    {
        public int WeekID { get; set; }
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public int ScheduleID { get; set; }
        public byte WeekNo { get; set; }
        public DateTime? StartDate { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsWeekLocked { get; set; }
        public byte MaxStudents { get; set; }
        public int AllocatedCount { get; set; }
    }
}
