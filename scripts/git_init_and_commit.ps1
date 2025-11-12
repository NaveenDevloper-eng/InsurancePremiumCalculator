<#
This script initializes a git repo, creates a main branch, stages all files and makes an initial commit.
It does NOT create a remote. To push to GitHub, either run the create_github_repo_and_push.ps1 script or add a remote manually.

Usage: Run in PowerShell after installing Git.
    Set-Location C:\InsuranceProject
    ./scripts/git_init_and_commit.ps1
#>

# Ensure Git is available
if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    Write-Error "Git is not installed or not in PATH. Install Git from https://git-scm.com/download/win and re-run this script."
    exit 1
}

Set-Location (Split-Path -Parent $MyInvocation.MyCommand.Definition)
Set-Location ..

# Initialize, add, commit
if (-not (Test-Path .git)) {
    git init
    git checkout -b main
} else {
    Write-Host "Git repo already initialized."
}

git add .

$commitMessage = Read-Host "Enter commit message (default: 'Initial commit')"
if ([string]::IsNullOrWhiteSpace($commitMessage)) { $commitMessage = 'Initial commit' }

git commit -m "$commitMessage"

Write-Host "Local repository initialized and initial commit created."
Write-Host "To add a remote and push, run: git remote add origin <repo-url> ; git push -u origin main"
Write-Host "Or run the create_github_repo_and_push.ps1 script to create a GitHub repo and push automatically."