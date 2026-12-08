using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

/// <summary>
/// Summary description for RateLimiter
/// </summary>
public static class RateLimiter
{
    private static readonly MemoryCache cache = MemoryCache.Default;
    private const int REQUEST_LIMIT = 5; // Max number of submissions allowed
    private const int TIME_WINDOW = 5;
    public static bool IsRateLimited(string cacheKey)
    {
        int count = cache.Contains(cacheKey) ? (int)cache.Get(cacheKey) : 0;

        if (count >= REQUEST_LIMIT)
        {
            return true;
        }

        
        cache.Set(cacheKey, count + 1, DateTimeOffset.Now.AddMinutes(TIME_WINDOW));
        return false;
    }
}