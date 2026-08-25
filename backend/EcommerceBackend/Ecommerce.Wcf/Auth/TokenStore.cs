using System;
using System.Runtime.Caching;

namespace Ecommerce.Wcf.Auth
{
    // Bearer token store replacing the OWIN cookie authentication used by the
    // Web Forms app. Tokens map to user ids and expire with a sliding window
    // matching the legacy 25-minute session timeout.
    public static class TokenStore
    {
        private const int SlidingMinutes = 25;
        private static readonly MemoryCache Cache = new MemoryCache("auth_tokens");

        public static string Issue(string userId)
        {
            var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            Cache.Set(token, userId, new CacheItemPolicy { SlidingExpiration = TimeSpan.FromMinutes(SlidingMinutes) });
            return token;
        }

        public static string GetUserId(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            return Cache.Get(token) as string;
        }

        public static void Revoke(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                Cache.Remove(token);
            }
        }
    }
}
