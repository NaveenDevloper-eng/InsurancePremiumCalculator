<#
This script will create a repository under your GitHub account using the provided Personal Access Token (PAT),
add it as a remote, and push the local main branch.

Security note: The PAT you enter is used only in this session. Do NOT hardcode tokens in scripts.

Usage:
  1) Install Git (https://git-scm.com/download/win)
  2) Open PowerShell and run:
     Set-Location C:\InsuranceProject
     .\scripts\create_github_repo_and_push.ps1

You'll be prompted for GitHub username, repository name and a PAT with 'repo' scope.
#>

# Check prerequisites
if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Error "Git is not installed or not in PATH. Install Git from https://git-scm.com/download/win and re-run this script."
    exit 1
}

if (-not (Get-Command curl -ErrorAction SilentlyContinue)) {
    Write-Error "curl is required (available in Windows 10+). If missing, install or use PowerShell's Invoke-RestMethod."
    # We'll continue and use Invoke-RestMethod if curl is not available.
}

$username = Read-Host "GitHub username (owner of repo)"
$repoName = Read-Host "Repository name (e.g. insurance-premium-calculator)"
$description = Read-Host "Repository description (optional)"
$private = Read-Host "Private repo? (y/N)"
$privateFlag = $false
if ($private -match '^[yY]') { $privateFlag = $true }

Write-Host "You will be prompted to enter a GitHub Personal Access Token (PAT) with 'repo' scope."
$pat = Read-Host -AsSecureString "Enter GitHub Personal Access Token (PAT)"
$plainPat = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($pat))

$payload = @{ name = $repoName; description = $description; private = $privateFlag } | ConvertTo-Json

# Create the repo via GitHub API
try {
    $headers = @{ Authorization = "token $plainPat"; Accept = 'application/vnd.github+json' }
    $url = "https://api.github.com/user/repos"
    $response = Invoke-RestMethod -Uri $url -Method Post -Headers $headers -Body $payload
    Write-Host "Repository created: $($response.html_url)"
} catch {
    Write-Error "Failed to create repository on GitHub: $_"
    exit 1
}

# Add remote and push
Set-Location ..
if (-not (Test-Path .git)) {
    Write-Host "No git repo found locally - initializing and committing all files first."
    .\scripts\git_init_and_commit.ps1
}

$remoteUrl = $response.clone_url
git remote add origin $remoteUrl
git push -u origin main

Write-Host "Pushed local main branch to $remoteUrl"
# Clear sensitive variables
$plainPat = $null
$pat = $null
