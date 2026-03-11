@echo off
REM Docker Build and Run Script for MVC Music Store

echo 🐳 Building MVC Music Store Docker Image...

docker build -t mvcmusicstore:latest .

if %ERRORLEVEL% EQU 0 (
    echo ✅ Docker image built successfully!
    echo.
    echo To run the application:
    echo   docker-compose up -d
    echo.
    echo To view logs:
    echo   docker-compose logs -f web
    echo.
    echo To stop:
    echo   docker-compose down
) else (
    echo ❌ Docker build failed!
    exit /b 1
)
