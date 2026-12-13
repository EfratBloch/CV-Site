using CV_Site.Service.Models;
using CVSite.Service;
using Microsoft.Extensions.Options;
using Octokit;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
namespace CV_Site.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubOptions _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options.Value;

            _client = new GitHubClient(new ProductHeaderValue("CVSite"))
            {
                Credentials = new Credentials(_options.Token)
            };
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            Console.WriteLine(">>> פונה ל-GitHub");
            // 1. שליפת כל ה-repositories של המשתמש
            var repositories = await _client.Repository.GetAllForUser(_options.UserName);

            // 2. רשימה ריקה לתוצאות
            var result = new List<RepositoryDto>();

            // 3. מעבר על כל repository
            foreach (var repo in repositories)
            {
                var owner = repo.Owner.Login;
                var name = repo.Name;

                // 3א. מה שכבר קיים בתוך האובייקט repo
                var dto = new RepositoryDto
                {
                    Name = name,
                    Owner = owner,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
                    Stars = repo.StargazersCount
                };

                // 3ב. שפות - קריאה נפרדת
                var languages = await _client.Repository.GetAllLanguages(owner, name);
                dto.Languages = languages.Select(l => l.Name).ToList();

                // 3ג. Pull Requests - קריאה נפרדת
                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    owner, name,
                    new PullRequestRequest { State = ItemStateFilter.All });
                dto.PullRequestsCount = pullRequests.Count;

                // 3ד. קומיט אחרון - קריאה נפרדת (בפונקציית עזר)
                dto.LastCommitDate = await GetLastCommitDateAsync(owner, name);

                // 3ה. הוספה לתוצאות
                result.Add(dto);
            }

            // 4. החזרת הרשימה
            return result;
        }
        private async Task<DateTimeOffset?> GetLastCommitDateAsync(string owner, string name)
        {
            try
            {
                var commits = await _client.Repository.Commit.GetAll(
                    owner, name,
                    new ApiOptions { PageSize = 1, PageCount = 1 });

                return commits.FirstOrDefault()?.Commit.Author.Date;
            }
            catch (ApiException)
            {
                // repository ריק (בלי קומיטים) - GitHub מחזיר שגיאה
                return null;
            }
        }

        public async Task<List<RepositoryDto>> SearchRepositoriesAsync(
            string? repositoryName, string? language, string? userName)
        {
            // 1. אם לא נשלח שום מסנן - אין על מה לחפש
            if (string.IsNullOrWhiteSpace(repositoryName)
                && string.IsNullOrWhiteSpace(language)
                && string.IsNullOrWhiteSpace(userName))
            {
                return new List<RepositoryDto>();
            }
            // 2. טופס חיפוש
            var request = new SearchRepositoriesRequest(repositoryName ?? string.Empty);
            if (!string.IsNullOrWhiteSpace(repositoryName))
            {
                request.In = new[] { InQualifier.Name };
            }
            // 4. סינון לפי שפה
            if (!string.IsNullOrWhiteSpace(language))
            {
                if (Enum.TryParse<Language>(language, true, out var parsedLanguage))
                {
                    request.Language = parsedLanguage;
                }
                else
                {
                    return new List<RepositoryDto>();
                }
            }
            // 5. סינון לפי שם משתמש
            if (!string.IsNullOrWhiteSpace(userName))
            {
                request.User = userName;
            }
            // 6. שליחה ל-GitHub
            var searchResult = await _client.Search.SearchRepo(request);

            // 7. מילוי כרטיסים
            var result = new List<RepositoryDto>();

            foreach (var repo in searchResult.Items)
            {
                var dto = new RepositoryDto
                {
                    Name = repo.Name,
                    Owner = repo.Owner.Login,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage,
                    Stars = repo.StargazersCount,
                    LastCommitDate = repo.PushedAt
                };

                if (!string.IsNullOrWhiteSpace(repo.Language))
                {
                    dto.Languages.Add(repo.Language);
                }
                result.Add(dto);
            }

            // 8. החזרה
            return result;
        }

        public async Task<DateTimeOffset?> GetLastUserActivityDateAsync()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _options.UserName,
                new ApiOptions { PageSize = 1, PageCount = 1 });

            return events.FirstOrDefault()?.CreatedAt;
        }
    }
}
