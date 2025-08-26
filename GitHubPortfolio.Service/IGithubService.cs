using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GitHubPortfolio.Service
{
    public interface IGithubService
    {
        Task<List<RepositoryDto>> GetPortfolioAsync();
        Task<List<RepositoryDto>> SearchRepositoriesAsync(string name = null, string language = null, string user = null);
        

    }
}
