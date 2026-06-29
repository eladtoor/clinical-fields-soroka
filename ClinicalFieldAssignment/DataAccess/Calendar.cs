using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.Calendar;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<ScheduleYear>> ScheduleGetYears(string sectorCode)
        {
            var result = await conn.QueryAsync<ScheduleYear>(
                "spScheduleGetYears",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<ScheduleMonth>> ScheduleGetMonths(string sectorCode, short year)
        {
            var result = await conn.QueryAsync<ScheduleMonth>(
                "spScheduleGetMonths",
                new { SectorCode = sectorCode, Year = year },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<ScheduleCurrentWeek> ScheduleGetCurrentWeekNo(string sectorCode)
        {
            return await conn.QueryFirstOrDefaultAsync<ScheduleCurrentWeek>(
                "spScheduleGetCurrentWeekNo",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<List<Schedule>> ScheduleGetWeeks(string sectorCode, short year, byte fromMonth)
        {
            var result = await conn.QueryAsync<Schedule>(
                "spScheduleGetWeeks",
                new { SectorCode = sectorCode, Year = year, FromMonth = fromMonth },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task ScheduleToggleLock(int scheduleID)
        {
            await conn.ExecuteAsync(
                "spScheduleToggleLock",
                new { ScheduleID = scheduleID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task ScheduleInsertYear(string sectorCode, short year)
        {
            await conn.ExecuteAsync(
                "spScheduleInsertYear",
                new { Year = year, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task WeekInsertYear(string sectorCode, short year)
        {
            await conn.ExecuteAsync(
                "spWeekInsertYear",
                new { Year = year, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
