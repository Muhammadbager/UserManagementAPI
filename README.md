# User Management API

A comprehensive ASP.NET Core Web API for managing user records, built with Microsoft Copilot assistance. This project demonstrates modern API development practices including CRUD operations, middleware implementation, authentication, error handling, and logging.

## 🚀 Features

### Core Functionality
- **CRUD Operations**: Create, Read, Update, Delete user records
- **Pagination Support**: Efficient handling of large user datasets
- **Input Validation**: Comprehensive data validation with custom error messages
- **Soft Delete**: Users are marked as inactive rather than permanently deleted

### Middleware Implementation
- **Request Logging**: Comprehensive logging of all HTTP requests and responses
- **Error Handling**: Standardized error responses with proper HTTP status codes
- **Authentication**: Token-based authentication with configurable valid tokens
- **Performance Monitoring**: Request timing and performance metrics

### Security Features
- **Token-based Authentication**: Bearer token validation
- **Input Sanitization**: Automatic trimming and normalization of user input
- **Thread Safety**: Safe concurrent operations with proper locking
- **CORS Support**: Configurable cross-origin resource sharing

## 🛠️ Technology Stack

- **.NET 9.0**: Latest .NET framework
- **ASP.NET Core Web API**: RESTful API framework
- **Swagger/OpenAPI**: Interactive API documentation
- **Structured Logging**: Comprehensive request/response logging
- **Custom Middleware**: Authentication, error handling, and logging

## 📋 Prerequisites

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- Git (for version control)

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Muhammadbager/UserManagementAPI.git
cd UserManagementAPI
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Run the API

```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7043`
- **HTTP**: `http://localhost:5238`

### 5. Access Swagger UI

Open your browser and navigate to:
- **HTTPS**: `https://localhost:7043/swagger`
- **HTTP**: `http://localhost:5238/swagger`

## 📚 API Endpoints

### Authentication
All endpoints (except Swagger and pagination) require authentication using Bearer tokens.

**Valid Tokens for Testing:**
- `demo-token-123`
- `admin-token-456`
- `user-token-789`
- `test-token-abc`

### User Management Endpoints

| Method | Endpoint | Description | Authentication Required |
|--------|----------|-------------|------------------------|
| GET | `/api/users` | Get all active users | ✅ |
| GET | `/api/users/paged` | Get users with pagination | ❌ |
| GET | `/api/users/{id}` | Get user by ID | ✅ |
| POST | `/api/users` | Create new user | ✅ |
| PUT | `/api/users/{id}` | Update existing user | ✅ |
| DELETE | `/api/users/{id}` | Soft delete user | ✅ |

### Example Requests

#### Get All Users (with authentication)
```http
GET https://localhost:7043/api/users
Authorization: Bearer demo-token-123
Content-Type: application/json
```

#### Create New User
```http
POST https://localhost:7043/api/users
Authorization: Bearer admin-token-456
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1-555-0123",
  "department": "Engineering",
  "position": "Software Developer"
}
```

#### Get Users with Pagination
```http
GET https://localhost:7043/api/users/paged?page=1&pageSize=10
Content-Type: application/json
```

## 🔧 Configuration

### Valid Tokens
Configure valid authentication tokens in `appsettings.json`:

```json
{
  "ValidTokens": [
    "demo-token-123",
    "admin-token-456",
    "user-token-789",
    "test-token-abc"
  ]
}
```

### Logging Configuration
```json
{
  "Logging": {
    "LogLevel": {
      "UserManagementAPI.Middleware": "Information"
    }
  }
}
```

## 🧪 Testing

### Using the Test File
The project includes `test-api.http` with comprehensive test scenarios:

1. **Authentication Tests**: Valid/invalid token scenarios
2. **CRUD Operations**: Create, read, update, delete users
3. **Error Handling**: Invalid input and edge cases
4. **Middleware Testing**: Logging and error handling verification

### Manual Testing with Postman

1. **Set Authorization Header**:
   - Type: Bearer Token
   - Token: `demo-token-123`

2. **Test Endpoints**:
   - Use the endpoints listed above
   - Check response codes and error messages

