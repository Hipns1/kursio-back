using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Interfaces.Auth
{
    public interface ITokenCacheService
    {
        Task StoreRefreshTokenAsync(string username, string refreshToken, TimeSpan expiry);
        Task<string?> GetRefreshTokenAsync(string username);
        Task<bool> ValidateRefreshTokenAsync(string username, string refreshToken);
        Task RevokeRefreshTokenAsync(string username);
        Task<string?> GetUsernameByRefreshTokenAsync(string refreshToken);
    }
}
