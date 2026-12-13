using CV_Site.Service;
using CV_Site.Service.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        private const string PortfolioCacheKey = "portfolio";

        public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            // 1. מתי הפעולה האחרונה של המשתמש ב-GitHub?
            var lastActivity = await _inner.GetLastUserActivityDateAsync();

            // 2. בדיקה במגירה
            if (_cache.TryGetValue(PortfolioCacheKey, out PortfolioCacheEntry? entry)
                && entry != null)
            {
                // 3. אם לא היה שינוי מאז השמירה - מחזירים מהמגירה
                if (entry.LastActivityAtSave == lastActivity)
                {
                    return entry.Portfolio;
                }
            }

            // 4א. אין במגירה, או שהיה שינוי - שולפים מחדש
            var portfolio = await _inner.GetPortfolioAsync();

            // 4ב. שומרים עם "מה שרשום ביומן" עכשיו
            var newEntry = new PortfolioCacheEntry
            {
                Portfolio = portfolio,
                LastActivityAtSave = lastActivity
            };
            _cache.Set(PortfolioCacheKey, newEntry, TimeSpan.FromMinutes(30));

            // 4ג. החזרה
            return portfolio;
        }

        public Task<List<RepositoryDto>> SearchRepositoriesAsync(
            string? repositoryName, string? language, string? userName)
        {
            // חיפוש לא נשמר ב-Cache - מעבירים ישר למקורי
            return _inner.SearchRepositoriesAsync(repositoryName, language, userName);
        }
        public Task<DateTimeOffset?> GetLastUserActivityDateAsync()
        {
            return _inner.GetLastUserActivityDateAsync();
        }
    }
    internal class PortfolioCacheEntry
    {
        public List<RepositoryDto> Portfolio { get; set; } = new();
        public DateTimeOffset? LastActivityAtSave { get; set; }
    }
}
