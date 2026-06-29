namespace ClinicalFieldAssignment.Models.Unit
{
    public class Unit
    {
        public string? UnitID { get; set; }
        public string? UnitName { get; set; }
        public int? DivisionID { get; set; }
        public string? SectorCode { get; set; }
        public byte? DefaultStudentCount { get; set; }
        public bool? IsDeleted { get; set; }
        public bool ExistsInSector { get; set; }
    }
}
