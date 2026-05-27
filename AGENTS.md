# Worktree Setup

## Appsettings

Ao criar uma nova git worktree, sempre copiar o arquivo `appsettings.Development.json` da branch principal para a nova worktree:

```powershell
Copy-Item -Path "C:\projetos\@eztrip\eztrip-backend\src\EzTrip.Api\appsettings.Development.json" -Destination "<worktree-path>\src\EzTrip.Api\appsettings.Development.json" -Force
```

O arquivo é .gitignored e não existe nas branches, por isso precisa ser copiado manualmente da worktree principal.
