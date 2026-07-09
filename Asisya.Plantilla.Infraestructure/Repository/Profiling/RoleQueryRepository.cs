using Asisya.Plantilla.Domain.Dto.Auth;
using Asisya.Plantilla.Infraestructure.Interfaces.Profiling;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Repository.Profiling
{
    public class RoleQueryRepository : IRoleQueryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public RoleQueryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IReadOnlyList<RoleResult>> GetRolesByNamesAsync(IEnumerable<string> roleNames)
        {
            if (roleNames == null || !roleNames.Any())
            {
                return new List<RoleResult>();
            }

            const string sql = @"
                SELECT 
                    r.""Id"" AS Id,
                    r.""Name"" AS Name
                FROM 
                    prof.""Role"" AS r
                WHERE 
                    r.""Name"" = ANY(@RoleNames);
            ";

            using IDbConnection connection = new NpgsqlConnection(_connectionString);

            var roles = await connection.QueryAsync<RoleResult>(
                sql,
                new { RoleNames = roleNames.ToList() }
            );

            return roles.ToList();
        }
    }
}
