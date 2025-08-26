using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public static class Extenensions
    {
        public static void AddGitHubIntegration(this IServiceCollection services,Action<GitHubIntegrationOptions> configureOptions)
        {
            services.Configure(configureOptions);
            services.AddScoped<IGithubService,GitHubService>();
        }
    }
}
