#!/bin/bash

# Docker Build and Run Script for MVC Music Store

echo "🐳 Building MVC Music Store Docker Image..."

# Build the Docker image
docker build -t mvcmusicstore:latest .

if [ $? -eq 0 ]; then
    echo "✅ Docker image built successfully!"
    echo ""
    echo "To run the application:"
    echo "  docker-compose up -d"
    echo ""
    echo "To view logs:"
    echo "  docker-compose logs -f web"
    echo ""
    echo "To stop:"
    echo "  docker-compose down"
else
    echo "❌ Docker build failed!"
    exit 1
fi
