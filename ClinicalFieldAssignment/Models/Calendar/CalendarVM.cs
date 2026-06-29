namespace ClinicalFieldAssignment.Models.Calendar
{
    public class CalendarVM
    {
        public List<ScheduleYear> Years { get; set; } = new List<ScheduleYear>();
        public List<ScheduleMonth> Months { get; set; } = new List<ScheduleMonth>();
        public List<Schedule> Weeks { get; set; } = new List<Schedule>();
        public short? SelectedYear { get; set; }
        public byte? SelectedFromMonth { get; set; }
        public short CreateYearTarget { get; set; }
        public bool CanCreateYear { get; set; }
    }
}
