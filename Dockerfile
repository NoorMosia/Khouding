# Multi-stage build for .NET 10 application
# Stage 1: Build the .NET backend
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-backend

WORKDIR /build

# Copy backend project files
COPY backend/backend.csproj ./backend/
RUN dotnet restore backend/backend.csproj

# Copy all backend source
COPY backend/ ./backend/

# Copy courses (content data)
COPY courses/ ./courses/

# Build the backend
RUN dotnet build backend/backend.csproj -c Release -o /build/output

# Publish the backend
RUN dotnet publish backend/backend.csproj -c Release -o /publish

# Stage 2: Build the React frontend
FROM node:20-alpine AS build-frontend

WORKDIR /build

# Copy frontend files and use npm with pnpm lockfile
COPY frontend/package.json frontend/pnpm-lock.yaml ./
RUN npm install

COPY frontend/ ./

# Build the frontend
RUN npm run build

# Stage 3: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine

# Install curl for health checks
RUN apk add --no-cache curl

WORKDIR /app

# Copy published .NET app from build stage
COPY --from=build-backend /publish .

# Copy courses (content data)
COPY --from=build-backend /build/courses ./courses

# Create wwwroot directory and copy built frontend
RUN mkdir -p ./wwwroot
COPY --from=build-frontend /build/dist ./wwwroot

# Set environment
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/api/health || exit 1

ENTRYPOINT ["dotnet", "backend.dll"]
