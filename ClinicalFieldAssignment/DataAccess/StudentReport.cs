using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.StudentReport;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<StudentReportAssignment>> StudentReportGetAssignments(string sectorCode, int studentID)
        {
            var result = await conn.QueryAsync<StudentReportAssignment>(
                "spStudentReportGetAssignments",
                new { SectorCode = sectorCode, StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
