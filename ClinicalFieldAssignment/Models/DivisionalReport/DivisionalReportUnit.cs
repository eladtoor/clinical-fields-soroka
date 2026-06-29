namespace ClinicalFieldAssignment.Models.DivisionalReport
{
    public class DivisionalReportUnit
    {
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public List<List<DivisionalReportStudent>> Weeks { get; set; } = new()
        {
            new(), new(), new(), new(), new()
        };
    }
}
