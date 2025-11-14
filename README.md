# BasePostApi

A blog API built with ASP.NET Core and Entity Framework, featuring posts, authors, and comments management with full CRUD operations.

## Table of Contents
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [API Endpoints](#api-endpoints)
- [Testing](#testing)
- [Test Coverage](#test-coverage)
- [Development Tasks](#development-tasks)

## Features
- Full CRUD operations for Posts, Authors, and Comments
- RESTful API design
- Entity Framework Core with SQLite database
- Dependency Injection pattern
- Repository and Service patterns
- Integration and unit testing
- Test coverage reporting

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or Visual Studio Code with C# extension
- SQLite (included in .NET runtime)
- (Optional) Docker for containerized deployment

## Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/yourusername/BasePostApi.git
cd BasePostApi
```

### 2. Restore dependencies
```bash
dotnet restore
```

### 3. Build the project
```bash
dotnet build
```

### 4. Run the application
```bash
dotnet run
```

### 5. Run tests
```bash
dotnet test
```

## Project Structure
```
BasePostApi/
├── Controllers/          # API controllers
├── Data/                 # Database context and migrations
├── DTOs/                 # Data Transfer Objects
├── Models/               # Entity models
├── Repositories/         # Repository implementations
├── Services/             # Business logic services
├── Migrations/           # Database migration files
└── Tests/                # Unit and integration tests
```

## API Endpoints

### Health Check
- `GET /api/health` - Health check endpoint

### Posts
- `GET /api/blog/posts` - Get all posts
- `GET /api/blog/posts/{id}` - Get post by ID
- `POST /api/blog/posts` - Create a new post
- `PUT /api/blog/posts/{id}` - Update a post
- `DELETE /api/blog/posts/{id}` - Delete a post

### Authors
- `GET /api/blog/authors` - Get all authors
- `GET /api/blog/authors/{id}` - Get author by ID
- `POST /api/blog/authors` - Create a new author
- `PUT /api/blog/authors/{id}` - Update an author
- `DELETE /api/blog/authors/{id}` - Delete an author

### Comments
- `POST /api/blog/comments` - Create a new comment
- `GET /api/blog/comments/{id}` - Get comment by ID
- `GET /api/blog/comments/post/{postId}` - Get comments by post ID
- `GET /api/blog/comments/replies/{parentCommentId}` - Get replies to a comment

## Testing

### Running Tests
Execute all tests (unit and integration):
```bash
dotnet test
```

### Test Types
- **Unit Tests**: Test individual components in isolation
- **Integration Tests**: Test API endpoints and database operations

### Adding New Tests
1. Create test files in the `BasePostApi.Tests` project
2. Use xUnit.net for test framework
3. Follow naming convention: `[MethodBeingTested]_[Scenario]_[ExpectedResult]`
4. Use `Fact` for deterministic tests and `Theory` for parameterized tests

## Test Coverage

### Generating Coverage Report
Generate test coverage report with coverlet:
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=../TestResults/Coverage/
```

### View Coverage Report
After generating the report, create an HTML version:
```bash
# Install report generator if not already installed
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator -reports:"TestResults/Coverage/coverage.cobertura.xml" -targetdir:"docs/" -reporttypes:Html
```

Open `docs/index.html` in your browser to view the detailed coverage report.

### Current Coverage Goal
- **Target**: 80%+ line coverage
- **Current**: [You can update this after running tests]
- Focus on increasing coverage in service and repository layers

## Development Tasks

### 1. Increase Test Coverage
- **Goal**: Reach 80%+ line coverage
- **Current status**: Low coverage in service and repository layers
- **Priority**: High

#### Tasks to Complete:
- [ ] Add unit tests for `AuthorService` methods
- [ ] Add unit tests for `PostService` methods  
- [ ] Add unit tests for `CommentService` methods
- [ ] Add tests for error handling scenarios
- [ ] Add tests for data validation

### 2. Add New Features
- [ ] Implement user authentication and authorization
- [ ] Add pagination to list endpoints
- [ ] Add filtering and sorting for posts
- [ ] Implement caching for frequently accessed data
- [ ] Add API rate limiting

### 3. Performance Improvements
- [ ] Optimize database queries
- [ ] Add proper indexing
- [ ] Implement caching strategies
- [ ] Add query splitting for complex includes

### 4. Security Enhancements
- [ ] Add input validation and sanitization
- [ ] Implement proper authentication
- [ ] Add API key management
- [ ] Add HTTPS enforcement

### 5. Documentation Improvements
- [ ] Complete API documentation
- [ ] Add usage examples
- [ ] Add deployment guides
- [ ] Create architecture documentation

