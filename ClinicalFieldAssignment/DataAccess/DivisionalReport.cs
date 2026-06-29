using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.DivisionalReport;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<DivisionalReportRow>> DivisionalReportGet(string sectorCode, int divisionID, short year, int? studentInstituteID)
        {
            var result = await conn.QueryAsync<DivisionalReportRow>(
                "spDivisionalReportGet",
                new { SectorCode = sectorCode, DivisionID = divisionID, Year = year, StudentInstituteID = studentInstituteID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
