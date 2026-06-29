using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment.Models.StudentAssignment
{
    public class StudentAssignmentVM
    {
        // Filter dropdowns
        public List<Division> Divisions { get; set; } = new List<Division>();
        public List<ScheduleYear> Years { get; set; } = new List<ScheduleYear>();

        // Selected filter values
        public int? SelectedDivisionID { get; set; }
        public short? SelectedYear { get; set; }
        public byte? SelectedMonth { get; set; }

        // Grid data (flat list; pivoted in the view)
        public List<AssignmentCell> Cells { get; set; } = new List<AssignmentCell>();

        // Student list for pre-selection panel
        public List<AssignmentStudent> AllStudents { get; set; } = new List<AssignmentStudent>();

        // Student-schedule pairs for conflict detection
        public List<StudentSchedule> StudentSchedules { get; set; } = new List<StudentSchedule>();

        // Cell detail (for the modal partial)
        public int? DetailWeekID { get; set; }
        public string? DetailUnitName { get; set; }
        public byte? DetailWeekNo { get; set; }
        public byte? DetailMaxStudents { get; set; }
        public bool DetailIsWeekLocked { get; set; }
        public List<AssignmentStudent> AllocatedStudents { get; set; } = new List<AssignmentStudent>();
        public List<AssignmentStudent> AvailableStudents { get; set; } = new List<AssignmentStudent>();
        public List<TransferTarget> TransferTargets { get; set; } = new List<TransferTarget>();
    }
}
