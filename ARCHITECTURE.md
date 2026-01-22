# JSON Seeding Datasets - Project Architecture

## Overview
This project demonstrates a clean architecture pattern with clear separation of concerns using Entity Framework Core, DTOs, and JSON seeding.

## Data Flow Architecture

### `JSON (Seed Data) → Entities → Database → DTO → API Response`

```
┌─────────────────┐
│   JSON Files    │  (users.json, posts.json, messages.json, followers.json)
│   (Raw Data)    │
└────────┬────────┘
         │ [System.Text.Json Deserialization]
         ▼
┌─────────────────────────────┐
│   Entity/Model Classes      │  (User, Post, Message, Follower)
│   (Database Representation) │
└────────┬────────────────────┘
         │ [Entity Framework Core]
         ▼
┌──────────────────────┐
│  SQL Server Database │  (JsonSeedingDb)
│  (Persistent Data)   │
└────────┬─────────────┘
         │ [AutoMapper]
         ▼
┌──────────────────────┐
│   DTO Classes        │  (UserDto, PostDetailDto, MessageDto, etc.)
│   (API Contracts)    │
└────────┬─────────────┘
         │ [JSON Serialization]
         ▼
┌──────────────────────┐
│   API Response       │  (REST Endpoints)
│   (Client Output)    │
└──────────────────────┘
```

## Project Structure

```
json-seeding-datasets-exam/
├── Models/                 # Entity classes (mapped to database)
│   ├── User.cs
│   ├── Post.cs
│   ├── Message.cs
│   └── Follower.cs
│
├── DTOs/                   # Data Transfer Objects (API contracts)
│   ├── UserDto.cs
│   ├── UserDetailDto.cs
│   ├── PostDto.cs
│   ├── PostDetailDto.cs
│   ├── MessageDto.cs
│   ├── MessageDetailDto.cs
│   ├── FollowerDto.cs
│   └── FollowerDetailDto.cs
│
├── Data/                   # Database context and configuration
│   └── ApplicationDbContext.cs
│
├── Repositories/           # Data access layer
│   ├── IRepository.cs      # Generic repository interface
│   ├── Repository.cs       # Generic repository implementation
│   ├── IUserRepository.cs
│   ├── UserRepository.cs
│   ├── IPostRepository.cs
│   ├── PostRepository.cs
│   ├── IMessageRepository.cs
│   ├── MessageRepository.cs
│   ├── IFollowerRepository.cs
│   └── FollowerRepository.cs
│
├── Services/               # Business logic and data seeding
│   └── DataSeederService.cs    # Loads JSON data into database
│
├── Controllers/            # API endpoints
│   ├── UsersController.cs
│   ├── PostsController.cs
│   ├── MessagesController.cs
│   └── FollowersController.cs
│
├── Mapping/                # AutoMapper configuration
│   └── MappingProfile.cs
│
├── Migrations/             # Entity Framework migrations
│   ├── [timestamp]_InitialCreate.cs
│   └── [timestamp]_InitialCreate.Designer.cs
│
├── json-seeding-datasets-exam/   # Seed data files
│   ├── users.json
│   ├── posts.json
│   ├── messages.json
│   └── followers.json
│
├── appsettings.json        # Configuration (connection string, logging)
└── Program.cs              # Application startup and DI configuration
```

## Key Components

### 1. **Models (Entities)**
- Represent database tables
- Contain navigation properties for relationships
- Use `required` keyword for non-nullable properties

### 2. **DTOs (Data Transfer Objects)**
- Define API contract (what clients receive)
- Separate from entities for flexibility
- Can include computed properties (e.g., UserDetailDto has post counts)

### 3. **Data Access Layer (Repositories)**
- Generic `IRepository<T>` for CRUD operations
- Specific repositories (IUserRepository, etc.) for complex queries
- Abstracts database access

### 4. **AutoMapper**
- Automatically maps between Entities and DTOs
- Configured in `MappingProfile.cs`
- Reduces boilerplate code

### 5. **Data Seeding Service**
- Reads JSON files on application startup
- Deserializes JSON to Entities
- Stores data in database

### 6. **API Controllers**
- Expose REST endpoints
- Use repositories and AutoMapper
- Return DTOs (not entities)

## Configuration

### Connection String
Located in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=JsonSeedingDb;Trusted_Connection=true;"
  }
}
```

### Logging
Control logs for EF Core queries and API operations:
```json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

## Startup Process

1. **Application starts** → `Program.cs` executes
2. **Services registered** → DI container configured
3. **Database migrated** → Schema created if not exists
4. **Data seeded** → JSON files loaded into database
5. **API ready** → Controllers listening on endpoints

## API Endpoints

- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user detail with counts
- `GET /api/posts` - Get all posts with user info
- `GET /api/posts/user/{userId}` - Get user's posts
- `GET /api/messages` - Get all messages
- `GET /api/messages/conversation/{userId1}/{userId2}` - Get conversation
- `GET /api/followers/followers/{userId}` - Get user's followers
- `GET /api/followers/following/{userId}` - Get who user is following

## Best Practices

✅ **Implemented:**
- Separation of concerns (Models, DTOs, Repositories)
- Dependency Injection (all services registered in DI container)
- Entity Framework Core with migrations
- Async/await for database operations
- AutoMapper for object mapping
- Proper logging
- Configuration through appsettings.json

✅ **Benefits:**
- Easy to test (repositories are abstracted)
- Easy to maintain (clear separation)
- Easy to extend (add new entities, controllers, DTOs)
- Database agnostic (can change DB provider easily)
- CORS enabled for frontend integration
