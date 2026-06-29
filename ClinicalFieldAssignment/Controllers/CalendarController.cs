using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment.Controllers
{
    public class CalendarController : RootController
    {
        public async Task<IActionResult> Calendar()
        {
            var vm = new CalendarVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Years = await da.ScheduleGetYears(sectorCode);

                var currentYear = (short)DateTime.Now.Year;
                var nextYear = (short)(currentYear + 1);
                bool currentExists = vm.Years.Any(y => y.Year == currentYear);
                bool nextExists = vm.Years.Any(y => y.Year == nextYear);

                if (!currentExists)
                {
                    vm.CreateYearTarget = currentYear;   // create the current year first
                    vm.CanCreateYear = true;
                }
                else if (!nextExists)
                {
                    vm.CreateYearTarget = nextYear;      // current exists → existing next-year logic
                    vm.CanCreateYear = true;
                }
                else
                {
                    vm.CreateYearTarget = nextYear;      // both exist → show disabled, display next year
                    vm.CanCreateYear = false;
                }

                if (vm.Years.Count > 0)
                {
                    var currentWeek = await da.ScheduleGetCurrentWeekNo(sectorCode);

                    if (currentWeek != null && vm.Years.Any(y => y.Year == currentWeek.Year))
                    {
                        vm.SelectedYear = currentWeek.Year;
                    }
                    else
                    {
                        vm.SelectedYear = vm.Years[0].Year;
                    }

                    vm.Months = await da.ScheduleGetMonths(sectorCode, vm.SelectedYear.Value);

                    if (vm.Months.Count > 0)
                    {
                        if (currentWeek != null && currentWeek.Year == vm.SelectedYear && vm.Months.Any(m => m.MonthNo == currentWeek.MonthNo))
                        {
                            vm.SelectedFromMonth = currentWeek.MonthNo;
                        }
                        else
                        {
                            vm.SelectedFromMonth = vm.Months[0].MonthNo;
                        }

                        vm.Weeks = await da.ScheduleGetWeeks(sectorCode, vm.SelectedYear.Value, vm.SelectedFromMonth.Value);
                    }
                }
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetMonths(short year)
        {
            var vm = new CalendarVM();
            vm.SelectedYear = year;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Months = await da.ScheduleGetMonths(sectorCode, year);
            }

            if (vm.Months.Count > 0)
            {
                vm.SelectedFromMonth = vm.Months[0].MonthNo;
            }

            return PartialView("CalendarMonths", vm);
        }

        [HttpPost]
        public async Task<IActionResult> GetWeeks(short year, byte fromMonth)
        {
            var vm = new CalendarVM();
            vm.SelectedYear = year;
            vm.SelectedFromMonth = fromMonth;

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Weeks = await da.ScheduleGetWeeks(sectorCode, year, fromMonth);
            }

            return PartialView("CalendarCards", vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateYear(short year)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.ScheduleInsertYear(sectorCode, year);
                    await da.WeekInsertYear(sectorCode, year);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(int scheduleID, short year, byte fromMonth)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    await da.ScheduleToggleLock(scheduleID);
                }

                return await GetWeeks(year, fromMonth);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
