using Microsoft.Extensions.Options;
using Octokit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public class GitHubService: IGithubService
    {
        private readonly GitHubClient _gitHubClient;
        private readonly GitHubIntegrationOptions _integrationOptions;

        public GitHubService(IOptions<GitHubIntegrationOptions> integrationOptions)
        {
            _integrationOptions = integrationOptions.Value;
            _gitHubClient = new GitHubClient(new ProductHeaderValue("GitHubPortfolioApp"))  // יצירת GitHubClient עם GitHub API URL
            {
                Credentials = new Credentials(_integrationOptions.Token)
            };// הכנס כאן את ה-token שלך
            
        }


        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            if (string.IsNullOrEmpty(_integrationOptions.UserName))
            {
                throw new ArgumentException("GitHub username is not provided.");
            }

            var repositories = await _gitHubClient.Repository.GetAllForUser(_integrationOptions.UserName);
            return await ConvertToRepositoryDetails(repositories);
        }
        public async Task<List<RepositoryDto>> SearchRepositoriesAsync(string name = null, string language = null, string user = null)
        {
            var searchTerms = new List<string>();

            if (!string.IsNullOrEmpty(name))
                searchTerms.Add(name);

            if (!string.IsNullOrEmpty(user))
                searchTerms.Add($"user:{user}");

            if (!searchTerms.Any())
                searchTerms.Add("stars:>=0");

            var searchQuery = string.Join(" ", searchTerms);
            Console.WriteLine($"Search query: {searchQuery}");

            var request = new SearchRepositoriesRequest(searchQuery);
            var searchResult = await _gitHubClient.Search.SearchRepo(request);
            var repositories = searchResult.Items ?? new List<Repository>();

            if (!string.IsNullOrEmpty(language))
            {
                var languagesToSearch = language.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                var filteredRepositories = await Task.WhenAll(repositories.Select(async repo =>
                {
                    var repoLanguages = await _gitHubClient.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);
                    return languagesToSearch.All(lang => repoLanguages.Any(rl =>
                        string.Equals(rl.Name, lang, StringComparison.OrdinalIgnoreCase))) ? repo : null;
                }));

                repositories = filteredRepositories.Where(repo => repo != null).ToList();
            }

            return await ConvertToRepositoryDetails(repositories);
        }
        private async Task<List<RepositoryDto>> ConvertToRepositoryDetails(IEnumerable<Repository> repositories)
        {
            var result = new List<RepositoryDto>();
            foreach (var repository in repositories)
            {
                var languages = await _gitHubClient.Repository.GetAllLanguages(repository.Owner.Login, repository.Name);

                DateTimeOffset? lastCommitDate = null;
                try
                {
                    var commits = await _gitHubClient.Repository.Commit.GetAll(repository.Owner.Login, repository.Name);
                    var lastCommit = commits.FirstOrDefault();
                    lastCommitDate = lastCommit?.Commit.Author.Date;
                }
                catch (Octokit.ApiException ex) when (ex.Message.Contains("Git Repository is empty"))
                {
                    // ריפו ריק – פשוט מתעלמים מהקומיטים
                    lastCommitDate = null;
                }

                int pullRequestsCount = 0;
                try
                {
                    var pulls = await _gitHubClient.PullRequest.GetAllForRepository(repository.Owner.Login, repository.Name);
                    pullRequestsCount = pulls.Count;
                }
                catch
                {
                    pullRequestsCount = 0;
                }

                result.Add(new RepositoryDto
                {
                    Name = repository.Name,
                    Stars = repository.StargazersCount,
                    HtmlUrl = repository.HtmlUrl,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommit = lastCommitDate,
                    PullRequestsCount = pullRequestsCount
                });
            }
            return result;
        }

       
    }
}
