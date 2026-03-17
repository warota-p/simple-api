#!/bin/bash

# Configuration
REGION="ap-southeast-7"
ACCOUNT_ID="682958630053"
REPO_NAME="pulse-api"
IMAGE_TAG="latest"
ECR_URL="${ACCOUNT_ID}.dkr.ecr.${REGION}.amazonaws.com"
FULL_IMAGE_NAME="${ECR_URL}/${REPO_NAME}:${IMAGE_TAG}"

echo "🚀 Starting deployment process..."

# 1. Build the Docker image
echo "📦 Building Docker image..."
docker build -t ${REPO_NAME} .

# 2. Tag the image for ECR
echo "🏷️ Tagging image..."
docker tag ${REPO_NAME}:latest ${FULL_IMAGE_NAME}

# 3. Login to AWS ECR
echo "🔐 Logging in to AWS ECR..."
aws ecr get-login-password --region ${REGION} | docker login --username AWS --password-stdin ${ECR_URL}

# 4. Push the image to ECR
echo "📤 Pushing image to ECR..."
docker push ${FULL_IMAGE_NAME}

echo "✅ Done! Image pushed to ${FULL_IMAGE_NAME}"
