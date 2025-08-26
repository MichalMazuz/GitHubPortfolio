# GitHub Portfolio App

## Description
This application is designed for developers who want to display their development portfolio on their own website. It connects to the developer's personal GitHub account and retrieves information about their repositories and activities.

## Features
- Display all repositories from the GitHub account.
- Show details for each repository:
  - Programming languages used
  - Date of the last commit
  - Number of stars
  - Number of pull requests
  - Repository URL
- Search public repositories on GitHub with optional filters: name, language, and username.
- Cache repository data for improved performance.

## Project Structure
- `Service` (Class Library) – handles GitHub API integration using Octokit.
- `Web API` – provides API endpoints using the Service.

## Packages
- [Octokit.NET](https://octokitnet.readthedocs.io/en/latest) – used for interacting with GitHub API.

## Authentication
To access private repositories or account-specific data, a personal access token is required. Store the token securely in `secrets.json` or environment variables. **Never include the token directly in the source code.**

## API Endpoints
- `GetPortfolio` – returns the list of repositories with all related details.
- `SearchRepositories` – returns public repositories matching search criteria.
