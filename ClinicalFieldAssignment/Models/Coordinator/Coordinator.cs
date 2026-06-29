namespace ClinicalFieldAssignment.Models.Coordinator
{
    public class Coordinator
    {
        public string? UnitID { get; set; }
        public string? SectorCode { get; set; }
        public string? CoordinatorPERNR { get; set; }
        public string? OldCoordinatorPERNR { get; set; }
        public DateTime? OldFromDate { get; set; }
        public string? CoordinatorFirstName { get; set; }
        public string? CoordinatorLastName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
