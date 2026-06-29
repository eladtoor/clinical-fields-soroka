using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.AnnualOccupancyReport;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace ClinicalFieldAssignment.Controllers
{
    public class AnnualOccupancyReportController : RootController
    {
        private static readonly string[] HebrewMonthNames = { "ינואר", "פברואר", "מרץ", "אפריל", "מאי", "יוני", "יולי", "אוגוסט", "ספטמבר", "אוקטובר", "נובמבר", "דצמבר" };

        public async Task<IActionResult> AnnualOccupancyReport()
        {
            var vm = new AnnualOccupancyReportVM();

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
            var vm = new AnnualOccupancyReportVM();
            vm.SelectedDivisionID = divisionID;
            vm.SelectedYear = year;
            vm.SelectedStudentInstituteID = studentInstituteID;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                var divisions = await da.DivisionGetAll(sectorCode);
                vm.SelectedDivisionDesc = divisions.FirstOrDefault(d => d.DivisionID == divisionID)?.DivisionDesc;

                if (studentInstituteID.HasValue)
                {
                    var origins = await da.StudentInstituteGetBySectorCode(sectorCode);
                    vm.SelectedStudentInstituteDesc = origins.FirstOrDefault(o => o.StudentInstituteID == studentInstituteID.Value)?.StudentInstituteDesc;
                }

                var rows = await da.AnnualOccupancyReportGet(sectorCode, divisionID, year, studentInstituteID);
                var coordinators = await da.AnnualOccupancyReportGetCoordinators(sectorCode, year);
                BuildReport(rows, coordinators, vm);
            }

            return PartialView("AnnualOccupancyReportData", vm);
        }

        public async Task<IActionResult> ExportExcel(int divisionID, short year, int? studentInstituteID = null)
        {
            var vm = new AnnualOccupancyReportVM();
            vm.SelectedDivisionID = divisionID;
            vm.SelectedYear = year;
            vm.SelectedStudentInstituteID = studentInstituteID;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                var divisions = await da.DivisionGetAll(sectorCode);
                vm.SelectedDivisionDesc = divisions.FirstOrDefault(d => d.DivisionID == divisionID)?.DivisionDesc;

                if (studentInstituteID.HasValue)
                {
                    var origins = await da.StudentInstituteGetBySectorCode(sectorCode);
                    vm.SelectedStudentInstituteDesc = origins.FirstOrDefault(o => o.StudentInstituteID == studentInstituteID.Value)?.StudentInstituteDesc;
                }

                var rows = await da.AnnualOccupancyReportGet(sectorCode, divisionID, year, studentInstituteID);
                var coordinators = await da.AnnualOccupancyReportGetCoordinators(sectorCode, year);
                BuildReport(rows, coordinators, vm);
            }

            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("דוח תפוסה שנתי");
                ws.View.RightToLeft = true;

                int totalWeeks = vm.Months.Sum(m => m.WeekCount);
                int weeksCol = 3 + totalWeeks;
                int studentsCol = weeksCol + 1;
                int avgCol = studentsCol + 1;
                int occCol = avgCol + 1;
                int lastCol = occCol;

                // Header rows 1-2
                ws.Cells[1, 1, 2, 1].Merge = true;
                ws.Cells[1, 1].Value = "יחידה";
                ws.Cells[1, 2, 2, 2].Merge = true;
                ws.Cells[1, 2].Value = "רכז";

                int col = 3;
                foreach (var month in vm.Months)
                {
                    if (month.WeekCount > 1)
                    {
                        ws.Cells[1, col, 1, col + month.WeekCount - 1].Merge = true;
                    }
                    ws.Cells[1, col].Value = month.MonthName;
                    foreach (var wk in month.WeekHeaders)
                    {
                        ws.Cells[2, col].Value = $"{wk.WeekInMonth} ({wk.StartDate?.ToString("d/M")})";
                        col++;
                    }
                }

                ws.Cells[1, weeksCol, 2, weeksCol].Merge = true;
                ws.Cells[1, weeksCol].Value = "מספר שבועות";
                ws.Cells[1, studentsCol, 2, studentsCol].Merge = true;
                ws.Cells[1, studentsCol].Value = "מספר סטודנטים";
                ws.Cells[1, avgCol, 2, avgCol].Merge = true;
                ws.Cells[1, avgCol].Value = "ממוצע";
                ws.Cells[1, occCol, 2, occCol].Merge = true;
                ws.Cells[1, occCol].Value = "אחוז תפוסה";

                var headerRange = ws.Cells[1, 1, 2, lastCol];
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.Color.SetColor(System.Drawing.Color.White);
                headerRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(92, 107, 192));
                headerRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                headerRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                if (totalWeeks > 0)
                {
                    var weekLabelRange = ws.Cells[2, 3, 2, totalWeeks + 2];
                    weekLabelRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(121, 134, 203));
                }

                // Data rows
                int rowIdx = 3;
                foreach (var unit in vm.Units)
                {
                    ws.Cells[rowIdx, 1].Value = unit.UnitName;
                    var coordCell = ws.Cells[rowIdx, 2];
                    if (unit.Coordinators.Count == 0)
                    {
                        coordCell.Value = "-";
                    }
                    else
                    {
                        coordCell.Value = string.Join("\n", unit.Coordinators.Select(FormatCoordinator));
                        coordCell.Style.WrapText = true;
                    }

                    col = 3;
                    foreach (var wk in unit.Weeks)
                    {
                        var cell = ws.Cells[rowIdx, col];
                        if (wk.IsLocked)
                        {
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(226, 232, 240));
                        }
                        else
                        {
                            cell.Value = $"{wk.AssignedCount}\n{wk.Capacity}";
                            cell.Style.WrapText = true;
                        }
                        col++;
                    }

                    ws.Cells[rowIdx, weeksCol].Value = unit.ActiveWeekCount;
                    ws.Cells[rowIdx, studentsCol].Value = unit.UniqueStudentCount;
                    var avgCell = ws.Cells[rowIdx, avgCol];
                    if (unit.AvgAssigned.HasValue && unit.AvgCapacity.HasValue)
                    {
                        avgCell.Value = $"{unit.AvgAssigned.Value.ToString("0.0")}\n{unit.AvgCapacity.Value.ToString("0.0")}";
                        avgCell.Style.WrapText = true;
                    }
                    else
                    {
                        avgCell.Value = "-";
                    }

                    var occCell = ws.Cells[rowIdx, occCol];
                    if (unit.OccupancyPercent.HasValue)
                    {
                        occCell.Value = $"{unit.TotalAssigned} / {unit.TotalCapacity}\n{unit.OccupancyPercent.Value}%";
                        occCell.Style.WrapText = true;
                    }
                    else
                    {
                        occCell.Value = "-";
                    }

                    var rowRange = ws.Cells[rowIdx, 1, rowIdx, lastCol];
                    rowRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    rowRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    ws.Cells[rowIdx, 1].Style.Font.Bold = true;
                    ws.Cells[rowIdx, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[rowIdx, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(232, 234, 246));

                    rowIdx++;
                }

                // Division summary row
                ws.Cells[rowIdx, 1].Value = "ממוצע חטיבה";
                col = 3;
                foreach (var colTotal in vm.WeekTotals)
                {
                    var cell = ws.Cells[rowIdx, col];
                    if (colTotal.TotalAssigned.HasValue && colTotal.TotalCapacity.HasValue)
                    {
                        cell.Value = $"{colTotal.TotalAssigned.Value}\n{colTotal.TotalCapacity.Value}";
                        cell.Style.WrapText = true;
                    }
                    else
                    {
                        cell.Value = "-";
                    }
                    col++;
                }
                ws.Cells[rowIdx, weeksCol].Value = vm.AvgActiveWeekCount.HasValue ? vm.AvgActiveWeekCount.Value.ToString("0.0") : "-";
                ws.Cells[rowIdx, studentsCol].Value = vm.DivisionUniqueStudentCount;
                var summaryAvgCell = ws.Cells[rowIdx, avgCol];
                if (vm.AvgOfAvgAssigned.HasValue && vm.AvgOfAvgCapacity.HasValue)
                {
                    summaryAvgCell.Value = $"{vm.AvgOfAvgAssigned.Value.ToString("0.0")}\n{vm.AvgOfAvgCapacity.Value.ToString("0.0")}";
                    summaryAvgCell.Style.WrapText = true;
                }
                else
                {
                    summaryAvgCell.Value = "-";
                }
                var summaryOccCell = ws.Cells[rowIdx, occCol];
                if (vm.OccupancyPercentAll.HasValue)
                {
                    summaryOccCell.Value = $"{vm.TotalAssignedAll} / {vm.TotalCapacityAll}\n{vm.OccupancyPercentAll.Value}%";
                    summaryOccCell.Style.WrapText = true;
                }
                else
                {
                    summaryOccCell.Value = "-";
                }
                var summaryRange = ws.Cells[rowIdx, 1, rowIdx, lastCol];
                summaryRange.Style.Font.Bold = true;
                summaryRange.Style.Fill.PatternType = ExcelFillStyle.Solid;
                summaryRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(217, 222, 243));
                summaryRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                summaryRange.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                summaryRange.Style.Border.Top.Style = ExcelBorderStyle.Medium;
                rowIdx++;

                // Borders
                if (rowIdx > 1)
                {
                    var dataRange = ws.Cells[1, 1, rowIdx - 1, lastCol];
                    dataRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    dataRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                ws.Cells.AutoFitColumns();
                for (int c = 3; c <= totalWeeks + 2; c++)
                {
                    ws.Column(c).Width = 7;
                }
                ws.View.FreezePanes(3, 3);

                var stream = new MemoryStream(package.GetAsByteArray());
                var originSuffix = string.IsNullOrEmpty(vm.SelectedStudentInstituteDesc) ? "" : $"_{vm.SelectedStudentInstituteDesc}";
                var fileName = $"דוח_תפוסה_שנתי_{vm.SelectedDivisionDesc ?? divisionID.ToString()}_{year}{originSuffix}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }

        private void BuildReport(List<AnnualOccupancyReportRow> rows, List<AnnualOccupancyReportCoordinator> coordinators, AnnualOccupancyReportVM vm)
        {
            if (rows.Count == 0) return;

            var weekHeaders = rows
                .GroupBy(r => r.WeekNo)
                .Select(g => g.First())
                .OrderBy(r => r.WeekNo)
                .ToList();

            vm.Months = weekHeaders
                .GroupBy(r => r.MonthNum)
                .OrderBy(g => g.Key)
                .Select(g => new AnnualOccupancyReportMonth
                {
                    MonthNum = g.Key,
                    MonthName = g.Key >= 1 && g.Key <= 12 ? HebrewMonthNames[g.Key - 1] : "",
                    WeekHeaders = g.Select(r => new AnnualOccupancyReportWeek
                    {
                        WeekNo = r.WeekNo,
                        StartDate = r.StartDate,
                        MonthNum = r.MonthNum,
                        WeekInMonth = r.WeekInMonth
                    }).ToList()
                })
                .ToList();

            var unitGroups = rows
                .GroupBy(r => new { r.UnitID, r.UnitName })
                .OrderBy(g => g.Key.UnitName);

            foreach (var unitGroup in unitGroups)
            {
                var unit = new AnnualOccupancyReportUnit
                {
                    UnitID = unitGroup.Key.UnitID,
                    UnitName = unitGroup.Key.UnitName,
                    Coordinators = coordinators.Where(c => c.UnitID == unitGroup.Key.UnitID).ToList(),
                    Weeks = unitGroup
                        .OrderBy(r => r.WeekNo)
                        .Select(r => new AnnualOccupancyReportWeek
                        {
                            WeekNo = r.WeekNo,
                            StartDate = r.StartDate,
                            MonthNum = r.MonthNum,
                            WeekInMonth = r.WeekInMonth,
                            AssignedCount = r.AssignedCount,
                            Capacity = r.Capacity,
                            IsLocked = r.IsLocked
                        }).ToList()
                };

                unit.UniqueStudentCount = unitGroup.First().UniqueStudentCount;

                var activeWeeks = unit.Weeks.Where(w => !w.IsLocked).ToList();
                unit.ActiveWeekCount = activeWeeks.Count;
                if (activeWeeks.Count > 0)
                {
                    unit.AvgAssigned = Math.Round(activeWeeks.Sum(w => w.AssignedCount) / (decimal)activeWeeks.Count, 1, MidpointRounding.AwayFromZero);
                    unit.AvgCapacity = Math.Round(activeWeeks.Sum(w => w.Capacity) / (decimal)activeWeeks.Count, 1, MidpointRounding.AwayFromZero);
                }

                unit.TotalAssigned = activeWeeks.Sum(w => w.AssignedCount);
                unit.TotalCapacity = activeWeeks.Sum(w => w.Capacity);
                if (unit.TotalCapacity > 0)
                {
                    unit.OccupancyPercent = Math.Round(unit.TotalAssigned * 100m / unit.TotalCapacity, 0, MidpointRounding.AwayFromZero);
                }

                vm.Units.Add(unit);
            }

            // Division summary: per-column totals over non-locked cells
            int totalColumns = vm.Months.Sum(m => m.WeekCount);
            for (int i = 0; i < totalColumns; i++)
            {
                var colTotal = new AnnualOccupancyReportColumnTotal();
                var cells = vm.Units.Select(u => u.Weeks[i]).Where(w => !w.IsLocked).ToList();
                if (cells.Count > 0)
                {
                    colTotal.TotalAssigned = cells.Sum(w => w.AssignedCount);
                    colTotal.TotalCapacity = cells.Sum(w => w.Capacity);
                }
                vm.WeekTotals.Add(colTotal);
            }

            if (vm.Units.Count > 0)
            {
                vm.AvgActiveWeekCount = Math.Round(vm.Units.Sum(u => u.ActiveWeekCount) / (decimal)vm.Units.Count, 1, MidpointRounding.AwayFromZero);
            }

            var unitsWithAvg = vm.Units.Where(u => u.AvgAssigned.HasValue && u.AvgCapacity.HasValue).ToList();
            if (unitsWithAvg.Count > 0)
            {
                vm.AvgOfAvgAssigned = Math.Round(unitsWithAvg.Sum(u => u.AvgAssigned!.Value) / unitsWithAvg.Count, 1, MidpointRounding.AwayFromZero);
                vm.AvgOfAvgCapacity = Math.Round(unitsWithAvg.Sum(u => u.AvgCapacity!.Value) / unitsWithAvg.Count, 1, MidpointRounding.AwayFromZero);
            }

            vm.DivisionUniqueStudentCount = rows[0].DivisionUniqueStudentCount;

            vm.TotalAssignedAll = vm.Units.Sum(u => u.TotalAssigned);
            vm.TotalCapacityAll = vm.Units.Sum(u => u.TotalCapacity);
            if (vm.TotalCapacityAll > 0)
            {
                vm.OccupancyPercentAll = Math.Round(vm.TotalAssignedAll * 100m / vm.TotalCapacityAll, 0, MidpointRounding.AwayFromZero);
            }
        }

        private static string FormatCoordinator(AnnualOccupancyReportCoordinator coordinator)
        {
            var range = FormatDateRange(coordinator.FromDate, coordinator.ToDate);
            return string.IsNullOrEmpty(range) ? coordinator.CoordinatorName ?? "" : $"{coordinator.CoordinatorName} ({range})";
        }

        private static string FormatDateRange(DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue && toDate.HasValue) return $"{fromDate.Value:d/M/yy} - {toDate.Value:d/M/yy}";
            if (fromDate.HasValue) return $"{fromDate.Value:d/M/yy} -";
            if (toDate.HasValue) return $"- {toDate.Value:d/M/yy}";
            return "";
        }
    }
}
