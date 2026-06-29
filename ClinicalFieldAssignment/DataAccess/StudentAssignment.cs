using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.StudentAssignment;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<Division>> DivisionGetAll(string sectorCode)
        {
            var result = await conn.QueryAsync<Division>(
                "spDivisionGetAll",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<AssignmentCell>> StudentAssignmentGetGrid(string sectorCode, int divisionID, short year, byte month)
        {
            var result = await conn.QueryAsync<AssignmentCell>(
                "spStudentAssignmentGetGrid",
                new { SectorCode = sectorCode, DivisionID = divisionID, Year = year, Month = month },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<AssignmentStudent>> StudentAssignmentGetAvailable(string sectorCode, int scheduleID)
        {
            var result = await conn.QueryAsync<AssignmentStudent>(
                "spStudentAssignmentGetAvailable",
                new { SectorCode = sectorCode, ScheduleID = scheduleID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<AssignmentStudent>> StudentAssignmentGetAllocated(int weekID)
        {
            var result = await conn.QueryAsync<AssignmentStudent>(
                "spStudentAssignmentGetAllocated",
                new { WeekID = weekID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task StudentAssignmentAllocate(int weekID, int studentID)
        {
            await conn.ExecuteAsync(
                "spStudentAssignmentAllocate",
                new { WeekID = weekID, StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task WeekToggleLock(int weekID)
        {
            await conn.ExecuteAsync(
                "spWeekToggleLock",
                new { WeekID = weekID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentAssignmentDeallocateAll(int weekID)
        {
            await conn.ExecuteAsync(
                "spStudentAssignmentDeallocateAll",
                new { WeekID = weekID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentAssignmentDeallocate(int weekID, int studentID)
        {
            await conn.ExecuteAsync(
                "spStudentAssignmentDeallocate",
                new { WeekID = weekID, StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentAssignmentUpdateMax(int weekID, byte studentCount)
        {
            await conn.ExecuteAsync(
                "spStudentAssignmentUpdateMax",
                new { WeekID = weekID, StudentCount = studentCount },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<AssignmentCapacity> StudentAssignmentGetCapacity(int weekID)
        {
            return await conn.QuerySingleAsync<AssignmentCapacity>(
                "spStudentAssignmentGetCapacity",
                new { WeekID = weekID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<List<TransferTarget>> StudentAssignmentGetTransferTargets(int scheduleID, int divisionID, int excludeWeekID)
        {
            var result = await conn.QueryAsync<TransferTarget>(
                "spStudentAssignmentGetTransferTargets",
                new { ScheduleID = scheduleID, DivisionID = divisionID, ExcludeWeekID = excludeWeekID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task StudentAssignmentTransfer(int sourceWeekID, int targetWeekID, int studentID)
        {
            await conn.ExecuteAsync(
                "spStudentAssignmentTransfer",
                new { SourceWeekID = sourceWeekID, TargetWeekID = targetWeekID, StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<List<AssignmentStudent>> StudentAssignmentGetAllStudents(string sectorCode)
        {
            var result = await conn.QueryAsync<AssignmentStudent>(
                "spStudentAssignmentGetAllStudents",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<StudentSchedule>> StudentAssignmentGetStudentSchedules(string sectorCode, short year)
        {
            var result = await conn.QueryAsync<StudentSchedule>(
                "spStudentAssignmentGetStudentSchedules",
                new { SectorCode = sectorCode, Year = year },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
