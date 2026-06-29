using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.Student;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<Student>> StudentGetAll(string sectorCode)
        {
            var result = await conn.QueryAsync<Student>(
                "spStudentGetAll",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<Student?> StudentGetByID(int studentID)
        {
            return await conn.QueryFirstOrDefaultAsync<Student>(
                "spStudentGetByID",
                new { StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<int> StudentInsert(Student student)
        {
            return await conn.ExecuteScalarAsync<int>(
                "spStudentInsert",
                new
                {
                    student.SectorCode,
                    student.IDCard,
                    student.FirstName,
                    student.LastName,
                    student.Email,
                    student.Phone,
                    student.SchoolYear,
                    student.Remarks,
                    student.StudentInstituteID,
                    student.Gender,
                    student.OriginalCity
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentUpdate(Student student)
        {
            await conn.ExecuteAsync(
                "spStudentUpdate",
                new
                {
                    student.StudentID,
                    student.SectorCode,
                    student.IDCard,
                    student.FirstName,
                    student.LastName,
                    student.Email,
                    student.Phone,
                    student.SchoolYear,
                    student.Remarks,
                    student.StudentInstituteID,
                    student.Gender,
                    student.OriginalCity
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentDelete(int studentID)
        {
            await conn.ExecuteAsync(
                "spStudentDelete",
                new { StudentID = studentID },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task<List<StudentInstitute>> StudentInstituteGetBySectorCode(string sectorCode)
        {
            var result = await conn.QueryAsync<StudentInstitute>(
                "spStudentInstituteGetBySectorCode",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }
    }
}
