# Build and restore all projects
dotnet restore

# Run migrations for each database
Write-Host "Running migrations for Identity.API..." -ForegroundColor Green
Set-Location "src/Services/Identity/Identity.API"
dotnet ef database update --project ../Identity.Infrastructure/Identity.Infrastructure.csproj
Set-Location "../../../.."

Write-Host "Running migrations for Property.API..." -ForegroundColor Green
Set-Location "src/Services/Property/Property.API"
dotnet ef database update --project ../Property.Infrastructure/Property.Infrastructure.csproj
Set-Location "../../../.."

Write-Host "Running migrations for Telemetry.API..." -ForegroundColor Green
Set-Location "src/Services/Telemetry/Telemetry.API"
dotnet ef database update --project ../Telemetry.Infrastructure/Telemetry.Infrastructure.csproj
Set-Location "../../../.."

Write-Host "Running migrations for Analysis.Worker..." -ForegroundColor Green
Set-Location "src/Services/Analysis/Analysis.Worker"
dotnet ef database update --project ../Analysis.Infrastructure/Analysis.Infrastructure.csproj
Set-Location "../../../.."

Write-Host "All migrations completed!" -ForegroundColor Green
