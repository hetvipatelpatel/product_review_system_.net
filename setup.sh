#!/bin/bash

# Product Review System - Quick Start Script for Linux/macOS

echo ""
echo "============================================"
echo "Product Review System - Quick Start"
echo "============================================"
echo ""

# Check if .NET SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo "ERROR: .NET SDK is not installed!"
    echo "Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

# Check if Node.js is installed
if ! command -v node &> /dev/null; then
    echo "ERROR: Node.js is not installed!"
    echo "Please install Node.js from: https://nodejs.org/"
    exit 1
fi

echo "✓ .NET SDK found:"
dotnet --version
echo ""
echo "✓ Node.js found:"
node --version
echo ""

# Setup Backend
echo ""
echo "============================================"
echo "Setting up Backend..."
echo "============================================"
echo ""

cd ProductReviewAPI

echo "Installing NuGet packages..."
dotnet restore

echo ""
echo "Creating database with migrations..."
dotnet ef migrations add InitialCreate 2>/dev/null || true
dotnet ef database update

echo ""
echo "✓ Backend setup complete!"
echo ""

cd ..

# Setup Frontend
echo ""
echo "============================================"
echo "Setting up Frontend..."
echo "============================================"
echo ""

cd ProductReviewFrontend

echo "Installing npm packages..."
npm install

echo ""
echo "✓ Frontend setup complete!"
echo ""

cd ..

echo ""
echo "============================================"
echo "Setup Complete!"
echo "============================================"
echo ""
echo "To start the application:"
echo ""
echo "Terminal 1 - Backend:"
echo "  cd ProductReviewAPI"
echo "  dotnet run"
echo ""
echo "Terminal 2 - Frontend:"
echo "  cd ProductReviewFrontend"
echo "  npm start"
echo ""
echo "Then open browser to: http://localhost:4200"
echo ""
