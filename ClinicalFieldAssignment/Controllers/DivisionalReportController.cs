using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.DivisionalReport;
using System.Globalization;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace ClinicalFieldAssignment.Controllers
{
    public class DivisionalReportController : RootController
    {
        public async Task<IActionResult> DivisionalReport()
        {
            var vm = new DivisionalReportVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Divisions = await da.DivisionGetAll(sectorCode);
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
        public async Task<IActionResult> GetReport(int divisionID, short year, int? studentInstituteID = null)
        {
            var vm = new DivisionalReportVM();
            vm.SelectedDivisionID = divisionID;
            vm.SelectedYear = year;
            vm.SelectedStudentInstituteID = studentInstituteID;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                var divisions = await da.DivisionGetAll(sectorCode);
                vm.SelectedDivisionDesc = divisions.FirstOrDefault(d => d.DivisionID == divisionID)?.DivisionDesc;

                var rows = await da.DivisionalReportGet(sectorCode, divisionID, year, studentInstituteID);
                vm.Months = BuildMonthGroups(rows);
            }

            return PartialView("DivisionalReportData", vm);
        }

        public async Task<IActionResult> ExportExcel(int divisionID, short year, int? studentInstituteID = null)
        {
            var sectorCode = Session.GetString("SectorCode");
            string? divisionDesc;
            List<DivisionalReportMonth> months;

            using (var da = new DataAccess())
            {
                var divisions = await da.DivisionGetAll(sectorCode);
                divisionDesc = divisions.FirstOrDefault(d => d.DivisionID == divisionID)?.DivisionDesc;

                var rows = await da.DivisionalReportGet(sectorCode, divisionID, year, studentInstituteID);
                months = BuildMonthGroups(rows);
            }

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("דוח חטיבתי");
                ws.View.RightToLeft = true;

                int rowIdx = 1;

                foreach (var month in months)
                {
                    // Month header row
                    ws.Cells[rowIdx, 1, rowIdx, 6].Merge = true;
                    ws.Cells[rowIdx, 1].Value = month.MonthName;
                    var monthRange = ws.Cells[rowIdx, 1, rowIdx, 6];
                    monthRange.Style.Font.Bold = true;
                    monthRange.Style.Font.Size = 13;
                    monthRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    monthRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    monthRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(92, 107, 192));
                    monthRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    monthRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    rowIdx++;

                    // Week header row
                    ws.Cells[rowIdx, 1].Value = "יחידה";
                    for (int w = 0; w < 5; w++)
                    {
                        string weekLabel;
                        if (month.WeekStartDates[w].HasValue)
                        {
                            weekLabel = $"({month.WeekStartDates[w].Value.ToString("dd/MM")}) {w + 1}";
                        }
                        else
                        {
                            weekLabel = (w + 1).ToString();
                        }
                        ws.Cells[rowIdx, w + 2].Value = weekLabel;
                    }
                    var weekHeaderRange = ws.Cells[rowIdx, 1, rowIdx, 6];
                    weekHeaderRange.Style.Font.Bold = true;
                    weekHeaderRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                    weekHeaderRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    weekHeaderRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(121, 134, 203));
                    weekHeaderRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    weekHeaderRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    rowIdx++;

                    // Unit rows — one row per student
                    foreach (var unit in month.Units)
                    {
                        int maxStudents = unit.Weeks.Max(wk => wk.Count);
                        int rowCount = Math.Max(maxStudents, 1);
                        int startRow = rowIdx;

                        for (int r = 0; r < rowCount; r++)
                        {
                            for (int w = 0; w < 5; w++)
                            {
                                var students = unit.Weeks[w];
                                if (r < students.Count)
                                {
                                    var st = students[r];
                                    ws.Cells[rowIdx, w + 2].Value = $"{st.FullName} | {st.IDCard} | {st.StudentInstituteDesc} · שנה {st.SchoolYear}";
                                }
                            }
                            rowIdx++;
                        }

                        // Unit name cell — merged vertically if multiple rows
                        ws.Cells[startRow, 1].Value = unit.UnitName;
                        ws.Cells[startRow, 1].Style.Font.Bold = true;
                        ws.Cells[startRow, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[startRow, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(232, 234, 246));
                        ws.Cells[startRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[startRow, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        if (rowCount > 1)
                        {
                            ws.Cells[startRow, 1, startRow + rowCount - 1, 1].Merge = true;
                        }
                    }
                }

                // Borders on all data
                if (rowIdx > 1)
                {
                    var dataRange = ws.Cells[1, 1, rowIdx - 1, 6];
                    dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                ws.Cells.AutoFitColumns();

                for (int c = 2; c <= 6; c++)
                {
                    if (ws.Column(c).Width < 25)
                    {
                        ws.Column(c).Width = 25;
                    }
                }

                var stream = new MemoryStream(package.GetAsByteArray());
                var fileName = $"דוח_חטיבתי_{divisionDesc ?? divisionID.ToString()}_{year}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        private List<DivisionalReportMonth> BuildMonthGroups(List<DivisionalReportRow> rows)
        {
            var months = new List<DivisionalReportMonth>();
            if (rows.Count == 0) return months;

            var hebrewCulture = new CultureInfo("he-IL");

            var grouped = rows
                .GroupBy(r => r.MonthNum)
                .OrderBy(g => g.Key);

            foreach (var monthGroup in grouped)
            {
                var month = new DivisionalReportMonth
                {
                    MonthNum = monthGroup.Key,
                    MonthName = hebrewCulture.DateTimeFormat.GetMonthName(monthGroup.Key),
                    WeekCount = monthGroup.Max(r => r.WeekInMonth)
                };

                var weekDates = monthGroup
                    .Where(r => r.StartDate.HasValue)
                    .GroupBy(r => r.WeekInMonth)
                    .ToDictionary(g => g.Key, g => g.First().StartDate);

                for (int w = 1; w <= 5; w++)
                {
                    if (weekDates.TryGetValue((byte)w, out var startDate))
                        month.WeekStartDates[w - 1] = startDate;
                }

                var unitGroups = monthGroup
                    .GroupBy(r => new { r.UnitID, r.UnitName })
                    .OrderBy(g => g.Key.UnitName);

                foreach (var unitGroup in unitGroups)
                {
                    var unit = new DivisionalReportUnit
                    {
                        UnitID = unitGroup.Key.UnitID,
                        UnitName = unitGroup.Key.UnitName
                    };

                    foreach (var row in unitGroup.Where(r => r.StudentID.HasValue))
                    {
                        int weekIndex = row.WeekInMonth - 1;
                        if (weekIndex >= 0 && weekIndex < 5)
                        {
                            unit.Weeks[weekIndex].Add(new DivisionalReportStudent
                            {
                                IDCard = row.IDCard,
                                FullName = $"{row.FirstName} {row.LastName}".Trim(),
                                StudentInstituteDesc = row.StudentInstituteDesc,
                                SchoolYear = row.SchoolYear
                            });
                        }
                    }

                    month.Units.Add(unit);
                }

                months.Add(month);
            }

            return months;
        }
    }
}
