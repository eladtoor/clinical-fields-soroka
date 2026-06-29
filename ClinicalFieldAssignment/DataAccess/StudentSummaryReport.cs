using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.StudentSummaryReport;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<StudentSummaryReportAssignment>> StudentSummaryReportGetAssignments(string sectorCode, short year, int? studentInstituteID = null)
        {
            var result = await conn.QueryAsync<StudentSummaryReportAssignment>(
                "spStudentSummaryReportGetAssignments",
                new { SectorCode = sectorCode, Year = year, StudentInstituteID = studentInstituteID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
