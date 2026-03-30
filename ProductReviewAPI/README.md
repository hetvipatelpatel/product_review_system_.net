# ProductReviewAPI

ASP.NET Core Web API for the Product Review System.

## Prerequisites

- .NET 8 SDK
- SQLite (included with EF Core)

## Getting Started

### 1. Restore Dependencies
```bash
dotnet restore
```

### 2. Create Database

Initialize the database with EF Core migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

This creates:
- `ProductReview.db` - SQLite database file
- Database schema with Products and Reviews tables
- Seed data with 12 products and 7 sample reviews

### 3. Run the Application
```bash
dotnet run
```

The API will be available at:
- Base URL: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

## Project Structure

```
Controllers/
├── ProductController.cs    # Product endpoints
└── ReviewController.cs     # Review endpoints

Models/
├── Product.cs              # Product entity
└── Review.cs               # Review entity

DTOs/
├── ProductDTO.cs           # Product data transfer object
└── ReviewDTO.cs            # Review data transfer object

Data/
└── AppDbContext.cs         # EF Core DbContext

Services/
├── ProductService.cs       # Product business logic
└── ReviewService.cs        # Review business logic

Program.cs                  # Application configuration
appsettings.json           # Configuration settings
```

## API Endpoints

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| GET | `/api/products/search?query=laptop` | Search products |
| GET | `/api/products/sort?sortBy=name` | Sort products (name, rating, price) |
| POST | `/api/products` | Add new product |

### Reviews

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/reviews/product/{productId}` | Get product reviews |
| GET | `/api/reviews/{id}` | Get review by ID |
| POST | `/api/reviews` | Add review |
| DELETE | `/api/reviews/{id}` | Delete review |
| GET | `/api/reviews/distribution/{productId}` | Get rating distribution |

## Database

### Using SQLite

The application uses SQLite with Entity Framework Core (Code-First approach).

**Database file**: `ProductReview.db`

#### View Database with SQLite CLI
```bash
sqlite3 ProductReview.db
.tables
SELECT * FROM Products;
SELECT * FROM Reviews;
.exit
```

#### Or use DB Browser for SQLite
- Download: https://sqlitebrowser.org/
- Open `ProductReview.db` file

### Entity Relationships

```
Product (1) ──── (Many) Review
   ↓
   ├─ Id (Primary Key)
   ├─ Name
   ├─ Description
   ├─ Price
   ├─ ImageUrl
   └─ Reviews (Navigation Property)

Review
   ├─ Id (Primary Key)
   ├─ ProductId (Foreign Key)
   ├─ CustomerName
   ├─ Rating
   ├─ Comment
   ├─ CreatedAt
   └─ Product (Navigation Property)
```

## Configuration

### CORS Settings

Allow requests from Angular frontend (port 4200):

In `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", builder =>
    {
        builder.WithOrigins("http://localhost:4200")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
```

### Connection String

In `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=ProductReview.db"
  }
}
```

## Seed Data

Sample products (12) and reviews (7) are automatically created during:
```bash
dotnet ef database update
```

Products include:
- Laptop Pro
- Smartphone X
- Wireless Headphones
- Digital Camera
- Smartwatch
- Tablet Plus
- Gaming Mouse
- Mechanical Keyboard
- 4K Monitor
- Wireless Printer
- Bluetooth Speaker
- Power Bank

## Migrations

### Create New Migration
```bash
dotnet ef migrations add MigrationName
```

### Apply Migration
```bash
dotnet ef database update
```

### Remove Last Migration
```bash
dotnet ef migrations remove
```

### View Migration History
```bash
dotnet ef migrations list
```

## Testing

### Using Swagger UI
Navigate to: `http://localhost:5000/swagger`

### Using cURL

**Get all products:**
```bash
curl http://localhost:5000/api/products
```

**Get product by ID:**
```bash
curl http://localhost:5000/api/products/1
```

**Search products:**
```bash
curl http://localhost:5000/api/products/search?query=laptop
```

**Add review:**
```bash
curl -X POST http://localhost:5000/api/reviews \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "customerName": "John Doe",
    "rating": 5,
    "comment": "Great product!"
  }'
```

## Troubleshooting

### Error: Port Already in Use
Change port in `Program.cs`:
```csharp
app.Urls.Add("http://localhost:5001");
```

### Error: Database Locked
```bash
dotnet clean
dotnet build
dotnet ef database update
```

### Error: Migration Failed
Reset database:
```bash
dotnet ef database drop
dotnet ef database update
```

## Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQLite
- Swagger/OpenAPI

## Building for Production

```bash
dotnet publish -c Release
```

Output will be in `bin/Release/net8.0/publish/`

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [SQLite Documentation](https://www.sqlite.org/docs.html)
