using Dapper;
using System.Data;
using ClinicalFieldAssignment.Models.Student;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal async Task<List<StudentInstitute>> StudentInstituteGetAll(string sectorCode)
        {
            var result = await conn.QueryAsync<StudentInstitute>(
                "spStudentInstituteGetAll",
                new { SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
            return result.ToList();
        }

        internal async Task<int> StudentInstituteInsert(StudentInstitute studentInstitute)
        {
            return await conn.ExecuteScalarAsync<int>(
                "spStudentInstituteInsert",
                new
                {
                    studentInstitute.SectorCode,
                    studentInstitute.StudentInstituteDesc
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentInstituteUpdate(StudentInstitute studentInstitute)
        {
            await conn.ExecuteAsync(
                "spStudentInstituteUpdate",
                new
                {
                    studentInstitute.StudentInstituteID,
                    studentInstitute.SectorCode,
                    studentInstitute.StudentInstituteDesc
                },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentInstituteDelete(int studentInstituteID, string sectorCode)
        {
            await conn.ExecuteAsync(
                "spStudentInstituteDelete",
                new { StudentInstituteID = studentInstituteID, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }

        internal async Task StudentInstituteUndelete(int studentInstituteID, string sectorCode)
        {
            await conn.ExecuteAsync(
                "spStudentInstituteUndelete",
                new { StudentInstituteID = studentInstituteID, SectorCode = sectorCode },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
