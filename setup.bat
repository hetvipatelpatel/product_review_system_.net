@echo off
REM Product Review System - Quick Start Script for Windows

echo.
echo ============================================
echo Product Review System - Quick Start
echo ============================================
echo.

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK is not installed!
    echo Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0
    pause
    exit /b 1
)

REM Check if Node.js is installed
node --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: Node.js is not installed!
    echo Please install Node.js from: https://nodejs.org/
    pause
    exit /b 1
)

echo ✓ .NET SDK found: 
dotnet --version
echo.
echo ✓ Node.js found: 
node --version
echo.

REM Setup Backend
echo.
echo ============================================
echo Setting up Backend...
echo ============================================
echo.

cd ProductReviewAPI

echo Installing NuGet packages...
call dotnet restore

echo.
echo Creating database with migrations...
call dotnet ef migrations add InitialCreate 2>nul
call dotnet ef database update

echo.
echo ✓ Backend setup complete!
echo.

cd ..

REM Setup Frontend
echo.
echo ============================================
echo Setting up Frontend...
echo ============================================
echo.

cd ProductReviewFrontend

echo Installing npm packages...
call npm install

echo.
echo ✓ Frontend setup complete!
echo.

cd ..

echo.
echo ============================================
echo Setup Complete!
echo ============================================
echo.
echo To start the application:
echo.
echo Terminal 1 - Backend:
echo   cd ProductReviewAPI
echo   dotnet run
echo.
echo Terminal 2 - Frontend:
echo   cd ProductReviewFrontend
echo   npm start
echo.
echo Then open browser to: http://localhost:4200
echo.
pause
