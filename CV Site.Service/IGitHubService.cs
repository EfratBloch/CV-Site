using CV_Site.Service.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CV_Site.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryDto>> GetPortfolioAsync();

        Task<List<RepositoryDto>> SearchRepositoriesAsync(
            string? repositoryName,
            string? language,
            string? userName);
        Task<DateTimeOffset?> GetLastUserActivityDateAsync();
    }
}
