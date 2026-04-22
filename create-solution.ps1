# Script PowerShell pour créer la solution GestionStock Epic 1
# Exécuter ce script dans Visual Studio ou PowerShell

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "  Création Solution GestionStock Epic 1" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host ""

# Créer le dossier solution
$solutionName = "GestionStock"
New-Item -ItemType Directory -Force -Path $solutionName | Out-Null
Set-Location $solutionName

# Créer la solution
dotnet new sln -n $solutionName

# Créer les projets
dotnet new classlib -n Core -f net8.0
dotnet new classlib -n DAL -f net8.0
dotnet new classlib -n Service -f net8.0
dotnet new webapi -n Article.API -f net8.0
dotnet new webapi -n Stock.API -f net8.0

# Ajouter les packages NuGet
dotnet add Core package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0

dotnet add DAL package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0
dotnet add DAL package Microsoft.EntityFrameworkCore.Design --version 8.0.0

dotnet add Service package AutoMapper --version 13.0.1
dotnet add Service package FluentValidation --version 11.9.0
dotnet add Service package FluentValidation.AspNetCore --version 11.3.0

dotnet add Article.API package Swashbuckle.AspNetCore --version 6.5.0
dotnet add Article.API package Microsoft.EntityFrameworkCore.Design --version 8.0.0

dotnet add Stock.API package Swashbuckle.AspNetCore --version 6.5.0

# Ajouter les références entre projets
dotnet add DAL reference Core
dotnet add Service reference Core
dotnet add Service reference DAL
dotnet add Article.API reference Core
dotnet add Article.API reference DAL
dotnet add Article.API reference Service
dotnet add Stock.API reference Core
dotnet add Stock.API reference DAL
dotnet add Stock.API reference Service

# Ajouter les projets à la solution
dotnet sln add Core/Core.csproj
dotnet sln add DAL/DAL.csproj
dotnet sln add Service/Service.csproj
dotnet sln add Article.API/Article.API.csproj
dotnet sln add Stock.API/Stock.API.csproj

Write-Host ""
Write-Host "=========================================" -ForegroundColor Green
Write-Host "  Solution créée avec succès!" -ForegroundColor Green
Write-Host "=========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Structure créée:" -ForegroundColor Yellow
Write-Host "  - Core/         (Entités)" -ForegroundColor White
Write-Host "  - DAL/          (Data Access Layer)" -ForegroundColor White
Write-Host "  - Service/      (Logique métier)" -ForegroundColor White
Write-Host "  - Article.API/  (API Articles & Catégories)" -ForegroundColor White
Write-Host "  - Stock.API/    (API Mouvements de Stock)" -ForegroundColor White
Write-Host ""
Write-Host "Prochaines étapes:" -ForegroundColor Yellow
Write-Host "  1. Copier les fichiers de code dans les projets" -ForegroundColor White
Write-Host "  2. Créer docker-compose.yml à la racine" -ForegroundColor White
Write-Host "  3. Créer init-db/01-init.sql" -ForegroundColor White
Write-Host "  4. Lancer: docker-compose up -d" -ForegroundColor White
Write-Host ""
