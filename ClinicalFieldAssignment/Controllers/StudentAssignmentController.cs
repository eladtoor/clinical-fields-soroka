using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using ClinicalFieldAssignment.Models.StudentAssignment;

namespace ClinicalFieldAssignment.Controllers
{
    public class StudentAssignmentController : RootController
    {
        public async Task<IActionResult> StudentAssignment()
        {
            var vm = new StudentAssignmentVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Divisions = await da.DivisionGetAll(sectorCode);
                vm.Years = await da.ScheduleGetYears(sectorCode);
                vm.AllStudents = await da.StudentAssignmentGetAllStudents(sectorCode);

                if (vm.Divisions.Count > 0)
                {
                    vm.SelectedDivisionID = vm.Divisions[0].DivisionID;
                }

                if (vm.Years.Count > 0)
                {
                    var currentYearMatch = vm.Years.FirstOrDefault(y => y.Year == DateTime.Now.Year);
                    vm.SelectedYear = currentYearMatch != null ? currentYearMatch.Year : vm.Years[0].Year;
                    vm.SelectedMonth = (byte)DateTime.Now.Month;

                    if (vm.SelectedDivisionID.HasValue)
                    {
                        vm.Cells = await da.StudentAssignmentGetGrid(
                            sectorCode, vm.SelectedDivisionID.Value,
                            vm.SelectedYear.Value, vm.SelectedMonth.Value);
                        vm.StudentSchedules = await da.StudentAssignmentGetStudentSchedules(
                            sectorCode, vm.SelectedYear.Value);
                    }
                }
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetGrid(int divisionID, short year, byte month)
        {
            var vm = new StudentAssignmentVM();
            vm.SelectedDivisionID = divisionID;
            vm.SelectedYear = year;
            vm.SelectedMonth = month;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Cells = await da.StudentAssignmentGetGrid(sectorCode, divisionID, year, month);
                vm.StudentSchedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
            }

            return PartialView("StudentAssignmentGrid", vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetCellDetail(int weekID, int scheduleID, string unitName, byte weekNo, byte maxStudents, bool isWeekLocked, int divisionID)
        {
            var vm = new StudentAssignmentVM();
            vm.DetailWeekID = weekID;
            vm.DetailUnitName = unitName;
            vm.DetailWeekNo = weekNo;
            vm.DetailMaxStudents = maxStudents;
            vm.DetailIsWeekLocked = isWeekLocked;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.AllocatedStudents = await da.StudentAssignmentGetAllocated(weekID);
                vm.AvailableStudents = await da.StudentAssignmentGetAvailable(sectorCode, scheduleID);
            }

            return PartialView("StudentAssignmentCellDetail", vm);
        }

        [HttpPost]
        public async Task<IActionResult> Allocate(int weekID, int scheduleID, int[] studentIDs, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    var sectorCode = Session.GetString("SectorCode");
                    var availableStudents = await da.StudentAssignmentGetAvailable(sectorCode, scheduleID);
                    var availableIDs = new HashSet<int>(availableStudents.Select(s => s.StudentID));
                    var validIDs = studentIDs.Where(id => availableIDs.Contains(id)).ToArray();
                    int skippedCount = studentIDs.Length - validIDs.Length;

                    if (validIDs.Length == 0 && skippedCount > 0)
                    {
                        return BadRequest("לא ניתן לשבץ - כל הסטודנטים שנבחרו כבר משובצים בשבוע זה ביחידה אחרת");
                    }

                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    int availableSlots = capacity.MaxStudents - capacity.AllocatedCount;

                    if (validIDs.Length > availableSlots)
                    {
                        string message = availableSlots <= 0
                            ? "לא ניתן לשבץ - התא מלא (" + capacity.AllocatedCount + "/" + capacity.MaxStudents + ")"
                            : "לא ניתן לשבץ " + validIDs.Length + " סטודנטים - נותרו רק " + availableSlots + " מקומות פנויים (" + capacity.AllocatedCount + "/" + capacity.MaxStudents + ")";
                        return BadRequest(message);
                    }

                    foreach (var studentID in validIDs)
                    {
                        await da.StudentAssignmentAllocate(weekID, studentID);
                    }

                    if (skippedCount > 0)
                    {
                        Response.Headers.Append("X-Skipped-Count", skippedCount.ToString());
                    }

                    var updatedCapacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, updatedCapacity.MaxStudents, updatedCapacity.AllocatedCount, updatedCapacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deallocate(int weekID, int studentID, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    await da.StudentAssignmentDeallocate(weekID, studentID);

                    var sectorCode = Session.GetString("SectorCode");
                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, capacity.MaxStudents, capacity.AllocatedCount, capacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMax(int weekID, byte studentCount, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    await da.StudentAssignmentUpdateMax(weekID, studentCount);

                    var sectorCode = Session.GetString("SectorCode");
                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, capacity.MaxStudents, capacity.AllocatedCount, capacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(int weekID, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    if (!capacity.IsWeekLocked && capacity.AllocatedCount > 0)
                    {
                        return BadRequest("לא ניתן לנעול - יש סטודנטים משובצים בתא");
                    }

                    await da.WeekToggleLock(weekID);

                    var sectorCode = Session.GetString("SectorCode");
                    var updatedCapacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, updatedCapacity.MaxStudents, updatedCapacity.AllocatedCount, updatedCapacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeallocateAll(int weekID, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    await da.StudentAssignmentDeallocateAll(weekID);

                    var sectorCode = Session.GetString("SectorCode");
                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, capacity.MaxStudents, capacity.AllocatedCount, capacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeallocateMultiple(int weekID, int[] studentIDs, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    foreach (var studentID in studentIDs)
                    {
                        await da.StudentAssignmentDeallocate(weekID, studentID);
                    }

                    var sectorCode = Session.GetString("SectorCode");
                    var capacity = await da.StudentAssignmentGetCapacity(weekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new[] { new { weekID, capacity.MaxStudents, capacity.AllocatedCount, capacity.IsWeekLocked } },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Transfer(int sourceWeekID, int targetWeekID, int[] studentIDs, int divisionID, short year, byte month)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    var capacity = await da.StudentAssignmentGetCapacity(targetWeekID);
                    int availableSlots = capacity.MaxStudents - capacity.AllocatedCount;

                    if (studentIDs.Length > availableSlots)
                    {
                        string message = availableSlots <= 0
                            ? "לא ניתן להעביר - יחידת היעד מלאה (" + capacity.AllocatedCount + "/" + capacity.MaxStudents + ")"
                            : "לא ניתן להעביר " + studentIDs.Length + " סטודנטים - נותרו רק " + availableSlots + " מקומות פנויים ביחידת היעד";
                        return BadRequest(message);
                    }

                    foreach (var studentID in studentIDs)
                    {
                        await da.StudentAssignmentTransfer(sourceWeekID, targetWeekID, studentID);
                    }

                    var sectorCode = Session.GetString("SectorCode");
                    var sourceCapacity = await da.StudentAssignmentGetCapacity(sourceWeekID);
                    var targetCapacity = await da.StudentAssignmentGetCapacity(targetWeekID);
                    var schedules = await da.StudentAssignmentGetStudentSchedules(sectorCode, year);
                    var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    return Json(new
                    {
                        cells = new object[]
                        {
                            new { weekID = sourceWeekID, sourceCapacity.MaxStudents, sourceCapacity.AllocatedCount, sourceCapacity.IsWeekLocked },
                            new { weekID = targetWeekID, targetCapacity.MaxStudents, targetCapacity.AllocatedCount, targetCapacity.IsWeekLocked }
                        },
                        studentSchedules = schedules
                    }, jsonOptions);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
