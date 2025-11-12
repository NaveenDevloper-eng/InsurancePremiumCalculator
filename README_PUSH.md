# Push to GitHub (helper)

If you have Git installed locally, run these steps to create a GitHub repository and push this project:

1. Install Git: https://git-scm.com/download/win
2. Open PowerShell and run:

```powershell
Set-Location C:\InsuranceProject
# Initialize repo and commit
./scripts/git_init_and_commit.ps1

# Option A: Create remote repo on GitHub and push (you'll be prompted for a PAT)
./scripts/create_github_repo_and_push.ps1

# Option B: Manually add remote and push
git remote add origin https://github.com/YOUR_USERNAME/insurance-premium-calculator.git
git push -u origin main
```

Notes:
- For `create_github_repo_and_push.ps1`, generate a Personal Access Token (PAT) at https://github.com/settings/tokens with `repo` scope.
- The scripts will not store your PAT.

If you want me to run the git commands here, install Git on the machine and tell me to "proceed" and I will run the scripts for you.
