# UserManagementApi
CRUD Endpoints:

GET /api/users - Get all users (line 23)
GET /api/users/{id} - Get user by ID (line 42)
POST /api/users - Create new user (line 68)
PUT /api/users/{id} - Update existing user (line 93)
DELETE /api/users/{id} - Delete user (line 163)

Data Validation:
Validation implementation across multiple layers:

Model-level validation in User.cs:

[Required] attributes for mandatory fields (lines 10, 15, 20)
[EmailAddress] validation for email format (line 21)
[StringLength] limits to prevent data overflow (lines 11, 16, 22)
[Phone] validation for phone numbers (line 25)
Controller-level validation:

ModelState validation checks (line 75)
ID validation for invalid values (line 97)
Email duplication checks (lines 107-117)


Multiple middleware implementations:

Custom Global Exception Handler in GlobalExceptionHandlerMiddleware.cs:

Handles different exception types with appropriate HTTP status codes (lines 32-58)
Structured error responses with logging
Registered in Program.cs:79
Additional middleware in Program.cs:

Authentication/Authorization middleware (lines 26-40, 103-104)
CORS middleware for cross-origin requests (lines 18-24, 101)
Response Caching middleware (lines 65, 81)
HTTPS Redirection middleware (line 80)
Health Checks middleware (line 108)


Debuging:
Copilot to debug the code and find potential errors. There is an automated test using postman, vscode and powershell and a guide for using them in TESTING_GUIDE.md