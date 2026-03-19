# Test with all fields
$baseUrl = "http://localhost:5031"
Write-Host "Testing with all fields..."

$fullUser = @{
    firstName = "Full"
    lastName = "Test"
    email = "full.test@example.com"
    phoneNumber = "+1-555-1234"
    department = "Engineering"
    jobTitle = "Developer"
    isActive = $true
} | ConvertTo-Json

Write-Host "JSON: $fullUser"

try {
    $result = Invoke-RestMethod -Uri "$baseUrl/api/users" -Method POST -Body $fullUser -ContentType "application/json"
    Write-Host "SUCCESS: User created with ID $($result.id)"
    Write-Host $result | ConvertTo-Json
}
catch {
    Write-Host "ERROR: $($_.Exception.Message)"
}