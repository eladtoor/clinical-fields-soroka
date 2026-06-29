using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.StudentReport;

namespace ClinicalFieldAssignment.Controllers
{
    public class StudentReportController : RootController
    {
        public async Task<IActionResult> StudentReport()
        {
            var vm = new StudentReportVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Students = await da.StudentGetAll(sectorCode);
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetReport(int studentID)
        {
            var vm = new StudentReportVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.SelectedStudent = await da.StudentGetByID(studentID);
                var assignments = await da.StudentReportGetAssignments(sectorCode, studentID);
                vm.Rows = ConsolidateAssignments(assignments);
            }

            return PartialView("StudentReportData", vm);
        }

        private List<StudentReportRow> ConsolidateAssignments(List<StudentReportAssignment> assignments)
        {
            var rows = new List<StudentReportRow>();
            if (assignments.Count == 0) return rows;

            StudentReportRow? current = null;

            foreach (var a in assignments)
            {
                bool canMerge = current != null
                    && current.UnitID == a.UnitID
                    && current.EndDate.HasValue
                    && a.StartDate.HasValue
                    && a.StartDate.Value == current.EndDate.Value.AddDays(1);

                if (canMerge)
                {
                    current!.EndDate = a.EndDate;
                    current.WeekCount++;
                }
                else
                {
                    string coordName = "";
                    if (!string.IsNullOrEmpty(a.CoordinatorFirstName) || !string.IsNullOrEmpty(a.CoordinatorLastName))
                    {
                        coordName = $"{a.CoordinatorFirstName} {a.CoordinatorLastName}".Trim();
                    }

                    current = new StudentReportRow
                    {
                        StartDate = a.StartDate,
                        EndDate = a.EndDate,
                        UnitID = a.UnitID,
                        UnitName = a.UnitName,
                        CoordinatorName = coordName,
                        WeekCount = 1
                    };
                    rows.Add(current);
                }
            }

            return rows;
        }
    }
}
