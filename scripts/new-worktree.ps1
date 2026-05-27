param(
    [Parameter(Mandatory)]
    [string]$BranchName,

    [string]$SourceBranch = "main"
)

$ErrorActionPreference = "Stop"

$repoRoot = git rev-parse --show-toplevel
$parent = Split-Path -LiteralPath $repoRoot -Parent
$worktree = Join-Path -LiteralPath $parent -ChildPath "eztrip-backend-$BranchName"

Write-Host "Creating branch '$BranchName' from '$SourceBranch'..." -ForegroundColor Cyan
git branch $BranchName $SourceBranch

Write-Host "Creating worktree at '$worktree'..." -ForegroundColor Cyan
git worktree add $worktree $BranchName

Write-Host "Copying appsettings.Development.json..." -ForegroundColor Cyan
$settingsContent = git show "$SourceBranch`:src/EzTrip.Api/appsettings.Development.json"
$settingsContent | Out-File -Encoding utf8 "$worktree/src/EzTrip.Api/appsettings.Development.json"

Write-Host "Copying docker-compose.override.yml (if exists)..." -ForegroundColor Cyan
$overrideFile = Join-Path -LiteralPath $repoRoot -ChildPath "docker-compose.override.yml"
if (Test-Path -LiteralPath $overrideFile) {
    Copy-Item -LiteralPath $overrideFile -Destination (Join-Path -LiteralPath $worktree -ChildPath "docker-compose.override.yml")
}

Write-Host "`nDone! Worktree created at: $worktree" -ForegroundColor Green
Write-Host "Switch to it with: cd $worktree" -ForegroundColor Yellow
