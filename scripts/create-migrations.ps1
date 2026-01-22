# Create initial migrations for all projects

Write-Host "Creating migrations for Identity.API..." -ForegroundColor Green
Set-Location "src/Services/Identity/Identity.API"
dotnet ef migrations add InitialCreate --project ../Identity.Infrastructure/Identity.Infrastructure.csproj --output-dir Persistence/Migrations
Set-Location "../../../.."

Write-Host "Creating migrations for Property.API..." -ForegroundColor Green
Set-Location "src/Services/Property/Property.API"
dotnet ef migrations add InitialCreate --project ../Property.Infrastructure/Property.Infrastructure.csproj --output-dir Persistence/Migrations
Set-Location "../../../.."

Write-Host "Creating migrations for Telemetry.API..." -ForegroundColor Green
Set-Location "src/Services/Telemetry/Telemetry.API"
dotnet ef migrations add InitialCreate --project ../Telemetry.Infrastructure/Telemetry.Infrastructure.csproj --output-dir Persistence/Migrations
Set-Location "../../../.."

Write-Host "Creating migrations for Analysis.Worker..." -ForegroundColor Green
Set-Location "src/Services/Analysis/Analysis.Worker"
dotnet ef migrations add InitialCreate --project ../Analysis.Infrastructure/Analysis.Infrastructure.csproj --output-dir Persistence/Migrations
Set-Location "../../../.."

Write-Host "All migrations created!" -ForegroundColor Green
