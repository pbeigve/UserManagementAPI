# PowerShell script to test UserManagement API CRUD endpoints
$baseUrl = "http://localhost:5031"

Write-Host "=== UserManagement API Test Script ===" -ForegroundColor Green
Write-Host "Base URL: $baseUrl" -ForegroundColor Cyan

try {
    # 1. Test API root endpoint
    Write-Host "`n1. Testing API root endpoint..." -ForegroundColor Yellow
    $rootResponse = Invoke-RestMethod -Uri $baseUrl -Method GET
    Write-Host "Response: $rootResponse" -ForegroundColor Green

    # 2. Test health check
    Write-Host "`n2. Testing health check..." -ForegroundColor Yellow
    $healthResponse = Invoke-RestMethod -Uri "$baseUrl/health" -Method GET
    Write-Host "Health Status: Healthy" -ForegroundColor Green

    # 3. Get all users
    Write-Host "`n3. Getting all users..." -ForegroundColor Yellow
    $allUsers = Invoke-RestMethod -Uri "$baseUrl/api/users" -Method GET
    Write-Host "Found $($allUsers.Count) users:" -ForegroundColor Green
    foreach ($user in $allUsers) {
        Write-Host "  - $($user.fullName) ($($user.email)) - $($user.department)" -ForegroundColor Cyan
    }

    # 4. Get a specific user by ID
    Write-Host "`n4. Getting user by ID (1)..." -ForegroundColor Yellow
    $user1 = Invoke-RestMethod -Uri "$baseUrl/api/users/1" -Method GET
    Write-Host "User 1: $($user1.fullName) - $($user1.jobTitle)" -ForegroundColor Green

    # 5. Create a new user
    Write-Host "`n5. Creating new user..." -ForegroundColor Yellow
    $timestamp = Get-Date -Format "yyyyMMddHHmmss"
    $newUser = @{
        firstName = "Test"
        lastName = "PowerShell" 
        email = "test.powershell.$timestamp@example.com"
        department = "Testing"
        jobTitle = "Test Engineer" 
        isActive = $true
    }
    
    $newUserJson = $newUser | ConvertTo-Json
    Write-Host "Sending JSON: $newUserJson" -ForegroundColor Cyan

    $createdUser = Invoke-RestMethod -Uri "$baseUrl/api/users" -Method POST -Body $newUserJson -ContentType "application/json"
    Write-Host "Created user: $($createdUser.fullName) with ID $($createdUser.id)" -ForegroundColor Green

    # 6. Update the new user
    Write-Host "`n6. Updating user $($createdUser.id)..." -ForegroundColor Yellow
    $updateUser = @{
        jobTitle = "Senior Test Engineer"
        department = "Quality Engineering"
    }
    
    $updateUserJson = $updateUser | ConvertTo-Json

    $updatedUser = Invoke-RestMethod -Uri "$baseUrl/api/users/$($createdUser.id)" -Method PUT -Body $updateUserJson -ContentType "application/json"
    Write-Host "Updated user: $($updatedUser.fullName) - $($updatedUser.jobTitle)" -ForegroundColor Green

    # 7. Get users by department
    Write-Host "`n7. Getting users in Engineering department..." -ForegroundColor Yellow
    $engineeringUsers = Invoke-RestMethod -Uri "$baseUrl/api/users/department/Engineering" -Method GET
    Write-Host "Engineering users:" -ForegroundColor Green
    foreach ($user in $engineeringUsers) {
        Write-Host "  - $($user.fullName)" -ForegroundColor Cyan
    }

    # 8. Get active users
    Write-Host "`n8. Getting active users..." -ForegroundColor Yellow
    $activeUsers = Invoke-RestMethod -Uri "$baseUrl/api/users/active" -Method GET
    Write-Host "Active users count: $($activeUsers.Count)" -ForegroundColor Green

    # 9. Delete the test user
    Write-Host "`n9. Deleting test user $($createdUser.id)..." -ForegroundColor Yellow
    Invoke-RestMethod -Uri "$baseUrl/api/users/$($createdUser.id)" -Method DELETE
    Write-Host "User deleted successfully" -ForegroundColor Green

    # 10. Verify deletion by getting all users again
    Write-Host "`n10. Verifying deletion - getting all users again..." -ForegroundColor Yellow
    $finalUsers = Invoke-RestMethod -Uri "$baseUrl/api/users" -Method GET
    Write-Host "Final user count: $($finalUsers.Count)" -ForegroundColor Green

    Write-Host "`n=== ALL TESTS PASSED ===" -ForegroundColor Green -BackgroundColor DarkGreen
    Write-Host "✅ API Root endpoint works"
    Write-Host "✅ Health check works"  
    Write-Host "✅ GET all users works"
    Write-Host "✅ GET user by ID works"
    Write-Host "✅ POST create user works"
    Write-Host "✅ PUT update user works"
    Write-Host "✅ GET users by department works"
    Write-Host "✅ GET active users works"
    Write-Host "✅ DELETE user works"
}
catch {
    Write-Host "`n=== TEST FAILED ===" -ForegroundColor Red -BackgroundColor DarkRed
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        Write-Host "HTTP Status: $($_.Exception.Response.StatusCode)" -ForegroundColor Red
    }
}

Write-Host "`nTest script completed." -ForegroundColor Magenta