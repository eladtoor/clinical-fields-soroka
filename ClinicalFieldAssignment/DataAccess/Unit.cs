using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.Unit;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<Unit>> UnitGetAll(string sectorCode)
        {
            var result = await conn.QueryAsync<Unit>(
                "spUnitGetAll",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task UnitUpdate(Unit unit)
        {
            await conn.ExecuteAsync(
                "spUnitUpdate",
                new
                {
                    unit.UnitID,
                    unit.SectorCode,
                    unit.DefaultStudentCount
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task UnitDelete(string unitID, string sectorCode)
        {
            await conn.ExecuteAsync(
                "spUnitDelete",
                new { UnitID = unitID, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task UnitUndelete(string unitID, string sectorCode)
        {
            await conn.ExecuteAsync(
                "spUnitUndelete",
                new { UnitID = unitID, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
