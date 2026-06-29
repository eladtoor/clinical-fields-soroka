namespace ClinicalFieldAssignment.Models.Student
{
    public class Student
    {
        public int StudentID { get; set; }
        public string? SectorCode { get; set; }
        public string? IDCard { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? CreateDate { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public byte? SchoolYear { get; set; }
        public string? Remarks { get; set; }
        public int? StudentInstituteID { get; set; }
        public string? StudentInstituteDesc { get; set; }
        public byte? Gender { get; set; }
        public string? OriginalCity { get; set; }
    }
}
