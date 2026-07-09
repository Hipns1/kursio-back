using Asisya.Plantilla.Domain.Dto.Profiling;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Asisya.Plantilla.Infraestructure.Repository.Profiling
{
    public class RoleModuleQueryRepository : IRoleModuleQueryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public RoleModuleQueryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IReadOnlyList<ModuleDTO>> GetModulesByRoleIdsAsync(List<long> roleIds)
        {
            const string sql = @"
                SELECT DISTINCT 
                    m.""Id"",
                    m.""Name"",
                    m.""Path"",
                    m.""Icon"",
                    m.""Component"",
                    m.""IsExcludeNav"",
                    m.""Level""
                FROM 
                    prof.""RoleModule"" AS rm
                INNER JOIN 
                    prof.""Module"" AS m ON rm.""ModuleId"" = m.""Id""
                WHERE 
                    rm.""RoleId"" = ANY(@RoleIds);
            ";

            using IDbConnection connection = new NpgsqlConnection(_connectionString);
            var modules = await connection.QueryAsync<ModuleDTO>(
                sql,
                new { RoleIds = roleIds }
            );

            return modules.ToList();
        }
    }
}
