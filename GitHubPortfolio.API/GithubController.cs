using GitHubPortfolio.Service;
using Microsoft.AspNetCore.Mvc;

namespace GitHubPortfolio.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class GithubController : ControllerBase
    {
        private readonly IGithubService _githubService;

        public GithubController(IGithubService githubService)
        {
            _githubService = githubService;
        }
        [HttpGet("GetPortfolio")]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _githubService.GetPortfolioAsync();
            if (result == null || result.Count == 0)
            {
                return NotFound("No repositories found.");
            }
            return Ok(result);
        }

        [HttpGet("SearchRepositories")]
        public async Task<IActionResult> SearchRepositories([FromQuery] string name = "",[FromQuery] string language = "",[FromQuery] string user = "")
        {
            var repositories = await _githubService.SearchRepositoriesAsync(name, language, user);
            if (repositories == null || repositories.Count() == 0)
            {
                return NotFound("No repositories found matching the search criteria.");
            }
            return Ok(repositories);
        }

      
    }
}
