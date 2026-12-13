using CV_Site.Service;
using CVSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();
            return Ok(portfolio);
        }
        [HttpGet("search")]
        public async Task<IActionResult> SearchRepositories(
        [FromQuery] string? repositoryName,
        [FromQuery] string? language,
        [FromQuery] string? userName)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(repositoryName, language, userName);
            return Ok(results);
        }
    }
}
