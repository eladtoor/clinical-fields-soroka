namespace ClinicalFieldAssignment.Models.StudentAssignment
{
    public class AssignmentCapacity
    {
        public byte MaxStudents { get; set; }
        public int AllocatedCount { get; set; }
        public bool IsWeekLocked { get; set; }
    }
}
