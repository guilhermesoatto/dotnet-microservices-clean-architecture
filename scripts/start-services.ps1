# Start all services in separate terminals

Write-Host "Starting all microservices..." -ForegroundColor Green

# Identity API
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src/Services/Identity/Identity.API'; dotnet run --urls='http://localhost:5001'"

# Property API
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src/Services/Property/Property.API'; dotnet run --urls='http://localhost:5002'"

# Telemetry API
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src/Services/Telemetry/Telemetry.API'; dotnet run --urls='http://localhost:5003'"

# Analysis Worker
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'src/Services/Analysis/Analysis.Worker'; dotnet run"

Write-Host "All services started!" -ForegroundColor Green
Write-Host ""
Write-Host "Service URLs:" -ForegroundColor Yellow
Write-Host "  Identity.API:  http://localhost:5001/swagger" -ForegroundColor Cyan
Write-Host "  Property.API:  http://localhost:5002/swagger" -ForegroundColor Cyan
Write-Host "  Telemetry.API: http://localhost:5003/swagger" -ForegroundColor Cyan
Write-Host ""
Write-Host "Infrastructure:" -ForegroundColor Yellow
Write-Host "  RabbitMQ:      http://localhost:15672 (guest/guest)" -ForegroundColor Cyan
Write-Host "  Prometheus:    http://localhost:9090" -ForegroundColor Cyan
Write-Host "  Grafana:       http://localhost:3000 (admin/admin)" -ForegroundColor Cyan
