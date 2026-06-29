namespace ClinicalFieldAssignment.Models.StudentAssignment
{
    public class TransferTarget
    {
        public int WeekID { get; set; }
        public string? UnitName { get; set; }
        public byte MaxStudents { get; set; }
        public int AllocatedCount { get; set; }
    }
}
