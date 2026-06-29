using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.Student;

namespace ClinicalFieldAssignment.Controllers
{
    public class StudentInstituteController : RootController
    {
        public async Task<IActionResult> StudentInstitute()
        {
            var vm = new StudentInstituteVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.StudentInstitutes = await da.StudentInstituteGetAll(sectorCode);
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(StudentInstitute studentInstitute)
        {
            try
            {
                studentInstitute.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentInstituteInsert(studentInstitute);
                }

                return await GetStudentInstituteTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(StudentInstitute studentInstitute)
        {
            try
            {
                studentInstitute.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentInstituteUpdate(studentInstitute);
                }

                return await GetStudentInstituteTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int studentInstituteID)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentInstituteDelete(studentInstituteID, sectorCode);
                }

                return await GetStudentInstituteTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Undelete(int studentInstituteID)
        {
            try
            {
                var sectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentInstituteUndelete(studentInstituteID, sectorCode);
                }

                return await GetStudentInstituteTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private async Task<IActionResult> GetStudentInstituteTablePartial()
        {
            var vm = new StudentInstituteVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.StudentInstitutes = await da.StudentInstituteGetAll(sectorCode);
            }

            return PartialView("StudentInstituteTable", vm);
        }
    }
}
