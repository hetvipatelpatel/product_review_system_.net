# ProductReviewFrontend

This project was generated with [Angular CLI](https://github.com/angular/angular-cli) version 18.0.0.

## Development Server Setup

### Prerequisites
- Node.js 18+
- Angular CLI installed globally: `npm install -g @angular/cli`

### Installation
```bash
npm install
```

### Development Server
```bash
npm start
```

Navigate to `http://localhost:4200/`. The application will automatically reload if you change any of the source files.

### API Configuration

The frontend connects to the ASP.NET backend API at `http://localhost:5000`.

To change the API URL, edit:
- `src/app/services/product.service.ts`
- `src/app/services/review.service.ts`

## Project Structure

```
src/
├── app/
│   ├── components/
│   │   ├── home/              # Home page component
│   │   └── product-details/   # Product details component
│   ├── services/
│   │   ├── product.service.ts # Products API calls
│   │   └── review.service.ts  # Reviews API calls
│   ├── models/
│   │   ├── product.model.ts   # Product interface
│   │   └── review.model.ts    # Review interface
│   ├── app-routing.module.ts  # Application routes
│   ├── app.component.ts       # Root component
│   └── app.component.html     # Root template
├── main.ts                    # Application entry point
├── index.html                 # HTML template
└── styles.css                 # Global styles
```

## Key Features

- **Home Page**: Browse all products with search and sort functionality
- **Product Details**: View detailed product information and customer reviews
- **Review System**: Add new reviews with rating and comment
- **Rating Display**: Visual 5-star rating system
- **Responsive Design**: Works on mobile, tablet, and desktop

## Build

```bash
ng build
```

The build artifacts will be stored in the `dist/` directory.

## Technologies

- Angular 18
- TypeScript 5.4
- RxJS 7.8
- Angular Forms (Reactive Forms)
- Angular Router
- HttpClientModule

## Further Help

To get more help on the Angular CLI use `ng help` or go check out the [Angular CLI Documentation](https://angular.io/cli).