## 🏗️ Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs          # API endpoints
├── Middleware/
│   ├── AuthenticationMiddleware.cs # Token-based authentication
│   ├── ErrorHandlingMiddleware.cs  # Standardized error handling
│   ├── RequestLoggingMiddleware.cs # Request/response logging
│   └── MiddlewareExtensions.cs     # Middleware registration
├── Models/
│   ├── User.cs                     # User entity model
│   ├── UserDto.cs                  # Data transfer objects
│   └── PaginationModel.cs          # Pagination support
├── Services/
│   ├── IUserService.cs             # Service interface
│   └── UserService.cs              # Service implementation
├── Program.cs                      # Application configuration
├── appsettings.json                # Configuration settings
└── test-api.http                   # API testing scenarios
```

## 🔒 Security Features

### Authentication
- Bearer token validation
- Configurable valid tokens
- Path-based authentication bypass for public endpoints

### Input Validation
- Required field validation
- Email format validation
- Phone number format validation
- String length limits
- Regular expression validation for names

### Data Sanitization
- Automatic whitespace trimming
- Email normalization (lowercase)
- Special character handling

## 📊 Middleware Pipeline

The middleware is configured in the optimal order:

1. **Error Handling** - Catches all exceptions
2. **HTTPS Redirection** - Security enforcement
3. **CORS** - Cross-origin resource sharing
4. **Authentication** - Token validation
5. **Logging** - Request/response logging
6. **Authorization** - Permission checks
7. **Controllers** - Business logic

## 🚀 Microsoft Copilot Integration

This project was developed with extensive Microsoft Copilot assistance:

### Code Generation
- **API Controllers**: Generated CRUD endpoints with proper error handling
- **Middleware**: Created authentication, logging, and error handling middleware
- **Models**: Generated DTOs with comprehensive validation attributes
- **Services**: Implemented business logic with thread-safe operations

### Best Practices
- **Error Handling**: Comprehensive exception handling patterns
- **Security**: Input validation and sanitization
- **Performance**: Pagination and efficient data processing
- **Logging**: Structured logging for monitoring and debugging

### Documentation
- **Code Comments**: Detailed inline documentation
- **API Documentation**: Swagger/OpenAPI integration
- **Implementation Guides**: Step-by-step development documentation

## 📈 Performance Features

### Pagination
- Configurable page sizes (max 100 items)
- Efficient data retrieval
- Metadata for navigation

### Logging
- Request/response timing
- Performance metrics
- Unique request IDs for tracing

### Thread Safety
- Safe concurrent operations
- Proper locking mechanisms
- Race condition prevention

## 🐛 Error Handling

### Standardized Error Responses
```json
{
  "error": "Bad Request",
  "message": "Invalid input data",
  "statusCode": 400,
  "timestamp": "2025-10-02T03:59:31.4690625Z"
}
```

### Exception Types Handled
- `ArgumentException` → 400 Bad Request
- `ArgumentNullException` → 400 Bad Request
- `UnauthorizedAccessException` → 401 Unauthorized
- `KeyNotFoundException` → 404 Not Found
- `TimeoutException` → 408 Request Timeout
- Generic exceptions → 500 Internal Server Error

## 📝 Logging

### Request Logging
- HTTP method and path
- Request headers and body
- Response status and body
- Processing time
- User context (when authenticated)

### Log Levels
- **Information**: Successful operations
- **Warning**: Validation failures, duplicate attempts
- **Error**: Exceptions and system errors

## 🔄 Future Enhancements

### Planned Features
- [ ] JWT token validation
- [ ] Database integration (Entity Framework)
- [ ] Rate limiting middleware
- [ ] Health check endpoints
- [ ] API versioning
- [ ] Caching implementation

### Production Considerations
- [ ] Replace demo tokens with proper JWT validation
- [ ] Implement token refresh mechanisms
- [ ] Add rate limiting
- [ ] Configure log aggregation
- [ ] Set up monitoring and alerting

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Muhammad Bager**
- GitHub: [@Muhammadbager](https://github.com/Muhammadbager)
- Repository: [UserManagementAPI](https://github.com/Muhammadbager/UserManagementAPI)

## 🙏 Acknowledgments

- Microsoft Copilot for code generation and best practice suggestions
- ASP.NET Core team for the excellent framework
- .NET community for continuous improvements and support

---

**Built with ❤️ using Microsoft Copilot and ASP.NET Core**
