# Script to run the .NET 8 Web API Backend
Write-Host "Starting Ecommerce API Backend..." -ForegroundColor Green
cd "EcommerceAPI"
dotnet run --urls "https://localhost:7000;http://localhost:5000"
