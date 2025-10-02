# Script to run both Backend and Frontend
Write-Host "Starting Ecommerce Full-Stack Application..." -ForegroundColor Yellow
Write-Host "===============================================" -ForegroundColor Yellow

# Start Backend in background
Write-Host "Starting Backend API..." -ForegroundColor Green
Start-Process powershell -ArgumentList "-File", "run-backend.ps1" -WindowStyle Normal

# Wait a moment for backend to start
Start-Sleep -Seconds 3

# Start Frontend in background
Write-Host "Starting Frontend..." -ForegroundColor Blue
Start-Process powershell -ArgumentList "-File", "run-frontend.ps1" -WindowStyle Normal

Write-Host "===============================================" -ForegroundColor Yellow
Write-Host "Both services are starting..." -ForegroundColor Yellow
Write-Host "Backend API: https://localhost:7000" -ForegroundColor Green
Write-Host "Frontend: http://localhost:3000" -ForegroundColor Blue
Write-Host "Swagger API Docs: https://localhost:7000" -ForegroundColor Cyan
Write-Host "===============================================" -ForegroundColor Yellow
