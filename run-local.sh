#!/bin/bash

echo "🚀 Running Docker container..."

docker run --rm \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  simple-api

echo "✅ Container is running!"
echo "🔗 Health check: http://localhost:8080/health"
