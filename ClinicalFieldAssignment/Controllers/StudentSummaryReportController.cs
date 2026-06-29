using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.StudentSummaryReport;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace ClinicalFieldAssignment.Controllers
{
    public class StudentSummaryReportController : RootController
    {
        public async Task<IActionResult> StudentSummaryReport()
        {
            var vm = new StudentSummaryReportVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Years = await da.ScheduleGetYears(sectorCode);
                vm.StudentInstitutes = await da.StudentInstituteGetBySectorCode(sectorCode);
            }

            if (vm.Years.Count > 0)
            {
                var currentYearMatch = vm.Years.FirstOrDefault(y => y.Year == DateTime.Now.Year);
                vm.SelectedYear = currentYearMatch != null ? currentYearMatch.Year : vm.Years[0].Year;
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetReport(short year, int? studentInstituteID = null)
        {
            var vm = new StudentSummaryReportVM();
            vm.SelectedYear = year;
            vm.SelectedStudentInstituteID = studentInstituteID;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                var assignments = await da.StudentSummaryReportGetAssignments(sectorCode, year, studentInstituteID);
                vm.Students = ConsolidateStudentAssignments(assignments);
            }

            return PartialView("StudentSummaryReportData", vm);
        }

        public async Task<IActionResult> ExportExcel(short year, int? studentInstituteID = null)
        {
            var sectorCode = Session.GetString("SectorCode");
            List<StudentSummaryReportStudent> students;
            using (var da = new DataAccess())
            {
                var assignments = await da.StudentSummaryReportGetAssignments(sectorCode, year, studentInstituteID);
                students = ConsolidateStudentAssignments(assignments);
            }

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("סיכום סטודנטים");
                ws.View.RightToLeft = true;

                // Headers
                string[] headers = { "שם סטודנט", "פרטים אישיים", "שנת לימוד", "מחלקה", "תאריכים", "מספר שבועות", "סה\"כ שבועות" };
                for (int c = 0; c < headers.Length; c++)
                {
                    ws.Cells[1, c + 1].Value = headers[c];
                }

                var headerRange = ws.Cells[1, 1, 1, headers.Length];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(240, 98, 146));
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                // Data rows
                int rowIdx = 2;
                foreach (var student in students)
                {
                    int startRow = rowIdx;
                    int rowCount = student.Rows.Count;

                    foreach (var row in student.Rows)
                    {
                        ws.Cells[rowIdx, 4].Value = row.UnitName;
                        ws.Cells[rowIdx, 5].Value = $"{row.StartDate?.ToString("dd/MM")}-{row.EndDate?.ToString("dd/MM/yy")}";
                        ws.Cells[rowIdx, 6].Value = row.WeekCount;
                        ws.Cells[rowIdx, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        rowIdx++;
                    }

                    // Merged cells for student-level columns
                    ws.Cells[startRow, 1].Value = $"{student.FirstName} {student.LastName}";
                    ws.Cells[startRow, 2].Value = $"{student.IDCard}\n{student.Email}\n{student.Phone}\n{student.StudentInstituteDesc}";
                    ws.Cells[startRow, 2].Style.WrapText = true;
                    ws.Cells[startRow, 3].Value = student.SchoolYear;
                    ws.Cells[startRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[startRow, 7].Value = student.TotalWeeks;
                    ws.Cells[startRow, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[startRow, 7].Style.Font.Bold = true;

                    if (rowCount > 1)
                    {
                        ws.Cells[startRow, 1, startRow + rowCount - 1, 1].Merge = true;
                        ws.Cells[startRow, 2, startRow + rowCount - 1, 2].Merge = true;
                        ws.Cells[startRow, 3, startRow + rowCount - 1, 3].Merge = true;
                        ws.Cells[startRow, 7, startRow + rowCount - 1, 7].Merge = true;
                    }

                    // Vertical-center merged cells
                    for (int c = 1; c <= 3; c++)
                    {
                        ws.Cells[startRow, c].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    }
                    ws.Cells[startRow, 7].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    // Ensure rows are tall enough for the 4-line personal details cell
                    int personalDetailLines = 4;
                    double minHeightPerRow = personalDetailLines * 15.0 / rowCount;
                    if (minHeightPerRow > 15)
                    {
                        for (int r = startRow; r < startRow + rowCount; r++)
                        {
                            ws.Row(r).Height = minHeightPerRow;
                        }
                    }
                }

                // Borders on all data
                var dataRange = ws.Cells[1, 1, rowIdx - 1, headers.Length];
                dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                ws.Cells.AutoFitColumns();

                var stream = new MemoryStream(package.GetAsByteArray());
                var fileName = $"סיכום_סטודנטים_{year}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        private List<StudentSummaryReportStudent> ConsolidateStudentAssignments(List<StudentSummaryReportAssignment> assignments)
        {
            var students = new List<StudentSummaryReportStudent>();
            if (assignments.Count == 0) return students;

            StudentSummaryReportStudent? currentStudent = null;
            StudentSummaryReportRow? currentRow = null;

            foreach (var a in assignments)
            {
                if (currentStudent == null || currentStudent.StudentID != a.StudentID)
                {
                    currentStudent = new StudentSummaryReportStudent
                    {
                        StudentID = a.StudentID,
                        IDCard = a.IDCard,
                        FirstName = a.FirstName,
                        LastName = a.LastName,
                        Email = a.Email,
                        Phone = a.Phone,
                        SchoolYear = a.SchoolYear,
                        StudentInstituteDesc = a.StudentInstituteDesc
                    };
                    students.Add(currentStudent);
                    currentRow = null;
                }

                bool canMerge = currentRow != null
                    && currentRow.UnitID == a.UnitID
                    && currentRow.EndDate.HasValue
                    && a.StartDate.HasValue
                    && a.StartDate.Value == currentRow.EndDate.Value.AddDays(1);

                if (canMerge)
                {
                    currentRow!.EndDate = a.EndDate;
                    currentRow.WeekCount++;
                }
                else
                {
                    currentRow = new StudentSummaryReportRow
                    {
                        StartDate = a.StartDate,
                        EndDate = a.EndDate,
                        UnitID = a.UnitID,
                        UnitName = a.UnitName,
                        WeekCount = 1
                    };
                    currentStudent.Rows.Add(currentRow);
                }
            }

            return students;
        }
    }
}
