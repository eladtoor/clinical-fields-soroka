using ClinicalFieldAssignment.Models.Student;
using Dapper;
using System.Data;

namespace ClinicalFieldAssignment
{
    internal partial class DataAccess
    {
        internal string? Admin(string UserName)
        {
            var result = conn.Query<string?>("spAdmin", new { UserName }, commandType: CommandType.StoredProcedure);

            return result.SingleOrDefault();
        }
    }
}
