namespace ClinicalFieldAssignment.Models.Unit
{
    public class UnitVM
    {
        public List<Unit> Units { get; set; }
        public List<Coordinator.Coordinator> Coordinators { get; set; }
        public List<Coordinator.Employee> Employees { get; set; }
        public List<StudentAssignment.Division> Divisions { get; set; }
    }
}
