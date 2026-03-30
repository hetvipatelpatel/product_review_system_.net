# Product Review System - Complete Setup Guide

A modern full-stack Product Review System built with **Angular**, **ASP.NET Core Web API**, **Entity Framework Core**, and **SQLite**.

## Project Overview

This application allows users to:
- Browse products with search and sorting functionality
- View detailed product information and customer reviews
- Add and read product reviews
- See rating distributions and average ratings
- Responsive design for mobile and desktop

## Project Structure

```
PRS/
├── ProductReviewAPI/           # Backend (ASP.NET Core)
│   ├── Controllers/
│   ├── Models/
│   ├── DTOs/
│   ├── Data/
│   ├── Services/
│   ├── Program.cs
│   ├── appsettings.json
│   └── ProductReviewAPI.csproj
│
└── ProductReviewFrontend/      # Frontend (Angular)
    ├── src/
    │   ├── app/
    │   │   ├── components/
    │   │   │   ├── home/
    │   │   │   └── product-details/
    │   │   ├── services/
    │   │   ├── models/
    │   │   ├── app.component.*
    │   │   └── app-routing.module.ts
    │   ├── main.ts
    │   ├── index.html
    │   └── styles.css
    ├── angular.json
    ├── tsconfig.json
    ├── package.json
    └── README.md
```

## Prerequisites

### Required:
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Angular CLI** - Install with: `npm install -g @angular/cli`
- **Visual Studio Code** or any code editor

### Optional:
- **SQL Server Management Studio** (SSMS) - NOT needed (we use SQLite)
- **Git** - For version control

## Backend Setup (ASP.NET Core)

### Step 1: Navigate to Backend Folder
```bash
cd ProductReviewAPI
```

### Step 2: Restore NuGet Packages
```bash
dotnet restore
```

### Step 3: Create Database with Migrations

First migration (setup the database):
```bash
dotnet ef migrations add InitialCreate
```

Update database with seed data:
```bash
dotnet ef database update
```

This creates `ProductReview.db` (SQLite file) with 12 sample products and 7 sample reviews.

### Step 4: Run the Backend Server
```bash
dotnet run
```

The API will be available at: **http://localhost:5000**

**API Endpoints:**

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product details |
| GET | `/api/products/search?query=laptop` | Search products |
| GET | `/api/products/sort?sortBy=name` | Sort products |
| POST | `/api/products` | Add new product |
| GET | `/api/reviews/product/{productId}` | Get product reviews |
| POST | `/api/reviews` | Add review |
| DELETE | `/api/reviews/{id}` | Delete review |
| GET | `/api/reviews/distribution/{productId}` | Get rating distribution |

### Step 5: Test Backend (Optional)

Use Swagger UI at: **http://localhost:5000/swagger**

Or test with cURL:
```bash
curl http://localhost:5000/api/products
```

## Frontend Setup (Angular)

### Step 1: Open Another Terminal and Navigate to Frontend
```bash
cd ProductReviewFrontend
```

### Step 2: Install Dependencies
```bash
npm install
```

This installs all required Angular and npm packages.

### Step 3: Configure Backend URL

The frontend automatically connects to `http://localhost:5000`. If you change the API URL, update it in:
- `src/app/services/product.service.ts` - Change `apiUrl`
- `src/app/services/review.service.ts` - Change `apiUrl`

### Step 4: Run Development Server
```bash
npm start
```

Or:
```bash
ng serve
```

The application will be available at: **http://localhost:4200**

## How It Works

### 1. **Home Page** (`/`)
- Displays 12 products in a grid layout
- Search bar to filter products by name
- Sort dropdown (Name, Rating, Price)
- Click "View Details" to go to product details page

### 2. **Product Details Page** (`/product/:id`)
- Full product information
- Average rating with 5-star display
- Rating distribution chart
- List of all customer reviews
- Form to add new review
- Prevents duplicate reviews by same customer

### 3. **Data Flow Architecture**

```
Angular UI → HttpClient → ASP.NET API → EF Core → SQLite DB
                                          ↓
                                    Business Logic
```

### 4. **Database & EF Core**

- **Code-First Migration**: Models defined in C#, migrations auto-generate SQL
- **No SSMS Required**: All operations done via .NET CLI
- **SQLite**: Lightweight, file-based database
- **Relationships**: One Product → Many Reviews

**Seed Data**: Automatically inserted on first `db update`

### 5. **Authentication**
Currently, no authentication is implemented. All reviews are submitted with just a customer name.

## Features Implemented

✅ **Home Page**
- 12 sample products
- Search functionality
- Sort by Name, Rating, Price
- Responsive grid layout

✅ **Product Details**
- Full product info
- Average rating (5 stars)
- Rating distribution
- Review count

