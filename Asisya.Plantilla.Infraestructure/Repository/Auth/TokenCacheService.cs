using Asisya.Plantilla.Infraestructure.Interfaces.Auth;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asisya.Plantilla.Infraestructure.Repository.Auth
{
    public class TokenCacheService : ITokenCacheService
    {
        private readonly IDistributedCache _cache;
        private const string RefreshTokenPrefix = "refresh_token";
        private const string TokenToUserPrefix = "token_to_user";

        public TokenCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task StoreRefreshTokenAsync(string username, string refreshToken, TimeSpan expiry)
        {
            var userKey = GetUserKey(username);
            var tokenKey = GetTokenKey(refreshToken);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiry
            };

            await _cache.SetStringAsync(userKey, refreshToken, options);
            await _cache.SetStringAsync(tokenKey, username, options);
        }

        public async Task<string?> GetRefreshTokenAsync(string username)
        {
            var key = GetUserKey(username);
            return await _cache.GetStringAsync(key);
        }

        public async Task<bool> ValidateRefreshTokenAsync(string username, string refreshToken)
        {
            var storedToken = await GetRefreshTokenAsync(username);

            if (string.IsNullOrEmpty(storedToken))
                return false;

            return storedToken == refreshToken;
        }

        public async Task RevokeRefreshTokenAsync(string username)
        {
            var currentToken = await GetRefreshTokenAsync(username);

            var userKey = GetUserKey(username);
            await _cache.RemoveAsync(userKey);

            if (!string.IsNullOrEmpty(currentToken))
            {
                var tokenKey = GetTokenKey(currentToken);
                await _cache.RemoveAsync(tokenKey);
            }
        }

        public async Task<string?> GetUsernameByRefreshTokenAsync(string refreshToken)
        {
            var key = GetTokenKey(refreshToken);
            return await _cache.GetStringAsync(key);
        }

        private string GetUserKey(string username)
        {
            return $"{RefreshTokenPrefix}:{username.ToLowerInvariant()}";
        }

        private string GetTokenKey(string refreshToken)
        {
            return $"{TokenToUserPrefix}:{refreshToken}";
        }
    }
}
