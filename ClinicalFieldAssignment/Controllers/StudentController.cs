using Microsoft.AspNetCore.Mvc;
using ClinicalFieldAssignment.Models.Student;

namespace ClinicalFieldAssignment.Controllers
{
    public class StudentController : RootController
    {
        public async Task<IActionResult> Student()
        {
            var vm = new StudentVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Students = await da.StudentGetAll(sectorCode);
                vm.StudentInstitutes = await da.StudentInstituteGetBySectorCode(sectorCode);
            }

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Student student)
        {
            try
            {
                student.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentInsert(student);
                }

                return await GetStudentTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(Student student)
        {
            try
            {
                student.SectorCode = Session.GetString("SectorCode");
                using (var da = new DataAccess())
                {
                    await da.StudentUpdate(student);
                }

                return await GetStudentTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int studentID)
        {
            try
            {
                using (var da = new DataAccess())
                {
                    await da.StudentDelete(studentID);
                }

                return await GetStudentTablePartial();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private async Task<IActionResult> GetStudentTablePartial()
        {
            var vm = new StudentVM();

            var sectorCode = Session.GetString("SectorCode");
            using (var da = new DataAccess())
            {
                vm.Students = await da.StudentGetAll(sectorCode);
                vm.StudentInstitutes = await da.StudentInstituteGetBySectorCode(sectorCode);
            }

            return PartialView("StudentTable", vm);
        }
    }
}
