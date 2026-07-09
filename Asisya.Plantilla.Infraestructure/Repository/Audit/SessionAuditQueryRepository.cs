using Asisya.Plantilla.Domain.Dto.SessionAudits;
using Asisya.Plantilla.Infraestructure.Interfaces.Audit;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Asisya.Plantilla.Infraestructure.Repository.Audit
{
    public class SessionAuditQueryRepository : ISessionAuditQueryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public SessionAuditQueryRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<SessionAuditDTO> GetSessionAuditById(long id)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            var sql = "SELECT * FROM auth.\"SessionAudits\" WHERE \"Id\" = @Id";
            return await connection.QueryFirstOrDefaultAsync<SessionAuditDTO>(sql, new { Id = id });
        }

        public async Task<IReadOnlyList<SessionAuditDTO>> GetAllSessionAudit()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            var sql = "SELECT * FROM auth.\"SessionAudits\"";
            var result = await connection.QueryAsync<SessionAuditDTO>(sql);
            return result.ToList();
        }
    }
}
