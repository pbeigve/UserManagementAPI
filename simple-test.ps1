# Simple test with minimal user data
$baseUrl = "http://localhost:5031"

Write-Host "Testing simple user creation..."

$simpleUser = @{
    firstName = "Simple"
    lastName = "Test"
    email = "simple.test@example.com"
} | ConvertTo-Json

Write-Host "JSON being sent:"
Write-Host $simpleUser

try {
    $result = Invoke-WebRequest -Uri "$baseUrl/api/users" -Method POST -Body $simpleUser -ContentType "application/json" -UseBasicParsing
    Write-Host "SUCCESS: $($result.StatusCode)"
    Write-Host $result.Content
}
catch {
    Write-Host "ERROR: $($_.Exception.Message)"
    if ($_.Exception.Response) {
        Write-Host "Status: $($_.Exception.Response.StatusCode)"
        try {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            Write-Host "Response Body: $responseBody"
        }
        catch {
            Write-Host "Could not read response body"
        }
    }
}