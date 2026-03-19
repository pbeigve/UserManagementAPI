# UserManagement API - CRUD Endpoints Test Guide

This document provides examples of how to test all the CRUD endpoints in the UserManagement API.

## Base URL
```
http://localhost:5031
```

## API Endpoints

### 1. GET All Users
**Endpoint:** `GET /api/users`
**Description:** Retrieve a list of all users

**cURL Example:**
```bash
curl -X GET "http://localhost:5031/api/users" \
  -H "Accept: application/json"
```

**Expected Response:**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "phoneNumber": "+1-555-0101",
    "department": "Engineering",
    "jobTitle": "Software Developer",
    "isActive": true,
    "createdAt": "2026-02-09T...",
    "updatedAt": null,
    "fullName": "John Doe"
  },
  // ... more users
]
```

### 2. GET User by ID
**Endpoint:** `GET /api/users/{id}`
**Description:** Retrieve a specific user by ID

**cURL Example:**
```bash
curl -X GET "http://localhost:5031/api/users/1" \
  -H "Accept: application/json"
```

### 3. POST Create New User
**Endpoint:** `POST /api/users`
**Description:** Add a new user

**cURL Example:**
```bash
curl -X POST "http://localhost:5031/api/users" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "firstName": "Alice",
    "lastName": "Johnson",
    "email": "alice.johnson@example.com",
    "phoneNumber": "+1-555-0104",
    "department": "HR",
    "jobTitle": "HR Manager",
    "isActive": true
  }'
```

### 4. PUT Update User
**Endpoint:** `PUT /api/users/{id}`
**Description:** Update an existing user's details

**cURL Example:**
```bash
curl -X PUT "http://localhost:5031/api/users/1" \
  -H "Content-Type: application/json" \
  -H "Accept: application/json" \
  -d '{
    "firstName": "John Updated",
    "department": "Senior Engineering",
    "jobTitle": "Senior Software Developer"
  }'
```

### 5. DELETE User
**Endpoint:** `DELETE /api/users/{id}`
**Description:** Remove a user by ID

**cURL Example:**
```bash
curl -X DELETE "http://localhost:5031/api/users/3" \
  -H "Accept: application/json"
```

### 6. HEAD Check User Exists
**Endpoint:** `HEAD /api/users/{id}`
**Description:** Check if a user exists without retrieving the data

**cURL Example:**
```bash
curl -I "http://localhost:5031/api/users/1"
```

### 7. GET Users by Department
**Endpoint:** `GET /api/users/department/{department}`
**Description:** Get all users in a specific department

**cURL Example:**
```bash
curl -X GET "http://localhost:5031/api/users/department/Engineering" \
  -H "Accept: application/json"
```

### 8. GET Active Users
**Endpoint:** `GET /api/users/active`
**Description:** Get all active users

**cURL Example:**
```bash
curl -X GET "http://localhost:5031/api/users/active" \
  -H "Accept: application/json"
```

## Additional Endpoints

### Health Check
**Endpoint:** `GET /health`
```bash
curl -X GET "http://localhost:5031/health"
```

### API Status
**Endpoint:** `GET /`
```bash
curl -X GET "http://localhost:5031/"
```

### OpenAPI Documentation
**Endpoint:** `GET /openapi/v1.json` (Development only)
```bash
curl -X GET "http://localhost:5031/openapi/v1.json"
```

## Test Scenario Example

Here's a step-by-step test scenario:

1. **Get all users** (should show 3 sample users)
2. **Create a new user** (Alice Johnson)
3. **Get all users again** (should show 4 users)
4. **Get user by ID** (get the newly created user)
5. **Update the user** (change some details)
6. **Get user by ID again** (verify changes)
7. **Get users by department** (test filtering)
8. **Get active users only** (test active filtering)
9. **Delete the user** (remove Alice Johnson)
10. **Get all users** (should be back to 3 users)

## PowerShell Test Script

```powershell
# Test PowerShell script for Windows
$baseUrl = "http://localhost:5031"

# 1. Get all users
Write-Host "1. Getting all users..."
Invoke-RestMethod -Uri "$baseUrl/api/users" -Method GET

# 2. Create new user
Write-Host "2. Creating new user..."
$newUser = @{
    firstName = "Test"
    lastName = "User"
    email = "test.user@example.com"
    phoneNumber = "+1-555-9999"
    department = "QA"
    jobTitle = "QA Engineer"
    isActive = $true
} | ConvertTo-Json

$createdUser = Invoke-RestMethod -Uri "$baseUrl/api/users" -Method POST -Body $newUser -ContentType "application/json"
Write-Host "Created user with ID: $($createdUser.id)"

# 3. Get user by ID
Write-Host "3. Getting user by ID..."
Invoke-RestMethod -Uri "$baseUrl/api/users/$($createdUser.id)" -Method GET

# 4. Update user
Write-Host "4. Updating user..."
$updateUser = @{
    jobTitle = "Senior QA Engineer"
    department = "Quality Assurance"
} | ConvertTo-Json

Invoke-RestMethod -Uri "$baseUrl/api/users/$($createdUser.id)" -Method PUT -Body $updateUser -ContentType "application/json"

# 5. Delete user
Write-Host "5. Deleting user..."
Invoke-RestMethod -Uri "$baseUrl/api/users/$($createdUser.id)" -Method DELETE

Write-Host "Test completed!"
```

## Error Responses

The API returns appropriate HTTP status codes and error messages:

- **400 Bad Request** - Invalid input data
- **404 Not Found** - User not found
- **409 Conflict** - Email already exists
- **500 Internal Server Error** - Server error

Example error response:
```json
{
  "error": "A user with this email already exists"
}
```