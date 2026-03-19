# API Testing Guide - UserManagement API

This guide provides multiple ways to test all CRUD endpoints for the UserManagement API.

## 🚀 API Server

**Make sure your API is running:**
```bash
cd UserManagementAPI
dotnet run
```
**Base URL:** `http://localhost:5031`

---

## 🔧 Testing Methods

### 1. 📮 **Postman Testing** (Recommended)

#### Import the Collection:
1. **Download Postman:** https://www.postman.com/downloads/
2. **Import Collection:**
   - Open Postman
   - Click **Import** button
   - Select `UserManagement_API_Tests.postman_collection.json`
   - Collection will appear in your workspace

#### Run Tests:
- **Individual Requests:** Click any request and hit **Send**
- **Run All Tests:** Click **Run Collection** → **Run UserManagement API - CRUD Tests**
- **Automated Testing:** All requests include test scripts that validate responses

#### Collection Structure:
```
📁 UserManagement API - CRUD Tests
  📁 Health & Status
    ✅ API Health Check
    ✅ API Root Status
  📁 Users CRUD  
    ✅ Get All Users
    ✅ Get User by ID
    ✅ Create User
    ✅ Update User
    ✅ Check User Exists (HEAD)
    ✅ Delete User
  📁 User Filtering
    ✅ Get Users by Department
    ✅ Get Active Users
  📁 Error Scenarios
    ❌ Get Non-existent User (404)
    ❌ Create User with Duplicate Email (409)
    ❌ Create User with Invalid Data (400)
    ❌ Update Non-existent User (404)
    ❌ Delete Non-existent User (404)
```

---

### 2. 🔌 **VS Code REST Client** (Alternative)

#### Setup:
1. **Install Extension:** Search "REST Client" by Humao in VS Code Extensions
2. **Open File:** `api-tests.http`
3. **Run Requests:** Click **Send Request** above each HTTP request

#### Features:
- ✅ Syntax highlighting
- ✅ Variables support
- ✅ Response viewing
- ✅ Request history
- ✅ No external tool needed

---

### 3. 💻 **PowerShell Script** (Automated)

#### Run the Test Suite:
```bash
# From UserManagementAPI directory
powershell.exe -ExecutionPolicy Bypass -File test-api.ps1
```

#### Features:
- ✅ Automated full CRUD flow
- ✅ Built-in validation
- ✅ Colored output
- ✅ Pass/Fail reporting

---

### 4. 🌐 **cURL Commands** (Command Line)

#### Basic Tests:
```bash
# Health Check
curl -X GET "http://localhost:5031/health"

# Get All Users  
curl -X GET "http://localhost:5031/api/users" \
  -H "Accept: application/json"

# Create User
curl -X POST "http://localhost:5031/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "cURL",
    "lastName": "Test",
    "email": "curl.test@example.com",
    "department": "Testing",
    "jobTitle": "cURL Tester",
    "isActive": true
  }'

# Update User (replace {id} with actual ID)
curl -X PUT "http://localhost:5031/api/users/{id}" \
  -H "Content-Type: application/json" \
  -d '{"jobTitle": "Senior cURL Tester"}'

# Delete User  
curl -X DELETE "http://localhost:5031/api/users/{id}"
```

---

## 📋 **Test Scenarios to Verify**

### ✅ **Happy Path Tests**
- [ ] **GET /api/users** - Returns array of users
- [ ] **GET /api/users/1** - Returns specific user
- [ ] **POST /api/users** - Creates new user (201)
- [ ] **PUT /api/users/{id}** - Updates existing user (200)
- [ ] **DELETE /api/users/{id}** - Deletes user (204)
- [ ] **HEAD /api/users/{id}** - Checks user existence (200)
- [ ] **GET /api/users/department/Engineering** - Filters by department
- [ ] **GET /api/users/active** - Returns only active users

### ❌ **Error Handling Tests**
- [ ] **GET /api/users/99999** - Returns 404 for non-existent user
- [ ] **POST /api/users** (duplicate email) - Returns 409 conflict
- [ ] **POST /api/users** (invalid data) - Returns 400 validation error
- [ ] **PUT /api/users/99999** - Returns 404 for non-existent user
- [ ] **DELETE /api/users/99999** - Returns 404 for non-existent user

### 🔄 **Complete CRUD Flow**
1. **Create** user → Store returned ID
2. **Read** user by ID → Verify data
3. **Update** user → Verify changes
4. **Read** again → Confirm updates
5. **Delete** user → Verify deletion
6. **Read** deleted user → Confirm 404

---

## 🎯 **Expected HTTP Status Codes**

| Endpoint | Method | Success | Error |
|----------|--------|---------|-------|
| `/api/users` | GET | 200 | 500 |
| `/api/users/{id}` | GET | 200 | 404, 500 |
| `/api/users` | POST | 201 | 400, 409, 500 |
| `/api/users/{id}` | PUT | 200 | 400, 404, 409, 500 |
| `/api/users/{id}` | DELETE | 204 | 404, 500 |
| `/api/users/{id}` | HEAD | 200 | 404, 500 |

---

## 📊 **Sample Test Data**

### Valid User Data:
```json
{
  "firstName": "Test",
  "lastName": "User", 
  "email": "test.user@example.com",
  "phoneNumber": "+1-555-1234",
  "department": "Engineering",
  "jobTitle": "Developer",
  "isActive": true
}
```

### Minimal Valid Data:
```json
{
  "firstName": "Min",
  "lastName": "User",
  "email": "min.user@example.com"
}
```

### Invalid Data Examples:
```json
// Missing required fields
{
  "phoneNumber": "+1-555-1234"
}

// Invalid email format
{
  "firstName": "Invalid",
  "lastName": "Email",
  "email": "not-an-email"
}

// Empty required fields
{
  "firstName": "",
  "lastName": "",
  "email": ""
}
```

---

## 🔍 **Debugging Tips**

1. **Check API Status:** Visit `http://localhost:5031/` 
2. **Health Check:** Visit `http://localhost:5031/health`
3. **View Logs:** Check console output where `dotnet run` is running
4. **OpenAPI Docs:** Visit `http://localhost:5031/openapi/v1.json` (Development mode)
5. **Network Issues:** Ensure no firewall blocking port 5031

---

## 🎉 **Success Criteria**

Your API is working correctly if:
- ✅ All GET requests return appropriate data
- ✅ POST creates users and returns 201 with user data
- ✅ PUT updates users and returns 200 with updated data  
- ✅ DELETE removes users and returns 204
- ✅ Error scenarios return correct HTTP status codes
- ✅ All validation rules are enforced
- ✅ Email uniqueness is maintained
- ✅ Response format is consistent JSON

**Happy Testing! 🚀**