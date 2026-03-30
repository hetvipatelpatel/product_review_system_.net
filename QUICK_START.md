# QUICK START GUIDE

## ⚡ 5-Minute Setup

Follow these steps to run the complete Product Review System:

### Prerequisites Check ✓
- **Windows**: Run `setup.bat` (or follow manual steps below)
- **Linux/macOS**: Run `setup.sh` (or follow manual steps below)

### OR Manual Setup (3 Steps)

#### Step 1: Setup Backend API
```bash
cd ProductReviewAPI
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
✓ Backend runs on: `http://localhost:5000`

#### Step 2: Setup Frontend (New Terminal)
```bash
cd ProductReviewFrontend
npm install
npm start
```
✓ Frontend runs on: `http://localhost:4200`

#### Step 3: Open Browser
Navigate to: **http://localhost:4200**

---

## 🎯 What You Can Do

### Home Page
- **View Products**: See 12 sample products with images, prices, and ratings
- **Search**: Type in the search bar to find products
- **Sort**: Sort by Name, Rating, or Price
- **Click Details**: View full product information and reviews

### Product Details
- **Product Info**: See full description, price, and rating
- **Reviews**: Read all customer reviews with ratings
- **Rating Chart**: Visual breakdown of rating distribution
- **Add Review**: Submit your own review (if not already reviewed)

### Review Form
- **Your Name**: Enter your name
- **Rating**: Select 1-5 stars
- **Comment**: Write your experience
- **Submit**: Add your review

---

## 📁 Project Files Created

```
c:\Users\Hetvi\PRS\
├── ProductReviewAPI/              (Backend - ASP.NET Core)
│   ├── Controllers/
│   │   ├── ProductController.cs
│   │   └── ReviewController.cs
│   ├── Models/
│   │   ├── Product.cs
│   │   └── Review.cs
│   ├── DTOs/
│   │   ├── ProductDTO.cs
│   │   └── ReviewDTO.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Services/
│   │   ├── ProductService.cs
│   │   └── ReviewService.cs
│   ├── Program.cs
│   ├── appsettings.json
│   ├── ProductReviewAPI.csproj
│   └── README.md
│
├── ProductReviewFrontend/         (Frontend - Angular)
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── home/
│   │   │   │   │   ├── home.component.ts
│   │   │   │   │   ├── home.component.html
│   │   │   │   │   └── home.component.css
│   │   │   │   └── product-details/
│   │   │   │       ├── product-details.component.ts
│   │   │   │       ├── product-details.component.html
│   │   │   │       └── product-details.component.css
│   │   │   ├── services/
│   │   │   │   ├── product.service.ts
│   │   │   │   └── review.service.ts
│   │   │   ├── models/
│   │   │   │   ├── product.model.ts
│   │   │   │   └── review.model.ts
│   │   │   ├── app-routing.module.ts
│   │   │   ├── app.component.ts
│   │   │   ├── app.component.html
│   │   │   └── app.component.css
│   │   ├── main.ts
│   │   ├── index.html
│   │   └── styles.css
│   ├── angular.json
│   ├── tsconfig.json
│   ├── package.json
│   └── README.md
│
├── README.md                       (Main documentation)
├── QUICK_START.md                  (This file)
├── setup.bat                       (Windows setup script)
└── setup.sh                        (Linux/macOS setup script)
```

---

## 🔧 Troubleshooting

### Port Already in Use
**Backend (5000 in use):**
```bash
# Find process using port 5000
netstat -ano | findstr :5000
# Kill the process
taskkill /PID <PID> /F
```

**Frontend (4200 in use):**
```bash
# Find process using port 4200
netstat -ano | findstr :4200
# Kill the process
taskkill /PID <PID> /F
```

### Packages Not Installed
**Backend:**
```bash
cd ProductReviewAPI
dotnet clean
dotnet restore
```

**Frontend:**
```bash
cd ProductReviewFrontend
rm -r node_modules
npm install
```

### Database Issues
```bash
cd ProductReviewAPI
dotnet ef database drop
dotnet ef database update
```

### CORS Error
If you see "CORS error" in browser console:
- Ensure backend is running on `http://localhost:5000`
- Verify frontend making requests to correct API URL
- Check CORS is enabled in `Program.cs`

---

## 📊 Sample Data

### Products (12 items)
1. Laptop Pro - $1,299.99
2. Smartphone X - $899.99
3. Wireless Headphones - $199.99
4. Digital Camera - $799.99
5. Smartwatch - $299.99
6. Tablet Plus - $499.99
7. Gaming Mouse - $59.99
8. Mechanical Keyboard - $149.99
9. 4K Monitor - $399.99
10. Wireless Printer - $249.99
11. Bluetooth Speaker - $79.99
12. Power Bank - $49.99

### Reviews (7 sample reviews)
- Average ratings across products
- Demonstration of review system
- Ready for you to add more!

---

## 🚀 Next Steps

### View Backend API
- Visit Swagger UI: **http://localhost:5000/swagger**
- See all available endpoints
- Test API calls directly

### Add More Data
**Add a new product (via API):**
```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Wireless Mouse",
    "description": "Ergonomic wireless mouse",
    "price": 29.99,
    "imageUrl": "/assets/mouse.jpg"
  }'
```

### Customize
- Edit product images URLs in `AppDbContext.cs`
- Add new product fields in models
- Customize UI colors in `.css` files
- Add authentication/user system

---

## 📚 Learn More

**Backend:**
- [ASP.NET Core Docs](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [SQLite](https://www.sqlite.org/)

**Frontend:**
- [Angular Docs](https://angular.io/docs)
- [TypeScript](https://www.typescriptlang.org/)
- [RxJS](https://rxjs.dev/)

---

## ✅ Checklist

- [ ] .NET 8 SDK installed
- [ ] Node.js 18+ installed
- [ ] Backend migrations created
- [ ] Backend running on port 5000
- [ ] Frontend dependencies installed
- [ ] Frontend running on port 4200
- [ ] Browser opens to http://localhost:4200
- [ ] Can see 12 products on home page
- [ ] Can search and sort products
- [ ] Can click product to see details
- [ ] Can see reviews for a product
- [ ] Can submit a new review
- [ ] Review appears in list after submit

---

## 🎉 You're All Set!

Enjoy the Product Review System!

**Need Help?** Check the main [README.md](README.md) file for detailed documentation.

---

**Happy Coding! 🚀**
