
using GitHubPortfolio.API.CachedServices;
using GitHubPortfolio.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<GitHubIntegrationOptions>(builder.Configuration.GetSection(nameof(GitHubIntegrationOptions)));
//builder.Services.AddGitHubIntegration(options=>builder.Configuration.GetSection(nameof(GitHubIntegrationOptions)).Bind(options));

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IGithubService, GitHubService>();
builder.Services.Decorate<IGithubService,CachedGitHubService>();
builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();  
builder.Services.AddSwaggerGen();            

var token = builder.Configuration["GitHubToken"];

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();              
    app.UseSwaggerUI();              
}

app.UseHttpsRedirection();

app.MapControllers();


app.Run();

