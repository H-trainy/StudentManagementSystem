# Student Management System API

ASP.NET Core Web API for managing student records with JWT authentication, layered architecture, and comprehensive error handling.

## Features

- CRUD operations for student management
- JWT Authentication for secure endpoints
- Layered Architecture (Controller → Service → Repository)
- Global Exception Handling Middleware
- Built-in Logging (Serilog)
- Swagger API Documentation
- SQL Server Database

## Technical Stack

- ASP.NET Core Web API (.NET 8.0+)
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger/OpenAPI
- Serilog Logging

## Database Schema

**Student Table:**
- Id (int, Primary Key)
- Name (string, required, max 100 chars)
- Email (string, required, max 100 chars)
- Age (int, required)
- Course (string, required, max 100 chars)
- CreatedDate (DateTime, auto-generated)

## Setup Instructions

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server (LocalDB, Express, or Full)
- Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd StudentManagementSystem
   ```

2. **Update Connection String**
   
   Edit `appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
     "StudentDatabase": "Server=localhost;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Install Dependencies**
   ```bash
   dotnet restore
   ```

4. **Apply Database Migrations**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access Swagger UI**
   
   Navigate to: `https://localhost:<port>/swagger`

## API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/login` | Login and get JWT token | No |

### Students

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/students` | Get all students | Yes |
| POST | `/api/students` | Add new student | Yes |
| PUT | `/api/students/{id}` | Update student | Yes |
| DELETE | `/api/students/{id}` | Delete student | Yes |

### Request/Response Examples

**Login (POST /api/auth/login)**
```json
{
  "username": "admin",
  "password": "admin123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin"
}
```

**Add Student (POST /api/students)**
```json
{
  "name": "John Doe",
  "email": "john.doe@example.com",
  "age": 20,
  "course": "Computer Science"
}
```

**Update Student (PUT /api/students/1)**
```json
{
  "name": "John Doe Updated",
  "email": "john.updated@example.com",
  "age": 21,
  "course": "Software Engineering"
}
```

## JWT Authentication

### Configuration

JWT settings are configured in `appsettings.json`:
```json
"Jwt": {
  "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "StudentManagementSystem",
  "Audience": "StudentManagementSystemUsers"
}
```

### Using JWT in Swagger

1. First, login using `/api/auth/login` endpoint with credentials:
   - Username: `admin`
   - Password: `admin123`
2. Copy the token from the response
3. Click the "Authorize" button in Swagger UI
4. Enter: `Bearer <your-jwt-token>`
5. Click "Authorize"
6. Now you can access protected endpoints

## Project Structure

```
StudentManagementSystem/
├── Controllers/
│   ├── StudentsController.cs      # Student API endpoints
│   └── AuthController.cs          # Authentication endpoints
├── Services/
│   ├── IStudentService.cs         # Service interface
│   ├── StudentService.cs          # Business logic
│   ├── IAuthService.cs            # Auth service interface
│   └── AuthService.cs             # JWT token generation
├── Repositories/
│   ├── IStudentRepository.cs      # Repository interface
│   └── StudentRepository.cs       # Data access layer
├── Models/
│   ├── Student.cs                 # Student entity
│   ├── User.cs                    # User entity
│   └── StudentDbContext.cs        # EF Core context
├── Dtos/
│   ├── StudentDto.cs              # Student DTO
│   └── LoginDto.cs                # Login request/response DTOs
├── Middleware/
│   └── ExceptionMiddleware.cs     # Global error handling
└── Program.cs                     # Application configuration
```

## Architecture

The application follows a layered architecture pattern:

1. **Controller Layer**: Handles HTTP requests and responses
2. **Service Layer**: Contains business logic
3. **Repository Layer**: Manages data access
4. **Model Layer**: Defines entities and database context

## Error Handling

Global exception handling is implemented via middleware that:
- Logs all exceptions
- Returns consistent error responses
- Prevents sensitive information leakage

## Logging

Built-in logging is configured for:
- Console output
- Debug output
- Entity Framework queries
- Application events

## Development

### Adding Migrations

```bash
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

### Running Tests

```bash
dotnet test
```

## Security Notes

- Change the JWT secret key in production
- Use environment variables for sensitive data
- Enable HTTPS in production
- Implement proper authentication endpoint
- Add input validation and sanitization

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is for educational purposes.
