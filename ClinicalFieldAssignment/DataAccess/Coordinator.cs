using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.Coordinator;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<Coordinator>> CoordinatorGetAll(string sectorCode)
        {
            var result = await conn.QueryAsync<Coordinator>(
                "spCoordinatorGetAll",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task CoordinatorInsert(Coordinator coordinator)
        {
            await conn.ExecuteAsync(
                "spCoordinatorInsert",
                new
                {
                    coordinator.UnitID,
                    coordinator.SectorCode,
                    coordinator.CoordinatorPERNR,
                    coordinator.FromDate,
                    coordinator.ToDate
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task CoordinatorUpdate(Coordinator coordinator)
        {
            await conn.ExecuteAsync(
                "spCoordinatorUpdate",
                new
                {
                    coordinator.UnitID,
                    coordinator.SectorCode,
                    coordinator.CoordinatorPERNR,
                    coordinator.OldCoordinatorPERNR,
                    coordinator.FromDate,
                    coordinator.ToDate,
                    coordinator.OldFromDate
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task CoordinatorDelete(string unitID, string sectorCode, string coordinatorPERNR, DateTime fromDate)
        {
            await conn.ExecuteAsync(
                "spCoordinatorDelete",
                new { UnitID = unitID, SectorCode = sectorCode, CoordinatorPERNR = coordinatorPERNR, FromDate = fromDate },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<List<Employee>> EmployeeGetAll()
        {
            var result = await conn.QueryAsync<Employee>(
                "spEmployeeGetAll",
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
