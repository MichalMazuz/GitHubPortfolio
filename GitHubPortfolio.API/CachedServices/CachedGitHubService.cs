using GitHubPortfolio.Service;
using Microsoft.Extensions.Caching.Memory;

namespace GitHubPortfolio.API.CachedServices
{
    public class CachedGitHubService : IGithubService
    {
        private readonly IGithubService _githubService;
        private readonly IMemoryCache _memoryCache;

        private const string UserPortfolioKey = "UserPortfolioKey";
        public CachedGitHubService(IGithubService githubService,IMemoryCache memoryCache)
        {
            _githubService = githubService;   
            _memoryCache = memoryCache;
        }
        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            if (_memoryCache.TryGetValue(UserPortfolioKey, out List<RepositoryDto> repositoryDto))
                return repositoryDto;
            var chacheOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromSeconds(30)).SetSlidingExpiration(TimeSpan.FromSeconds(10));
            repositoryDto=await _githubService.GetPortfolioAsync();
            _memoryCache.Set(UserPortfolioKey, repositoryDto);
            return repositoryDto;
        }

        public Task<List<RepositoryDto>> SearchRepositoriesAsync(string name = null, string language = null, string user = null)
        {
            return _githubService.SearchRepositoriesAsync(name, language, user);    
        }
    }
}
