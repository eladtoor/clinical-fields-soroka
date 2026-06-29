using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.Unit;
using ClinicalFieldAssignment.Models.Coordinator;

namespace ClinicalFieldAssignment.Controllers
{
    public class UnitController : RootController
    {
        public async Task<IActionResult> Unit()
        {
            var vm = new UnitVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Units = await da.UnitGetAll(sectorCode);
                vm.Coordinators = await da.CoordinatorGetAll(sectorCode);
                vm.Employees = await da.EmployeeGetAll();
                vm.Divisions = await da.DivisionGetAll(sectorCode);
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Unit unit)
        {
            try
            {
                unit.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.UnitUpdate(unit);
                }

                return await GetUnitTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string unitID)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.UnitDelete(unitID, sectorCode);
                }

                return await GetUnitTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Undelete(string unitID)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.UnitUndelete(unitID, sectorCode);
                }

                return await GetUnitTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CoordinatorInsert(Coordinator coordinator)
        {
            try
            {
                coordinator.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.CoordinatorInsert(coordinator);
                }

                return await GetUnitCoordDataPartial(coordinator.UnitID);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CoordinatorUpdate(Coordinator coordinator)
        {
            try
            {
                coordinator.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.CoordinatorUpdate(coordinator);
                }

                return await GetUnitCoordDataPartial(coordinator.UnitID);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CoordinatorDelete(string unitID, string coordinatorPERNR, DateTime fromDate)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.CoordinatorDelete(unitID, sectorCode, coordinatorPERNR, fromDate);
                }

                return await GetUnitCoordDataPartial(unitID);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private async Task<IActionResult> GetUnitTablePartial()
        {
            var vm = new UnitVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Units = await da.UnitGetAll(sectorCode);
                vm.Coordinators = await da.CoordinatorGetAll(sectorCode);
                vm.Employees = await da.EmployeeGetAll();
                vm.Divisions = await da.DivisionGetAll(sectorCode);
            }

            return PartialView("UnitTable", vm);
        }

        private async Task<IActionResult> GetUnitCoordDataPartial(string unitId)
        {
            var sectorCode = Session.GetString("SectorCode");
            List<Coordinator> coordinators;
            using (var da = new DataAccess())
            {
                coordinators = await da.CoordinatorGetAll(sectorCode);
            }

            var filtered = coordinators
                .Where(c => c.UnitID == unitId && (c.ToDate == null || c.ToDate >= DateTime.Today))
                .ToList();

            ViewData["UnitID"] = unitId;
            return PartialView("UnitCoordData", filtered);
        }
    }
}