✅ **Reviews System**
- Display all reviews (sorted by newest)
- Star rating (1-5)
- Customer name
- Comment
- Date/time
- Duplicate review prevention

✅ **Review Form**
- Customer Name input
- Rating selector (1-5 stars)
- Comment textarea
- Input validation
- Success/error messages

✅ **UI/UX**
- Modern, clean design
- Responsive (mobile + desktop)
- Hover effects
- Loading states
- Error handling

## Running the Complete Project

### Terminal 1: Start Backend
```bash
cd ProductReviewAPI
dotnet run
# Runs at http://localhost:5000
```

### Terminal 2: Start Frontend
```bash
cd ProductReviewFrontend
npm start
# Runs at http://localhost:4200
```

### Access Application
Open browser and go to: **http://localhost:4200**

## Database Details

### SQLite File Location
`ProductReviewAPI/ProductReview.db`

### How to View/Edit Database
**Option 1: Using .NET CLI**
```bash
cd ProductReviewAPI
dotnet ef database update
```

**Option 2: Using SQLite Browser (Optional)**
- Download [DB Browser for SQLite](https://sqlitebrowser.org/)
- Open `ProductReview.db` file

**Option 3: Using Command Line**
```bash
sqlite3 ProductReview.db
.tables
SELECT * FROM Products;
SELECT * FROM Reviews;
```

## Migrations Guide

### Create New Migration
```bash
cd ProductReviewAPI
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

### Revert Last Migration
```bash
dotnet ef database update PreviousMigrationName
```

### View Migration History
```bash
dotnet ef migrations list
```

## API Request Examples

### Get All Products
```bash
curl http://localhost:5000/api/products
```

### Search Products
```bash
curl http://localhost:5000/api/products/search?query=laptop
```

### Get Product by ID
```bash
curl http://localhost:5000/api/products/1
```

### Get Reviews for Product
```bash
curl http://localhost:5000/api/reviews/product/1
```

### Add Review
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

### Get Rating Distribution
```bash
curl http://localhost:5000/api/reviews/distribution/1
```

## Troubleshooting

### Backend Issues

**Error: "Package not found"**
```bash
dotnet restore
```

**Error: "Database locked"**
- Close the database file (if open in DB Browser)
- Clear `bin` and `obj` folders:
```bash
dotnet clean
```

**Error: "Port 5000 already in use"**
- Change port in `Program.cs`: `.Urls = new[] { "http://localhost:5001" };`
- Or kill the process using port 5000

### Frontend Issues

**Error: "Cannot find module"**
```bash
npm install
```

**Error: "CORS error"**
- Ensure backend is running on `http://localhost:5000`
- Check CORS configuration in `Program.cs`

**Error: "Cannot connect to API"**
- Verify backend is running: `http://localhost:5000/api/products`
- Check service URLs in `src/app/services/`

## Build for Production

### Backend
```bash
cd ProductReviewAPI
dotnet publish -c Release
# Output in: bin/Release/net8.0/publish
```

### Frontend
```bash
cd ProductReviewFrontend
ng build
# Output in: dist/product-review
```

## Technologies Used

| Layer | Technology | Version |
|-------|-----------|---------|
| Frontend | Angular | 18.0.0 |
| Frontend | TypeScript | 5.4.2 |
| Backend | .NET | 8.0 |
| Database | SQLite | Latest |
| ORM | Entity Framework Core | 8.0.0 |
| API | ASP.NET Core Web API | 8.0 |
| Package Manager (Frontend) | npm | Latest |
| Package Manager (Backend) | NuGet | Latest |

## Project Statistics

- **Backend Files**: 13 files
- **Frontend Files**: 20+ files
- **Models**: 2 (Product, Review)
- **Controllers**: 2 (Products, Reviews)
- **Services**: 4 (ProductService, ReviewService, ProductHttpService, ReviewHttpService)
- **Components**: 2 (Home, ProductDetails)
- **API Endpoints**: 9
- **Seed Records**: 12 products + 7 reviews

## Future Enhancements

- [ ] User authentication & authorization
- [ ] Email notifications for new reviews
- [ ] Admin dashboard
- [ ] Product ratings summary API endpoint
- [ ] Image upload functionality
- [ ] Advanced filtering options
- [ ] Pagination
- [ ] Review editing/deletion by user
- [ ] Helpful votes on reviews
- [ ] Verified purchase badge

## Support & Questions

If you encounter any issues:
1. Check the Troubleshooting section above
2. Verify both backend and frontend are running
3. Check browser console for errors (F12)
4. Check terminal output for backend errors
5. Ensure ports 5000 and 4200 are available

## License

MIT License - Free to use and modify

## Author

Created as a complete full-stack application tutorial.

---

**Happy Coding! 🚀**
