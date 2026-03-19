# Quick API Demo
Write-Host "UserManagement API - Quick Demo" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green

# 1. Check API status
Write-Host "`n1. Checking API status..." -ForegroundColor Yellow
$status = Invoke-RestMethod -Uri "http://localhost:5031/" -Method GET
Write-Host "Status: $status" -ForegroundColor Green

# 2. Get current users count
Write-Host "`n2. Getting current users..." -ForegroundColor Yellow
$users = Invoke-RestMethod -Uri "http://localhost:5031/api/users" -Method GET
Write-Host "Found $($users.Count) users" -ForegroundColor Green

# 3. Create a test user
Write-Host "`n3. Creating test user..." -ForegroundColor Yellow
$timestamp = Get-Date -Format 'yyyyMMddHHmmss'
$newUser = @{
    firstName = "Demo"
    lastName = "User" 
    email = "demo.user.$timestamp@example.com"
    department = "Testing"
    jobTitle = "Demo Tester"
} | ConvertTo-Json

$createdUser = Invoke-RestMethod -Uri "http://localhost:5031/api/users" -Method POST -Body $newUser -ContentType "application/json"
Write-Host "Created: $($createdUser.fullName) with ID: $($createdUser.id)" -ForegroundColor Green

Write-Host "`nAPI is working perfectly! Ready for full testing." -ForegroundColor Magenta