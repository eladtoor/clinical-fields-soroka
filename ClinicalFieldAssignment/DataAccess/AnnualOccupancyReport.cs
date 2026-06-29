using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.AnnualOccupancyReport;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<AnnualOccupancyReportRow>> AnnualOccupancyReportGet(string sectorCode, int divisionID, short year, int? studentInstituteID = null)
        {
            var result = await conn.QueryAsync<AnnualOccupancyReportRow>(
                "spAnnualOccupancyReportGet",
                new { SectorCode = sectorCode, DivisionID = divisionID, Year = year, StudentInstituteID = studentInstituteID },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<List<AnnualOccupancyReportCoordinator>> AnnualOccupancyReportGetCoordinators(string sectorCode, short year)
        {
            var result = await conn.QueryAsync<AnnualOccupancyReportCoordinator>(
                "spAnnualOccupancyReportGetCoordinators",
                new { SectorCode = sectorCode, Year = year },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
